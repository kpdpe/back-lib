using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    internal static class DynamoRegistrationGate
    {
        internal static readonly object SyncRoot = new object();
    }

    public class DbCRUD<T>
    {
        private const int BATCH_SIZE = 25;
        private const int MAX_RETRIES = 5;

        private static PocoDynamo CreatePocoDynamo(IAmazonDynamoDB client)
        {
            // PocoDynamo registers shared static metadata even in its constructor.
            // Only initialization is serialized; database requests remain concurrent.
            lock (DynamoRegistrationGate.SyncRoot)
            {
                var db = new PocoDynamo(client);
                // RegisterTable removes existing metadata before replacing it. Reads
                // continue outside this lock, so re-registration can make a table
                // temporarily disappear while another contact read is using it.
                // Reuse registered metadata; initialize only a previously unseen type.
                db.GetTableMetadata(typeof(T));
                return db;
            }
        }

        // Transactional callers must use the same nested field names and value types as ordinary CRUD.
        // Conversion is local only; this anonymous client never sends a database request.
        public static Dictionary<string, AttributeValue> ToStorageAttributes(T item)
        {
            using var client = new AmazonDynamoDBClient(new Amazon.Runtime.AnonymousAWSCredentials(), RegionEndpoint.USEast1);
            var db = CreatePocoDynamo(client);
            return db.Converters.ToAttributeValues(db, SanitizeForDynamo(item), db.GetTableMetadata(typeof(T)));
        }

        public static T FromStorageAttributes(Dictionary<string, AttributeValue> attributes)
        {
            using var client = new AmazonDynamoDBClient(new Amazon.Runtime.AnonymousAWSCredentials(), RegionEndpoint.USEast1);
            var db = CreatePocoDynamo(client);
            return ReadAttributesExactly(db, attributes);
        }

        private static T ReadAttributesExactly(PocoDynamo db, Dictionary<string, AttributeValue> attributes)
        {
            var item = db.Converters.FromAttributeValues<T>(db.GetTableMetadata(typeof(T)), attributes);
            // ServiceStack's DateTime reader can round sub-microsecond ticks. Conditional
            // updates must compare the exact timestamp originally stored in DynamoDB.
            foreach (var property in typeof(T).GetProperties())
            {
                if (!property.CanWrite || (property.PropertyType != typeof(DateTime) &&
                    property.PropertyType != typeof(DateTime?))) continue;
                if (attributes.TryGetValue(property.Name, out var value) &&
                    DateTime.TryParse(value.S, System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.RoundtripKind, out var exact))
                    property.SetValue(item, exact);
            }
            return item;
        }
        private static readonly HashSet<string> IndexedStringProperties =
            new(StringComparer.OrdinalIgnoreCase)
            {
        // Explicit non-standard indexed fields
        "Email",
        "ProcessorToken",
        "StatusState",
        "CategoryType",
        "Runway",
        "TemplateName",
        "ContactEmail",
        "EmailNormalized",
        "DeliveryMonth",
        "MonthYear",
        "YearMonth",
        "Url",
        "TypeName",
        "PolicyCode",
        "PromoCode",
        "NotifyDate",
        "DueDate",
        "PayoutStatusState",
        "created_epoch_n"
            };

        private static bool IsIndexedProperty(string propertyName)
        {
            if (IndexedStringProperties.Contains(propertyName))
                return true;

            return propertyName.EndsWith("ID", StringComparison.OrdinalIgnoreCase)
                || propertyName.EndsWith("Key", StringComparison.OrdinalIgnoreCase)
                || propertyName.EndsWith("Email", StringComparison.OrdinalIgnoreCase)
                || propertyName.EndsWith("StatusState", StringComparison.OrdinalIgnoreCase)
                || propertyName.Equals("Runway", StringComparison.OrdinalIgnoreCase)
                || propertyName.Equals("Url", StringComparison.OrdinalIgnoreCase);
        }

        private static T SanitizeForDynamo(T item)
        {
            if (item == null)
                return item;

            var props = typeof(T).GetProperties();

            foreach (var prop in props)
            {
                if (!prop.CanRead || !prop.CanWrite)
                    continue;

                if (prop.PropertyType != typeof(string))
                    continue;

                var value = prop.GetValue(item) as string;

                if (!string.IsNullOrWhiteSpace(value))
                    continue;

                if (IsIndexedProperty(prop.Name))
                {
                    // Dynamo indexed string keys cannot be NULL.
                    // Use a string sentinel so GSIs receive type S instead of NULL.
                    prop.SetValue(item, DefaultValue.EMPTY_STRING);
                }
                else
                {
                    // Preserve previous behavior for non-indexed strings.
                    prop.SetValue(item, null);
                }
            }

            return item;
        }

        private static List<T> SanitizeForDynamo(IEnumerable<T> items)
        {
            if (items == null)
                return new List<T>();

            return items
                .Select(SanitizeForDynamo)
                .ToList();
        }
        public static async Task<T> CreateAsync(T dbItem, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            dbItem = SanitizeForDynamo(dbItem);

            return await db.PutItemAsync<T>(dbItem);
        }

        // Conditional writes use the same PocoDynamo serialization as existing CRUD operations.
        public static async Task<bool> TryCreateAsync(T item, ILambdaContext? context, IAmazonDynamoDB? clientOverride = null)
        {
            using var ownedClient = clientOverride == null ? DBClient(context) : null;
            var client = clientOverride ?? ownedClient!;
            var db = CreatePocoDynamo(client);
            var metadata = db.GetTableMetadata(typeof(T));
            try
            {
                await client.PutItemAsync(new PutItemRequest
                {
                    TableName = metadata.Name,
                    Item = db.Converters.ToAttributeValues(db, SanitizeForDynamo(item), metadata),
                    ConditionExpression = "attribute_not_exists(#pk)",
                    ExpressionAttributeNames = new Dictionary<string, string> { ["#pk"] = metadata.HashKey.Name }
                });
                return true;
            }
            catch (ConditionalCheckFailedException) { return false; }
        }

        public static async Task<T> ReadConsistentAsync(string id, ILambdaContext? context, IAmazonDynamoDB? clientOverride = null)
        {
            using var ownedClient = clientOverride == null ? DBClient(context) : null;
            var client = clientOverride ?? ownedClient!;
            var db = CreatePocoDynamo(client);
            var metadata = db.GetTableMetadata(typeof(T));
            var response = await client.GetItemAsync(new GetItemRequest
            {
                TableName = metadata.Name,
                Key = db.Converters.ToAttributeKeyValue(db, metadata, id, null),
                ConsistentRead = true
            });
            return response.Item == null || response.Item.Count == 0
                ? default(T)! : ReadAttributesExactly(db, response.Item);
        }

        // Batch primary-key reads avoid querying an entire tenant for a small selected audience.
        public static async Task<List<T>> ReadManyConsistentAsync(IEnumerable<string> ids, ILambdaContext? context,
            IAmazonDynamoDB? clientOverride = null)
        {
            var uniqueIDs = ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal).ToArray();
            var result = new List<T>();
            if (uniqueIDs.Length == 0) return result;
            using var ownedClient = clientOverride == null ? DBClient(context) : null;
            var client = clientOverride ?? ownedClient!;
            var db = CreatePocoDynamo(client);
            var metadata = db.GetTableMetadata(typeof(T));
            foreach (var batch in uniqueIDs.Chunk(100))
            {
                var pending = new Dictionary<string, KeysAndAttributes>
                {
                    [metadata.Name] = new KeysAndAttributes
                    {
                        ConsistentRead = true,
                        Keys = batch.Select(id => db.Converters.ToAttributeKeyValue(db, metadata, id, null)).ToList()
                    }
                };
                for (int attempt = 0; ; attempt++)
                {
                    var response = await client.BatchGetItemAsync(new BatchGetItemRequest { RequestItems = pending });
                    if (response.Responses != null && response.Responses.TryGetValue(metadata.Name, out var items))
                        result.AddRange(items.Select(item => ReadAttributesExactly(db, item)));
                    pending = response.UnprocessedKeys;
                    if (pending == null || pending.Count == 0) break;
                    if (attempt >= 5) throw new InvalidOperationException("Contact batch read is incomplete; retry the request.");
                    await Task.Delay(Math.Min(50 * (1 << attempt), 500));
                }
            }
            return result;
        }

        // Compare only fields being changed. Unrelated fields are never replaced by a stale snapshot.
        public static async Task<bool> TryPatchAsync(string id, string organizationID, T snapshot,
            IDictionary<string, object> changes, ILambdaContext? context, IAmazonDynamoDB? clientOverride = null,
            string ownerField = "OrganizationID")
        {
            using var ownedClient = clientOverride == null ? DBClient(context) : null;
            var client = clientOverride ?? ownedClient!;
            var db = CreatePocoDynamo(client);
            var metadata = db.GetTableMetadata(typeof(T));
            var original = db.Converters.ToAttributeValues(db, snapshot, metadata);
            var names = new Dictionary<string, string> { ["#pk"] = metadata.HashKey.Name, ["#org"] = ownerField };
            var values = new Dictionary<string, AttributeValue> { [":org"] = new AttributeValue(organizationID) };
            var conditions = new List<string> { "attribute_exists(#pk)", "#org = :org" };
            if (original.TryGetValue("Email", out var expectedEmail))
            {
                names["#email"] = "Email";
                values[":email"] = expectedEmail;
                conditions.Add("#email = :email");
            }
            var updates = new List<string>();
            int index = 0;
            foreach (var entry in changes)
            {
                string name = "#f" + index, next = ":v" + index, old = ":old" + index;
                var path = entry.Key.Split('.');
                if (path.Length > 2) throw new ArgumentException("Patch paths support at most one nested member.");
                names[name] = path[0];
                var field = metadata.Fields.SingleOrDefault(f => f.Name == path[0])
                    ?? throw new ArgumentException("Unknown patch field.");
                AttributeValue? previous = original.TryGetValue(path[0], out var originalValue) ? originalValue : null;
                if (path.Length == 2)
                {
                    // Patch profile leaves without replacing unknown/legacy sibling attributes.
                    string child = "#n" + index, mapType = ":map" + index;
                    names[child] = path[1];
                    values[mapType] = new AttributeValue("M");
                    conditions.Add("attribute_type(" + name + ", " + mapType + ")");
                    name += "." + child;
                    var property = field.Type.GetProperty(path[1]) ?? throw new ArgumentException("Unknown nested patch field.");
                    var nestedValue = Activator.CreateInstance(field.Type)
                        ?? throw new ArgumentException("Nested patch fields require a constructible model.");
                    property.SetValue(nestedValue, entry.Value);
                    values[next] = db.Converters.ToAttributeValue(db, field.Type, field.DbType, nestedValue).M[path[1]];
                    AttributeValue? nestedPrevious = null;
                    previous?.M?.TryGetValue(path[1], out nestedPrevious);
                    previous = nestedPrevious;
                }
                else values[next] = db.Converters.ToAttributeValue(db, field.Type, field.DbType, entry.Value);
                updates.Add(name + " = " + next);
                values[old] = previous ?? new AttributeValue { NULL = true };
                conditions.Add("(attribute_not_exists(" + name + ") OR " + name + " = " + old + ")");
                index++;
            }
            try
            {
                await client.UpdateItemAsync(new UpdateItemRequest
                {
                    TableName = metadata.Name, Key = db.Converters.ToAttributeKeyValue(db, metadata, id, null),
                    UpdateExpression = "SET " + string.Join(", ", updates),
                    ConditionExpression = string.Join(" AND ", conditions),
                    ExpressionAttributeNames = names, ExpressionAttributeValues = values
                });
                return true;
            }
            catch (ConditionalCheckFailedException) { return false; }
        }

        private static async Task BatchWriteWithRetryAsync(List<T> batchItems, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            bool success = false;
            int retries = 0;

            while (!success && retries < maxRetries)
            {
                try
                {
                    batchItems = SanitizeForDynamo(batchItems);
                    await db.PutItemsAsync<T>(batchItems);
                    success = true;
                }
                catch (ProvisionedThroughputExceededException)
                {
                    retries++;
                    int delay = (int)Math.Pow(2, retries) * 100; // Exponential backoff with base delay of 100ms
                    Thread.Sleep(delay);
                }
                catch (Exception ex) when (ex is not ResponseStatusException)
                {
                    Logger.Error($"Unexpected error: ", ex, context);
                    throw;
                }
            }

            if (!success)
            {
                Logger.LogLine($"Failed to delete batch after {maxRetries} retries.", context);
            }
        }

        private static async Task BatchDeleteWithRetryAsync(List<string> batchItems, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            bool success = false;
            int retries = 0;

            while (!success && retries < maxRetries)
            {
                try
                {
                    await db.DeleteItemsAsync<T>(batchItems);
                    success = true;
                }
                catch (ProvisionedThroughputExceededException)
                {
                    retries++;
                    int delay = (int)Math.Pow(2, retries) * 100; // Exponential backoff with base delay of 100ms
                    Thread.Sleep(delay);
                }
                catch (Exception ex) when (ex is not ResponseStatusException)
                {
                    Logger.Error($"Unexpected error: ", ex, context);
                    throw;
                }
            }

            if (!success)
            {
                Logger.LogLine($"Failed to delete batch after {maxRetries} retries.", context);
            }
        }

        public static async Task CreateAsync(List<T> dbItems, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            var batches = dbItems.SplitIntoBatches(BATCH_SIZE);
            var tasks = batches.Select(batch => BatchWriteWithRetryAsync(batch, context, maxRetries)).ToList();
            await Task.WhenAll(tasks);
        }

        public static async Task PutAsync(T dbItem, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            dbItem = SanitizeForDynamo(dbItem);
            await db.PutItemAsync<T>(dbItem);
        }

        public static void Put(T dbItem, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            dbItem = SanitizeForDynamo(dbItem);
            db.PutItem<T>(dbItem);
        }

        public static async Task<T> ReadAsync(string? dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return await db.GetItemAsync<T>(dbID);
        }

        public static async Task<List<T>> ReadAsync(ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return await db.GetAllAsync<T>();
        }

        public static async Task<List<T>> ReadAsync(IEnumerable<string> ids, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return await db.GetItemsAsync<T>(ids);
        }

        public static AmazonDynamoDBClient DBClient(ILambdaContext? context)
        {
            //!TODO: add ILambdaContext
            return new AmazonDynamoDBClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context)));
        }

        public static async Task UpdateAsync(object hash, ILambdaContext? context, object? range = null, Expression<Func<T>>? put = null, Expression<Func<T>>? add = null, Func<T, object>? delete = null)
        {
            //!TODO Add logic to support ILambdaContext
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            await db.UpdateItemAsync<T>(hash, range, put, add, delete);
        }

        // Tracking writers share a revision, so retries recalculate from a consistent snapshot.
        // Patch only the named fields; never replace the complete email/contact item.
        public static async Task<bool> TryUpdateVersionedAsync(string id, string versionField, long expectedVersion,
            IDictionary<string, object> changes, ILambdaContext? context, IAmazonDynamoDB? clientOverride = null)
        {
            using var ownedClient = clientOverride == null ? DBClient(context) : null;
            var client = clientOverride ?? ownedClient!;
            var db = CreatePocoDynamo(client);
            var metadata = db.GetTableMetadata(typeof(T));
            var names = new Dictionary<string, string> { ["#pk"] = metadata.HashKey.Name, ["#revision"] = versionField };
            var values = new Dictionary<string, AttributeValue>
            {
                [":expected"] = new AttributeValue { N = expectedVersion.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                [":next"] = new AttributeValue { N = checked(expectedVersion + 1).ToString(System.Globalization.CultureInfo.InvariantCulture) }
            };
            var updates = new List<string> { "#revision = :next" };
            int index = 0;
            foreach (var change in changes)
            {
                if (change.Key == versionField || change.Key == metadata.HashKey.Name)
                    throw new ArgumentException("Cannot patch the revision or primary key.");
                var field = metadata.Fields.Single(f => f.Name == change.Key);
                string name = "#f" + index, value = ":v" + index++;
                names[name] = field.Name;
                values[value] = db.Converters.ToAttributeValue(db, field.Type, field.DbType, change.Value);
                updates.Add(name + " = " + value);
            }
            try
            {
                await client.UpdateItemAsync(new UpdateItemRequest
                {
                    TableName = metadata.Name,
                    Key = db.Converters.ToAttributeKeyValue(db, metadata, id, null),
                    UpdateExpression = "SET " + string.Join(", ", updates),
                    ConditionExpression = "attribute_exists(#pk) AND " + (expectedVersion == 0
                        ? "(attribute_not_exists(#revision) OR #revision = :expected)" : "#revision = :expected"),
                    ExpressionAttributeNames = names,
                    ExpressionAttributeValues = values
                });
                return true;
            }
            catch (ConditionalCheckFailedException) { return false; }
        }


        public static async Task SaveAsync(
            T item,
            ILambdaContext? context)
        {
            if (item == null)
                throw ResponseStatusException.ResponseStatusFactory.BadRequest(
                    nameof(item));

            var awsDb =
                DBClient(context);

            var db =
                CreatePocoDynamo(awsDb);

            await db.PutItemAsync(item);
        }


        public static async Task DeleteAsync(string dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            await db.DeleteItemAsync<T>(dbID);
        }

        public static async Task DeleteAsync(IEnumerable<T> dbItems, ILambdaContext? context)
        {
            if (FormatValue.NotNull(dbItems))
            {
                List<T> itemList = dbItems.ToList();
                await DeleteAsync(itemList, context);
            }
        }

        public static async Task DeleteAsync(List<string> ids, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            var batches = ids.SplitIntoBatches(BATCH_SIZE);
            var tasks = batches.Select(batch => BatchDeleteWithRetryAsync(batch, context, maxRetries)).ToList();
            await Task.WhenAll(tasks);
        }

        public static IAsyncEnumerable<T> QueryAsync(QueryRequest request, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return db.QueryAsync<T>(request);
        }

        public static async Task<T> ReadAsync(long dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return await db.GetItemAsync<T>(dbID);
        }

        public static async Task<T> ReadAsync(int dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return await db.GetItemAsync<T>(dbID);
        }

        public static async Task UpdateAsync(UpdateItemRequest request, ILambdaContext? context)
        {
            IAmazonDynamoDB client = new AmazonDynamoDBClient();
            await client.UpdateItemAsync(request);
        }
       
        #if true
        public static T Read(string dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return db.GetItem<T>(dbID);
        }

        public static IEnumerable<T> Query(QueryRequest request, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return db.Query<T>(request);
        }

        public static T Create(T dbItem, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            dbItem = SanitizeForDynamo(dbItem);
            return db.PutItem<T>(dbItem);
        }
        public static void Update(object hash, ILambdaContext? context, object? range = null, Expression<Func<T>>? put = null, Expression<Func<T>>? add = null, Func<T, object>? delete = null)
        {
            //!TODO Add logic to support ILambdaContext
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            db.UpdateItem<T>(hash, range, put, add, delete);
        }

        public static T Read(long dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return db.GetItem<T>(dbID);
        }


        private static void BatchWriteWithRetry(List<T> batchItems, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            bool success = false;
            int retries = 0;

            while (!success && retries < maxRetries)
            {
                try
                {
                    batchItems = SanitizeForDynamo(batchItems);
                    db.PutItems<T>(batchItems);
                    success = true;
                }
                catch (ProvisionedThroughputExceededException)
                {
                    retries++;
                    int delay = (int)Math.Pow(2, retries) * 100; // Exponential backoff with base delay of 100ms
                    Thread.Sleep(delay);
                }
                catch (Exception ex) when (ex is not ResponseStatusException)
                {
                    Logger.Error($"Unexpected error: ", ex, context);
                    throw;
                }
            }

            if (!success)
            {
                Logger.LogLine($"Failed to delete batch after {maxRetries} retries.", context);
            }
        }

        private static void BatchDeleteWithRetry(List<string> batchItems, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            bool success = false;
            int retries = 0;

            while (!success && retries < maxRetries)
            {
                try
                {
                    db.DeleteItems<T>(batchItems);
                    success = true;
                }
                catch (ProvisionedThroughputExceededException)
                {
                    retries++;
                    int delay = (int)Math.Pow(2, retries) * 100; // Exponential backoff with base delay of 100ms
                    Thread.Sleep(delay);
                }
                catch (Exception ex) when (ex is not ResponseStatusException)
                {
                    Logger.Error($"Unexpected error: ", ex, context);
                    throw;
                }
            }

            if (!success)
            {
                Logger.LogLine($"Failed to delete batch after {maxRetries} retries.", context);
            }
        }

        public static void Create(List<T> dbItems, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            foreach (var batch in dbItems.SplitIntoBatches(BATCH_SIZE))
            {
                BatchWriteWithRetry(batch, context, maxRetries);
            }
        }



        public static List<T> Read(ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return db.GetAll<T>();
        }

        public static T Read(int dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return db.GetItem<T>(dbID);
        }

        public static List<T> Read(IEnumerable<string> ids, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            return db.GetItems<T>(ids);
        }


        public static void Delete(string dbID, ILambdaContext? context)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);
            db.DeleteItem<T>(dbID);
        }

        public static void Delete(List<string> ids, ILambdaContext? context, int maxRetries = MAX_RETRIES)
        {
            var awsDb = DBClient(context);
            var db = CreatePocoDynamo(awsDb);

            foreach (var batch in ids.SplitIntoBatches(BATCH_SIZE))
            {
                BatchDeleteWithRetry(batch, context, maxRetries);
            }
        }

        public static void Delete(IEnumerable<T> dbItems, ILambdaContext? context)
        {
            if (FormatValue.NotNull(dbItems))
            {
                List<T> itemList = dbItems.ToList();
                Delete(itemList, context);
            }
        }
#endif
    }
}
