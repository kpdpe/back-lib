using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.Data.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public partial class DataOperation : BaseLambdaClass
    {
        public static async Task<string> DecryptDataAsync(
            string data,
            string salt,
            ILambdaContext? context,
            string method = "")
        {
            try
            {
                return await Encryption.DecryptDataAsync(
                    data,
                    salt,
                    context,
                    method);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "DataOperation::DecryptDataAsync",
                    ex,
                    context);

                throw;
            }
        }

        public static async Task<string> EncryptDataAsync(string data, string salt, ILambdaContext? context, string method = "")
        {
            string encryptedData = "";

            try
            {
                encryptedData = await Encryption.EncryptDataAsync(data, salt, context, method);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::EncryptData", ex, context);
                throw;
            }

            return encryptedData;
        }

        public static async Task<string?> TinyUrlLookup(
            string shortCode,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(shortCode))
            {
                return null;
            }

            try
            {
                string cacheKey =
                    MemcachedStore.GetCacheKey(
                        MemcachedStore.TINY_URL_FORMAT_KEY,
                        shortCode);

                string? url =
                    MemcachedStore.Get<string>(
                        cacheKey,
                        context);

                if (!string.IsNullOrWhiteSpace(url))
                {
                    return url;
                }

                TinyUrlDb? dbTinyUrl =
                    await DbCRUD<TinyUrlDb>.ReadAsync(
                        shortCode,
                        context);

                url = dbTinyUrl?.Url;

                if (string.IsNullOrWhiteSpace(url))
                {
                    return null;
                }

                MemcachedStore.AddOrUpdate(
                    cacheKey,
                    url,
                    context);

                return url;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    nameof(TinyUrlLookup),
                    ex,
                    context);

                throw;
            }
        }

        public static async Task<string> GetUniqueShortCodeAsync(ILambdaContext context)
        {
            string uniqueShortCode = "";
            bool unique = false;
            int numAttempts = 0;

            string shortCode = "";
            do
            {
                long seed = DateTime.Now.Ticks;
                shortCode = FormatValue.GenerateTinyUrlCode((int)(seed & 0x00000000FFFFFFFF));

                TinyUrlDb dbTinyUrl = await DbCRUD<TinyUrlDb>.ReadAsync(shortCode, context);
                if (FormatValue.IsNull(dbTinyUrl))
                {
                    unique = true;
                }

                numAttempts++;
            }
            while (!unique && numAttempts < 20);

            if (unique)
            {
                uniqueShortCode = shortCode;
            }

            return uniqueShortCode;
        }

        public static async Task<TinyUrl?> GetTinyUrlFromUrlAsync(string url, ILambdaContext context)
        {
            TinyUrl? tinyUrl = null;

            if (FormatValue.NotEmptyValue(url))
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_Url", new AttributeValue(url));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "TinyUrl",
                    IndexName = "Url-index",
                    ExpressionAttributeNames = new Dictionary<string, string>()
                    {
                        { "#u", "Url" }
                    },
                    KeyConditionExpression = "#u = :v_Url",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<TinyUrlDb> urlDbs = DbCRUD<TinyUrlDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(urlDbs))
                {
                    await foreach (TinyUrlDb urlDb in urlDbs)
                    {
                        if (FormatValue.IsEqual(urlDb.Url, url))
                        {
                            tinyUrl = new TinyUrl()
                            {
                                ShortCode = urlDb.TinyUrlID,
                                Url = urlDb.Url,
                                UrlType = urlDb.UrlType,
                                UrlTypeID = urlDb.UrlTypeID
                            };
                            break;
                        }
                    }
                }
            }

            return tinyUrl;
        }

        public static async Task<TinyUrl?> GetTinyUrlFromShortCodeAsync(string shortCode, ILambdaContext context)
        {
            TinyUrl? tinyUrl = null;

            if (FormatValue.NotEmptyValue(shortCode))
            {
                tinyUrl = MemcachedStore.Get<TinyUrl>(MemcachedStore.GetCacheKey(MemcachedStore.TINY_URL_FORMAT_KEY, shortCode), context);
                if (tinyUrl == null)
                {
                    TinyUrlDb dbTinyUrl = await DbCRUD<TinyUrlDb>.ReadAsync(shortCode, context);
                    if (FormatValue.NotNull(dbTinyUrl))
                    {
                        tinyUrl = new TinyUrl()
                        {
                            ShortCode = dbTinyUrl.TinyUrlID,
                            Url = dbTinyUrl.Url,
                            UrlType = dbTinyUrl.UrlType,
                            UrlTypeID = dbTinyUrl.UrlTypeID
                        };

                        MemcachedStore.AddOrUpdate<TinyUrl>(MemcachedStore.GetCacheKey(MemcachedStore.TINY_URL_FORMAT_KEY, shortCode), tinyUrl, context);
                    }
                }
            }

            return tinyUrl;
        }

        // creates new tinyurl only if it does not exist
        public static async Task<string> CreateTinyUrlAsync(string url, string type, string typeID, ILambdaContext context)
        {
            string uniqueShortCode = "";
            try
            {
                if (FormatValue.NotEmptyValue(url))
                {
                    // is there a tiny url for the url already?
                    TinyUrl? tinyUrl = await GetTinyUrlFromUrlAsync(url, context);
                    if (tinyUrl == null)
                    {
                        // does not exist - create a new one
                        uniqueShortCode = await GetUniqueShortCodeAsync(context);
                        if (FormatValue.NotEmptyValue(uniqueShortCode))
                        {
                            TinyUrlDb dbTinyUrl = new TinyUrlDb()
                            {
                                TinyUrlID = uniqueShortCode,
                                Url = url,
                                UrlType = type,
                                UrlTypeID = typeID,
                                Runway = GetAlias(context)
                            };

                            // add it to the base
                            await DbCRUD<TinyUrlDb>.CreateAsync(dbTinyUrl, context);

                            // add it to the cache
                            MemcachedStore.AddOrUpdate<string>(MemcachedStore.GetCacheKey(MemcachedStore.TINY_URL_FORMAT_KEY, uniqueShortCode), url, context);
                        }
                        else
                        {
                            throw ResponseStatusFactory.Failed($"Unable to create a unique short code for {url}!");
                        }
                    }
                    else
                    {
                        // already exist - return the short code
                        uniqueShortCode = tinyUrl.ShortCode;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::CreateTinyUrlAsync", ex, context);
                throw;
            }
            return uniqueShortCode;
        }

        public static async Task<string> GenerateUniqueNumberAsync(string prefix, string id, string idType, ILambdaContext context, int numberLength = 10)
        {
            string uniqueNumber = "";
            try
            {
                int retry = 0;
                bool done = false;
                do
                {
                    uniqueNumber = $"{prefix}{FormatValue.GenerateAlphaNumericCode(numberLength)}";
                    if (FormatValue.NotEmptyValue(uniqueNumber))
                    {
                        NumberToIDDb dbNumberToID = await DbCRUD<NumberToIDDb>.ReadAsync(uniqueNumber, context);
                        if (FormatValue.IsNull(dbNumberToID))
                        {
                            // not in database -> unique
                            // create it
                            dbNumberToID = new NumberToIDDb()
                            {
                                Number = uniqueNumber,
                                ID = id,
                                IDType = idType,
                                Runway = GetAlias(context)  
                            };

                            await DbCRUD<NumberToIDDb>.CreateAsync(dbNumberToID, context);
                            done = true;

                        }
                        retry++;
                    }

                } while ((retry < 10) && !done); // retry 5 times

                if (retry >= 10)
                {
                    throw ResponseStatusFactory.BadRequest($"Failed to generate an unique number after {retry} attempts!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::GenerateUniqueNumberAsync", ex, context);
                throw;
            }
            return uniqueNumber;
        }

        public static async Task<NumberToID?> GetNumberFromIDAsync(string id, ILambdaContext context)
        {
            NumberToID? numberToID = null;

            if (FormatValue.NotEmptyValue(id))
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_ID", new AttributeValue(id));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "NumberToID",
                    IndexName = "ID-index",
                    ExpressionAttributeNames = new Dictionary<string, string>()
                    {
                        { "#i", "ID" }
                    },
                    KeyConditionExpression = "#i = :v_ID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<NumberToIDDb> numberToIDDbs = DbCRUD<NumberToIDDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(numberToIDDbs))
                {
                    await foreach (NumberToIDDb numberToIDDb in numberToIDDbs)
                    {
                        if (FormatValue.IsEqual(numberToIDDb.ID, id))
                        {
                            numberToID = new NumberToID()
                            {
                                ID = id,
                                IDType = numberToIDDb.IDType,
                                Number = numberToIDDb.Number
                            };
                            break;
                        }
                    }
                }
            }

            return numberToID;
        }

        public static async Task<NumberToID?> GetIDFromNumberAsync(string number, ILambdaContext context)
        {
            NumberToID? numberToID = null;

            if (FormatValue.NotEmptyValue(number))
            {
                NumberToIDDb dbNumberToID = await DbCRUD<NumberToIDDb>.ReadAsync(number, context);
                if (FormatValue.NotNull(dbNumberToID))
                {
                    numberToID = new NumberToID()
                    {
                        ID = dbNumberToID.ID,
                        IDType = dbNumberToID.IDType,
                        Number = dbNumberToID.Number
                    };
                }
            }

            return numberToID;
        }

        public static async Task<GeoInfo?> GetGeoInfoAsync(
            Address? address,
            ILambdaContext context)
        {
            try
            {
                if (address == null)
                    return null;

                string? addressString = address.ToString();

                if (string.IsNullOrWhiteSpace(addressString))
                    return null;

                return await GetGeoInfo(
                    addressString,
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                // Don't fail the entire operation if geocoding fails.
                Logger.Error(
                    "DataOperation::GetGeoInfo",
                    ex,
                    context);

                return null;
            }
        }

        public static async Task<GeoInfo?> GetGeoInfo(
            string address,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return null;
            }

            try
            {
                Geocoder geocoder =
                    Geocoder.Create(
                        Geocoder.Type.Geoapify,
                        context);

                var result =
                    await geocoder.GetCoordinatesAsync(address);

                if (!result.HasValue)
                {
                    return null;
                }

                var (latitude, longitude, formattedAddress) =
                    result.Value;

                if (string.IsNullOrWhiteSpace(formattedAddress))
                {
                    return null;
                }

                return new GeoInfo
                {
                    Latitude = latitude,
                    Longitude = longitude,
                    TimeZoneName =
                        geocoder.GetTimeZone(
                            latitude,
                            longitude)
                };
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    nameof(GetGeoInfo),
                    ex,
                    context);

                throw;
            }
        }

        public static async Task<GeoInfo?> GetGeoInfoByZipAsync(
            string zip,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(zip))
            {
                return null;
            }

            try
            {
                Geocoder geocoder =
                    Geocoder.Create(
                        Geocoder.Type.MapQuest,
                        context);

                (
                    double Latitude,
                    double Longitude,
                    string ianaTimezone
                )? result =
                    await geocoder.GetTimeZoneByZipAsync(zip);

                if (!result.HasValue)
                {
                    return null;
                }

                (
                    double latitude,
                    double longitude,
                    string timeZone
                ) = result.Value;

                if (string.IsNullOrWhiteSpace(timeZone))
                {
                    return null;
                }

                return new GeoInfo
                {
                    Latitude = latitude,
                    Longitude = longitude,
                    TimeZoneName = timeZone
                };
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    nameof(GetGeoInfoByZipAsync),
                    ex,
                    context);

                throw;
            }
        }

        public static async Task<List<TransactionAmount>> GetTransactionDataAsync(string sourceID, ILambdaContext context)
        {
            List<TransactionAmount> transactions = new List<TransactionAmount>();
            try
            {
                if (FormatValue.NotEmptyValue(sourceID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_SourceID", new AttributeValue(sourceID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "TransactionAmount",
                        IndexName = "SourceID-index",
                        KeyConditionExpression = "SourceID = :v_SourceID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<TransactionAmountDb> transactionDbs = DbCRUD<TransactionAmountDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(transactionDbs))
                    {
                        await foreach (TransactionAmountDb transactionDb in transactionDbs)
                        {
                            TransactionAmount transaction = new TransactionAmount()
                            {
                                Amount = transactionDb.Amount,
                                CreateDate = transactionDb.CreateDate,
                                PayerAccountID = transactionDb.PayerAccountID,
                                PayerEmail = transactionDb.PayerEmail,
                                Source = transactionDb.Source,
                                SourceID = transactionDb.SourceID,
                                SponsorAccountID = transactionDb.SponsorAccountID,
                                TransactionID = transactionDb.TransactionID,
                                PayeeAccountID = transactionDb.PayeeAccountID,
                                PayeeAccountName = transactionDb.PayeeAccountName,
                                CampaignName = transactionDb.Campaign,
                                TransactionNumber = transactionDb.TransactionNumber,
                                GivingRecord = transactionDb.GivingRecord
                            };

                            transactions.Add(transaction);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetDonations", ex, context);
                throw;
            }

            return transactions;
        }

        public static DataField? DataFieldFromDb(DataFieldDb dbFieldData, ILambdaContext context)
        {
            DataField? dataItem = null;

            if (FormatValue.NotNull(dbFieldData))
            {
                dataItem = new DataField()
                {
                    Type = dbFieldData.Type,
                    Enabled = dbFieldData.Enabled,
                    IntakeCondition = dbFieldData.IntakeCondition,
                    HelpText = dbFieldData.HelpText,
                    Placeholder = dbFieldData.Placeholder,
                    RequireTrue = dbFieldData.RequireTrue,
                    DataFieldID = dbFieldData.DataFieldID,
                    Label = dbFieldData.Label,
                    MaxDate = dbFieldData.MaxDate,
                    MinDate = dbFieldData.MinDate,
                    MaxLen = dbFieldData.MaxLen,
                    MinLen = dbFieldData.MinLen,
                    Regex = dbFieldData.Regex,
                    Required = dbFieldData.Required,
                    Source = dbFieldData.Source,
                    SourceID = dbFieldData.SourceID,
                    PrivacyState = dbFieldData.PrivacyState,
                    PrivateID = dbFieldData.PrivateID,
                    DataExt = dbFieldData.DataExt,
                    DataExtType = dbFieldData.DataExtType,
                    MinTimeOfDay = dbFieldData.MinTimeOfDay,
                    MaxTimeOfDay = dbFieldData.MaxTimeOfDay,
                    DefaultDate = dbFieldData.DefaultDate,
                    DefaultNumber = dbFieldData.DefaultNumber,
                    MinNumber = dbFieldData.MinNumber,
                    MaxNumber = dbFieldData.MaxNumber,
                    DefaultTimeOfDay = dbFieldData.DefaultTimeOfDay,
                    DefaultText = dbFieldData.DefaultText,
                    ListItems = dbFieldData.ListItems,
                    DisplayOrder = dbFieldData.DisplayOrder
                };
            }
            return dataItem;
        }

        public static async Task<List<DataField>?> GetDataFieldsAsync(string sourceID, ILambdaContext context, bool useCache = true)
        {
            List<DataField>? fields = null;
            try
            {
                if (FormatValue.NotEmptyValue(sourceID))
                {
                    if (useCache)
                    {
                        fields = MemcachedStore.Get<List<DataField>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.SOURCE_FIELDS_FORMAT_KEY, sourceID), context);
                    }

                    if (fields == null)
                    {
                        fields = new List<DataField>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_SourceID", new AttributeValue(sourceID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DataField",
                            IndexName = "SourceID-index",
                            KeyConditionExpression = "SourceID = :v_SourceID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<DataFieldDb> fieldDbs = DbCRUD<DataFieldDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(fieldDbs))
                        {
                            await foreach (DataFieldDb dbFieldData in fieldDbs)
                            {
                                DataField? fieldData = DataFieldFromDb(dbFieldData, context);
                                if (fieldData != null)
                                {
                                    fields.Add(fieldData);
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(fields) && fields.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<DataField>>(MemcachedStore.GetCacheKey(MemcachedStore.SOURCE_FIELDS_FORMAT_KEY, sourceID), fields, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::GetDataFieldsAsync", ex, context);
                throw;
            }
            return fields;
        }

        public static async Task<DataField?> GetDataFieldAsync(string sourceTypeID, string fieldID, ILambdaContext context)
        {
            DataField? field = null;
            try
            {
                List<DataField>? fields = await GetDataFieldsAsync(sourceTypeID, context);
                if (fields != null)
                {
                    field = fields.Find(item => FormatValue.IsEqual(item.DataFieldID, fieldID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::GetDataFieldAsync", ex, context);
                throw;
            }
            return field;
        }

        public static async Task<DataField?> DataFieldExistsAsync(string sourceTypeID, string label, ILambdaContext context)
        {

            DataField? field = null;

            List<DataField>? fields = await GetDataFieldsAsync(sourceTypeID, context);
            if (fields != null)
            {
                field = fields.Find(item => FormatValue.IsEqual(item.Label, label));
            }

            return field;
        }

        public static async Task<string> CreateDataFieldAsync(string source, string sourceID, DataField dataField, ILambdaContext context, bool preserveIdentifier = false)
        {
            string dataFieldID = "";
            try
            {
                if (FormatValue.NotNull(dataField))
                {
                    // Versioned campaign questions are identified by UUID, not by label.
                    // Older definitions remain for historical answers; recreating a gift may reuse its name.
                    // Keep label uniqueness for legacy, non-versioned field creation.
                    if (!(preserveIdentifier && source == "campaign") &&
                        await DataFieldExistsAsync(sourceID, dataField.Label, context) != null)
                    {
                        throw ResponseStatusFactory.Conflict($"A field data named {dataField.Label} already exist!");
                    }
                    else
                    {
                        string regex = "";
                        if (FormatValue.IsEqual(dataField.Type, DataFieldType.TypeToString(DataFieldType.Type.Email)))
                        {
                            regex = DataField.REGEX_EMAIL;
                        }
                        else if (FormatValue.IsEqual(dataField.Type, DataFieldType.TypeToString(DataFieldType.Type.Phone)))
                        {
                            regex = DataField.REGEX_PHONE;
                        }

                        dataFieldID = preserveIdentifier ? dataField.DataFieldID : FormatValue.NewID();
                        DataFieldDb dbDataField = new DataFieldDb()
                        {
                            DataFieldID = dataFieldID,
                            CreateDate = DateTime.UtcNow,
                            LastUpdate = DateTime.UtcNow,
                            Label = dataField.Label,
                            Type = dataField.Type,
                    Enabled = dataField.Enabled,
                    IntakeCondition = dataField.IntakeCondition,
                    HelpText = dataField.HelpText,
                    Placeholder = dataField.Placeholder,
                    RequireTrue = dataField.RequireTrue,
                            MaxDate = dataField.MaxDate,
                            MinDate = dataField.MinDate,
                            MaxLen = dataField.MaxLen,
                            MinLen = dataField.MinLen,
                            Regex = regex,
                            Required = dataField.Required,
                            Source = source,
                            SourceID = sourceID,
                            PrivacyState = dataField.PrivacyState,
                            PrivateID = dataField.PrivateID,
                            DataExt = dataField.DataExt,
                            DataExtType = dataField.DataExtType,
                            ListItems = dataField.ListItems,
                            MinTimeOfDay = dataField.MinTimeOfDay,
                            MaxTimeOfDay = dataField.MaxTimeOfDay,
                            DefaultDate = dataField.DefaultDate,
                            DefaultNumber = dataField.DefaultNumber,
                            MinNumber = dataField.MinNumber,
                            MaxNumber = dataField.MaxNumber,
                            DefaultTimeOfDay = dataField.DefaultTimeOfDay,
                            DefaultText = dataField.DefaultText,
                            DisplayOrder = dataField.DisplayOrder,
                            Runway = GetAlias(context)
                        };

                        if (preserveIdentifier)
                        {
                            if (!await DbCRUD<DataFieldDb>.TryCreateAsync(dbDataField, context))
                                throw ResponseStatusFactory.Conflict("The field identifier is already in use. Reload the campaign settings.");
                        }
                        else
                        {
                            await DbCRUD<DataFieldDb>.CreateAsync(dbDataField, context);
                        }

                        await RefreshDataFieldCacheAsync(sourceID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::CreateDataFieldAsync", ex, context);
                throw;
            }
            return dataFieldID;
        }

        public static async Task UpdateDataFieldAsync(string sourceID, string dataFieldID, DataField dataItem, ILambdaContext context)
        {
            try
            {
                DataFieldDb dbFieldData = await DbCRUD<DataFieldDb>.ReadAsync(dataFieldID, context);
                if (dbFieldData != null && dbFieldData.SourceID != sourceID)
                    throw ResponseStatusFactory.Forbidden("The field belongs to a different source.");
                if (FormatValue.NotNull(dbFieldData))
                {
                    await DbCRUD<DataFieldDb>.UpdateAsync(dataFieldID, context, put: () => new DataFieldDb
                    {
                        LastUpdate = DateTime.UtcNow,
                    Enabled = dataItem.Enabled,
                    IntakeCondition = dataItem.IntakeCondition,
                    HelpText = dataItem.HelpText,
                    Placeholder = dataItem.Placeholder,
                    RequireTrue = dataItem.RequireTrue,
                        Label = FormatValue.NotEmptyValue(dataItem.Label) ? dataItem.Label : dbFieldData.Label,
                        Type = FormatValue.NotEmptyValue(dataItem.Type) ? dataItem.Type : dbFieldData.Type,
                        MaxDate = FormatValue.NotNull(dataItem.MaxDate) ? dataItem.MaxDate : dbFieldData.MaxDate,
                        MinDate = FormatValue.NotNull(dataItem.MinDate) ? dataItem.MinDate : dbFieldData.MinDate,
                        MaxLen = FormatValue.NotNull(dataItem.MaxLen) ? dataItem.MaxLen : dbFieldData.MaxLen,
                        MinLen = FormatValue.NotNull(dataItem.MinLen) ? dataItem.MinLen : dbFieldData.MinLen,
                        Regex = FormatValue.NotNull(dataItem.Regex) ? dataItem.Regex : dbFieldData.Regex,
                        Required = dataItem.Required != dbFieldData.Required ? dataItem.Required : dbFieldData.Required,
                        SourceID = sourceID,
                        Source = FormatValue.NotEmptyValue(dataItem.Source) ? dataItem.Source : dbFieldData.Source,
                        PrivacyState = FormatValue.NotEmptyValue(dataItem.PrivacyState) ? dataItem.PrivacyState : dbFieldData.PrivacyState,
                        PrivateID = FormatValue.NotEmptyValue(dataItem.PrivateID) ? dataItem.PrivateID : dbFieldData.PrivateID,
                        DataExt = FormatValue.NotEmptyValue(dataItem.DataExt) ? dataItem.DataExt : dbFieldData.DataExt,
                        DataExtType = FormatValue.NotEmptyValue(dataItem.DataExtType) ? dataItem.DataExtType : dbFieldData.DataExtType,
                        ListItems = FormatValue.NotNull(dataItem.ListItems) ? dataItem.ListItems : dbFieldData.ListItems,
                        MinTimeOfDay = FormatValue.NotNull(dataItem.MinTimeOfDay) ? dataItem.MinTimeOfDay : dbFieldData.MinTimeOfDay,
                        MaxTimeOfDay = FormatValue.NotNull(dataItem.MaxTimeOfDay) ? dataItem.MaxTimeOfDay : dbFieldData.MaxTimeOfDay,
                        DefaultDate = FormatValue.NotNull(dataItem.DefaultDate) ? dataItem.DefaultDate : dbFieldData.DefaultDate,
                        DefaultNumber = FormatValue.NotNull(dataItem.DefaultNumber) ? dataItem.DefaultNumber : dbFieldData.DefaultNumber,
                        MinNumber = FormatValue.NotNull(dataItem.MinNumber) ? dataItem.MinNumber : dbFieldData.MinNumber,
                        MaxNumber = FormatValue.NotNull(dataItem.MaxNumber) ? dataItem.MaxNumber : dbFieldData.MaxNumber,
                        DefaultTimeOfDay = FormatValue.NotNull(dataItem.DefaultTimeOfDay) ? dataItem.DefaultTimeOfDay : dbFieldData.DefaultTimeOfDay,
                        DefaultText = FormatValue.NotEmptyValue(dataItem.DefaultText) ? dataItem.DefaultText : dbFieldData.DefaultText,
                        DisplayOrder = dataItem.DisplayOrder != int.MaxValue ? dataItem.DisplayOrder : dbFieldData.DisplayOrder,
                    });

                    await RefreshDataFieldCacheAsync(sourceID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::UpdateDataFieldAsync", ex, context);
                throw;
            }
        }

        public static async Task RefreshDataFieldCacheAsync(string sourceID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<DataField>? fields = null;

            if (FormatValue.NotEmptyValue(sourceID))
            {
                if (checkCacheExists)
                {
                    fields = MemcachedStore.Get<List<DataField>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.SOURCE_FIELDS_FORMAT_KEY, sourceID), context);
                }

                if (FormatValue.NotNull(fields) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    fields = await GetDataFieldsAsync(sourceID, context, false);
                    if (fields != null)
                    {
                        if (fields.Count >= 0)
                        {
                            MemcachedStore.AddOrUpdate<List<DataField>>(MemcachedStore.GetCacheKey(
                                MemcachedStore.SOURCE_FIELDS_FORMAT_KEY, sourceID), fields, context);
                        }
                    }
                }
            }
        }

        public static async Task RemoveDataFieldAsync(string sourceID, string dataFieldID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(dataFieldID))
                {
                    DataFieldDb dbFieldData = await DbCRUD<DataFieldDb>.ReadAsync(dataFieldID, context);
                    if (dbFieldData != null && dbFieldData.SourceID != sourceID)
                    throw ResponseStatusFactory.Forbidden("The field belongs to a different source.");
                if (FormatValue.NotNull(dbFieldData))
                    {
                        await DbCRUD<DataFieldDb>.DeleteAsync(dataFieldID, context);
                        await RefreshDataFieldCacheAsync(sourceID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::RemoveDataFieldAsync", ex, context);
                throw;
            }
        }

        public static string RegisterServiceStack(ILambdaContext context)
        {
            string license = "";
            try
            {
                // register service_stack license
                PlatformSettings? platformSettings = AppConfigSettings.GetPlatformSettings(context);
                if (platformSettings != null)
                {
                    List<NameValue> licenses = platformSettings.Licenses;
                    if (FormatValue.NotNull(licenses))
                    {
                        if (licenses.Count > 0)
                        {
                            NameValue? nameValue = licenses.Find(item => FormatValue.IsEqual("service_stack", item.Name));
                            if (nameValue != null)
                            {
                                license = nameValue.Value;
                                ServiceStack.Licensing.RegisterLicense(nameValue.Value);
                            }
                            else
                            {
                                throw ResponseStatusFactory.Failed($"ServiceStack license not found in the platform setting!");
                            }
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.Failed($"PlatformSetting is not found in configsetting!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("DataOperation::RegisterServiceStack - license issue!", ex, context);
                throw;
            }
            return license;
        }
    }
}

