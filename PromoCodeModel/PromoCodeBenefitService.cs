using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ServiceStack.Aws.DynamoDb;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.PromoCode.Model
{
    public class PromoCodeBenefitService
    {
        public const string TableName = PromoCodeBenefitDb.TableName;
        private readonly IAmazonDynamoDB client;
        private readonly IPocoDynamo db;
        public PromoCodeBenefitService(IAmazonDynamoDB client) : this(new PocoDynamo(client)) { }
        private PromoCodeBenefitService(IPocoDynamo db)
        {
            this.db = db;
            client = db.DynamoDb;
            db.RegisterTable<PromoCodeDb>();
            db.RegisterTable<PromoCodeBenefitDb>();
        }
        public static PromoCodeBenefitService For(ILambdaContext context)
        {
            var service = new PromoCodeBenefitService(ScanPay.Utility.Model.PocoDynamoFactory.GetClient(context).DynamoDb);
            // Match the existing opt-in PocoDynamo schema bootstrap convention.
            if (string.Equals(Environment.GetEnvironmentVariable("DDB_AUTOCREATE"), "true", StringComparison.OrdinalIgnoreCase))
                service.db.InitSchema();
            return service;
        }
        private static AttributeValue S(string value) => new AttributeValue { S = value };
        public static string OrganizationKey(string runway, string organizationID) => JsonConvert.SerializeObject(new[] { runway, organizationID });
        private static Dictionary<string, AttributeValue> Key(string organizationID, string runway, string promoID) => new Dictionary<string, AttributeValue>
        {
            ["OrganizationKey"] = S(OrganizationKey(runway, organizationID)), ["PromoCodeID"] = S(promoID)
        };
        private PromoCodeBenefit Read(Dictionary<string, AttributeValue> item)
        {
            if (item == null || !item.ContainsKey(nameof(PromoCodeBenefitDb.Snapshot))) return null;
            var row = db.Converters.FromAttributeValues<PromoCodeBenefitDb>(db.GetTableMetadata<PromoCodeBenefitDb>(), item);
            return JsonConvert.DeserializeObject<PromoCodeBenefit>(row.Snapshot);
        }

        public async Task<PromoCodeBenefit> GetAsync(string organizationID, string runway, string promoID)
        {
            var response = await client.GetItemAsync(new GetItemRequest { TableName = TableName, Key = Key(organizationID, runway, promoID), ConsistentRead = true });
            return Read(response.Item);
        }

        public async Task<PromoCodeBenefit> ActivateAsync(string organizationID, string promoID, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(organizationID) || string.IsNullOrWhiteSpace(promoID))
                throw ResponseStatusFactory.BadRequest("OrganizationID and PromoCodeID are required.");
            string runway = AWSBaseClass.GetAlias(context);
            if (string.IsNullOrWhiteSpace(runway)) throw ResponseStatusFactory.BadRequest("A Lambda environment alias is required.");
            var existing = await GetAsync(organizationID, runway, promoID);
            if (existing != null) return existing; // Includes expired benefits; never restart.

            var response = await client.GetItemAsync(new GetItemRequest
            {
                TableName = db.GetTableMetadata<PromoCodeDb>().Name, Key = new Dictionary<string, AttributeValue> { ["PromoCodeID"] = S(promoID) }, ConsistentRead = true
            });
            if (response.Item == null || response.Item.Count == 0) throw ResponseStatusFactory.NotFound("Promo code not found.");
            var promo = db.Converters.FromAttributeValues<PromoCodeDb>(db.GetTableMetadata<PromoCodeDb>(), response.Item);
            if (promo.OrganizationID != AppConfigSettings.MASTER_ACCOUNT_ID)
                throw ResponseStatusFactory.BadRequest("Platform-fee benefits must be issued by the platform.");
            var benefit = PromoCodeBenefitRules.Activate(promo, organizationID, runway, DateTime.UtcNow);
            var row = new PromoCodeBenefitDb
            {
                OrganizationKey = OrganizationKey(runway, organizationID),
                PromoCodeID = promoID,
                Snapshot = JsonConvert.SerializeObject(benefit)
            };
            var item = db.Converters.ToAttributeValues(db, row, db.GetTableMetadata<PromoCodeBenefitDb>());

            // Compare the full fields which determine granted terms and availability.
            var names = new Dictionary<string, string>();
            var values = new Dictionary<string, AttributeValue>();
            var conditions = new List<string>();
            foreach (string field in new[] { "Code", "CodeAttributes", "StatusState", "Runway", "OrganizationID", "StartDate", "EndDate", "UsageType" })
            {
                names["#" + field] = field;
                if (response.Item.TryGetValue(field, out var value))
                {
                    values[":" + field] = value;
                    conditions.Add("#" + field + " = :" + field);
                }
                else conditions.Add("attribute_not_exists(#" + field + ")");
            }
            string usage = (promo.UsageType ?? "").ToLowerInvariant();
            string update = null;
            if (usage == "single_use")
            {
                values[":claimed"] = S("claimed");
                update = "SET #StatusState = :claimed";
            }
            else if (usage == "multiple_use_limit")
            {
                names["#remaining"] = "UsageRemaining";
                values[":one"] = new AttributeValue { N = "1" };
                conditions.Add("#remaining >= :one");
                update = "SET #remaining = #remaining - :one";
            }
            else if (usage != "multiple_use" && usage != "time_box")
                throw ResponseStatusFactory.BadRequest("Unsupported usage type for a platform-fee benefit.");

            var promoKey = new Dictionary<string, AttributeValue> { ["PromoCodeID"] = S(promoID) };
            var promoWrite = new TransactWriteItem();
            if (update == null) promoWrite.ConditionCheck = new ConditionCheck
            {
                TableName = db.GetTableMetadata<PromoCodeDb>().Name, Key = promoKey, ConditionExpression = string.Join(" AND ", conditions),
                ExpressionAttributeNames = names, ExpressionAttributeValues = values
            };
            else promoWrite.Update = new Amazon.DynamoDBv2.Model.Update
            {
                TableName = db.GetTableMetadata<PromoCodeDb>().Name, Key = promoKey, ConditionExpression = string.Join(" AND ", conditions),
                UpdateExpression = update, ExpressionAttributeNames = names, ExpressionAttributeValues = values
            };
            try
            {
                await client.TransactWriteItemsAsync(new TransactWriteItemsRequest
                {
                    TransactItems = new List<TransactWriteItem>
                    {
                        new TransactWriteItem { Put = new Put { TableName = TableName, Item = item, ConditionExpression = "attribute_not_exists(OrganizationKey)" } },
                        promoWrite,
                        new TransactWriteItem { ConditionCheck = new ConditionCheck
                        {
                            TableName = "Organization", Key = new Dictionary<string, AttributeValue> { ["AccountID"] = S(organizationID) },
                            ConditionExpression = "attribute_exists(AccountID) AND Runway = :runway",
                            ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":runway"] = S(runway) }
                        } }
                    }
                });
            }
            catch (TransactionCanceledException)
            {
                existing = await GetAsync(organizationID, runway, promoID);
                if (existing != null) return existing;
                throw ResponseStatusFactory.Conflict("Activation could not be completed: organization, promo availability, or usage limit changed. Retry after verifying the promo.");
            }
            return benefit;
        }

        public async Task<PromoCodeBenefit> BestBenefitAsync(string organizationID, string runway, decimal fee, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(organizationID) || fee <= 0) return null;
            PromoCodeBenefit best = null;
            decimal bestDiscount = 0;
            Dictionary<string, AttributeValue> cursor = null;
            do
            {
                var page = await client.QueryAsync(new QueryRequest
                {
                    TableName = TableName, ConsistentRead = true,
                    KeyConditionExpression = "OrganizationKey = :org",
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":org"] = S(OrganizationKey(runway, organizationID)) },
                    ExclusiveStartKey = cursor
                });
                foreach (var item in page.Items ?? new List<Dictionary<string, AttributeValue>>())
                {
                    var benefit = Read(item);
                    if (benefit?.OrganizationID != organizationID || benefit.Runway != runway) continue;
                    decimal discount = PromoCodeBenefitRules.Discount(benefit, fee, now);
                    if (discount > bestDiscount) { best = benefit; bestDiscount = discount; }
                }
                cursor = page.LastEvaluatedKey;
            } while (cursor != null && cursor.Count > 0);
            return best;
        }
    }
}
