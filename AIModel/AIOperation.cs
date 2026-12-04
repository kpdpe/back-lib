using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Globalization;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.AI.Model
{
    public class AIOperation : BaseLambdaClass
    {
        public static Dictionary<string, object?> NormalizeJourneyParameters(
            Dictionary<string, object?> parameters)
        {
            if (parameters == null)
            {
                return new Dictionary<string, object?>(
                    StringComparer.OrdinalIgnoreCase);
            }

            var normalized =
                new Dictionary<string, object?>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (var kvp in parameters)
            {
                var value = NormalizeJourneyValue(kvp.Value);
                if (value != null)
                {
                    normalized[kvp.Key] = value;
                }
            }

            // Accept older clients and saved journeys, but emit only the shared key.
            foreach (var legacyPurpose in new[] { "fundraising_purpose", "event_purpose" })
            {
                if ((!normalized.TryGetValue("purpose", out var purpose) || string.IsNullOrWhiteSpace(purpose?.ToString()))
                    && normalized.TryGetValue(legacyPurpose, out var legacyValue)
                    && !string.IsNullOrWhiteSpace(legacyValue?.ToString()))
                    normalized["purpose"] = legacyValue;
                normalized.Remove(legacyPurpose);
            }

            foreach (var legacyName in new[] { "campaign_name", "event_name" })
            {
                if ((!normalized.TryGetValue("name", out var name) || string.IsNullOrWhiteSpace(name?.ToString()))
                    && normalized.TryGetValue(legacyName, out var legacyValue)
                    && !string.IsNullOrWhiteSpace(legacyValue?.ToString()))
                    normalized["name"] = legacyValue;
                normalized.Remove(legacyName);
            }

            return normalized;
        }

        private static object? NormalizeJourneyValue(object? value)
        {
            if (value == null)
                return null;

            if (value is JValue jValue)
                return NormalizeJourneyValue(jValue.Value);

            if (value is JObject jObject)
            {
                // Older responses persisted SDK AttributeValue objects as JSON. Unwrap only
                // objects carrying SDK marker fields, not ordinary user objects named M or S.
                if ((jObject.ContainsKey("IsMSet") || jObject.ContainsKey("IsLSet") || jObject.ContainsKey("IsBOOLSet"))
                    && jObject.Properties().All(property => new[] { "B", "BOOL", "IsBOOLSet", "BS", "IsBSSet", "L", "IsLSet", "M", "IsMSet", "N", "NS", "IsNSSet", "NULL", "S", "SS", "IsSSSet" }.Contains(property.Name)))
                {
                    if (jObject.Value<bool?>("NULL") == true) return null;
                    if (jObject["S"]?.Type == JTokenType.String) return jObject.Value<string>("S");
                    if (jObject["N"]?.Type == JTokenType.String)
                        return NormalizeJourneyValue(jObject.Value<string>("N"));
                    if (jObject.Value<bool?>("IsBOOLSet") == true) return jObject.Value<bool?>("BOOL") ?? false;
                    if (jObject["M"] is JObject map) return NormalizeJourneyValue(map);
                    if (jObject["L"] is JArray list) return NormalizeJourneyValue(list);
                    if (jObject["SS"] is JArray strings) return NormalizeJourneyValue(strings);
                    if (jObject["NS"] is JArray numbers) return NormalizeJourneyValue(numbers);
                }
                return jObject.Properties().ToDictionary(
                    property => property.Name,
                    property => NormalizeJourneyValue(property.Value),
                    StringComparer.OrdinalIgnoreCase);
            }

            if (value is JArray jArray)
            {
                return jArray
                    .Select(NormalizeJourneyValue)
                    .Where(item => item != null)
                    .ToList();
            }

            if (value is JToken jToken)
                return jToken.ToObject<object>();

            if (value is Amazon.DynamoDBv2.Model.AttributeValue attr)
            {
                if (attr.NULL == true) return null;
                if (attr.IsBOOLSet) return attr.BOOL;
                if (attr.S != null)
                    return attr.S;

                if (!string.IsNullOrWhiteSpace(attr.N))
                {
                    if (decimal.TryParse(
                            attr.N,
                            out var number))
                    {
                        return number;
                    }

                    return attr.N;
                }

                if (attr.SS?.Count > 0)
                {
                    return attr.SS
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .ToList();
                }

                if (attr.IsLSet || attr.L?.Count > 0)
                {
                    return attr.L
                        .Select(NormalizeJourneyValue)
                        .Where(x => x != null)
                        .ToList();
                }

                if (attr.IsMSet || attr.M?.Count > 0)
                {
                    return attr.M.ToDictionary(
                        x => x.Key,
                        x => NormalizeJourneyValue(x.Value),
                        StringComparer.OrdinalIgnoreCase);
                }

                return null;
            }

            if (value is List<Amazon.DynamoDBv2.Model.AttributeValue> attrList)
            {
                return attrList
                    .Select(NormalizeJourneyValue)
                    .Where(x => x != null)
                    .ToList();
            }

            if (value is List<object> objectList)
            {
                return objectList
                    .Select(NormalizeJourneyValue)
                    .Where(x => x != null)
                    .ToList();
            }

            if (value is System.Collections.IDictionary rawDictionary)
            {
                if ((rawDictionary.Contains("IsMSet") || rawDictionary.Contains("IsLSet") || rawDictionary.Contains("IsBOOLSet"))
                    && rawDictionary.Keys.Cast<object>().All(key => new[] { "B", "BOOL", "IsBOOLSet", "BS", "IsBSSet", "L", "IsLSet", "M", "IsMSet", "N", "NS", "IsNSSet", "NULL", "S", "SS", "IsSSSet" }.Contains(key.ToString())))
                    return NormalizeJourneyValue(JObject.FromObject(rawDictionary));
                var normalized =
                    new Dictionary<string, object?>(
                        StringComparer.OrdinalIgnoreCase);

                foreach (System.Collections.DictionaryEntry entry in rawDictionary)
                {
                    var key = entry.Key?.ToString();

                    if (string.IsNullOrWhiteSpace(key))
                        continue;

                    normalized[key] =
                        NormalizeJourneyValue(entry.Value);
                }

                return normalized;
            }

            if (value is System.Collections.IEnumerable enumerable &&
                value is not string)
            {
                var results =
                    new List<object>();

                foreach (var item in enumerable)
                {
                    var normalized =
                        NormalizeJourneyValue(item);

                    if (normalized != null)
                        results.Add(normalized);
                }

                return results;
            }

            // Convert numeric strings back to numbers.
            // DynamoDB often returns N values as strings.
            if (value is string stringValue)
            {
                if (decimal.TryParse(
                        stringValue,
                        out var decimalValue))
                {
                    return decimalValue;
                }

                return stringValue;
            }


            return value;
        }

        private static string Truncate(
            string value,
            int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return value.Length <= maxLength
                ? value
                : value.Substring(0, maxLength);
        }
        public static void SanitizeJourneyBeforeSave(
           AIJourneyStateDb journey)
        {
            if (journey == null)
                return;

            journey.Parameters =
                NormalizeJourneyParameters(journey.Parameters)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => (object?)kvp.Value);

            journey.LastAssistantMessage =
                Truncate(
                    journey.LastAssistantMessage,
                    5000);

            journey.EventPlanDraft?.PrepareForPersistence();

            // Prevent DynamoDB 400KB item overflow
            if (journey.JourneyType == JourneyType.CreateStoreProduct)
            {
                journey.StoreDraft = null;

                if (journey.StoreProductDraft != null)
                {
                    journey.StoreProductDraft.Description =
                        TrimToMaxLength(
                            journey.StoreProductDraft.Description,
                            1000);
                }
            }
        }

        public static string TrimToMaxLength(
      string value,
      int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return value.Length <= maxLength
                ? value
                : value.Substring(0, maxLength);
        }

        public static async Task<string> GetLagugageModelVersionAsync(ILambdaContext context)
        {
            string model = "";

            Dictionary<string, AIServiceProvider>? dictServiceProviders = await AppConfigSettings.GetAIServiceProvidersAsync(context);
            if (dictServiceProviders == null)
            {
                throw ResponseStatusFactory.NotFound($"AI service providers setting not configured in AppConfig.");
            }

            if (dictServiceProviders.ContainsKey("openai"))
            {
                model = dictServiceProviders["openai"].Model;
            }
            else
            {
                //throw ResponseStatusFactory.Failed($"OpenAI service provider in not configured.");
                model = AIDefaults.LanguageModel;
            }

            return model;
        }

        public static async Task<string> GetImageModelVersionAsync(ILambdaContext context)
        {

            string model = "";

            Dictionary<string, AIServiceProvider>? dictServiceProviders = await AppConfigSettings.GetAIServiceProvidersAsync(context);
            if (dictServiceProviders == null)
            {
                throw ResponseStatusFactory.NotFound($"AI service providers setting not configured in AppConfig.");
            }

            if (dictServiceProviders.ContainsKey("openai"))
            {
                model = dictServiceProviders["openai"].ImageModel;
            }
            else
            {
                //throw ResponseStatusFactory.Failed($"OpenAI service provider in not configured.");
                model = AIDefaults.ImageModel;
            }

            return model;
        }


        public static async Task<string> GetApiKeyAsync(ILambdaContext context)
        {
            string apiKey = "";

            Dictionary<string, AIServiceProvider>? dictServiceProviders = await AppConfigSettings.GetAIServiceProvidersAsync(context);
            if (dictServiceProviders == null)
            {
                throw ResponseStatusFactory.Failed($"AI service providers setting not configured in AppConfig.");
            }

            if (dictServiceProviders.ContainsKey("openai"))
            {
                apiKey = dictServiceProviders["openai"].SecretKey;
            }
            else
            {
                throw ResponseStatusFactory.Failed($"OpenAI service provider in not configured.");
            }

            return apiKey;
        }

        public static async Task<bool> ValidChatConversationAsync(string conversationID, ILambdaContext context)
        {
            bool valid = false;

            if (FormatValue.NotEmptyValue(conversationID))
            {
                ConversationDb dbConversation = await DbCRUD<ConversationDb>.ReadAsync(conversationID, context);
                valid = FormatValue.NotNull(dbConversation);
            }

            return valid;
        }

        private static Conversation? ConversationFromDb(ConversationDb conversationDb)
        {
            Conversation? conversation = null;

            if (FormatValue.NotNull(conversationDb))
            {
                string rawTitle = conversationDb.Title ?? DefaultValue.EMPTY_STRING;
                rawTitle = rawTitle.Trim();

                string title60 = rawTitle.Length <= 60
                    ? rawTitle
                    : rawTitle.Substring(0, 60);

                conversation = new Conversation()
                {
                    ConversationID = conversationDb.ConversationID,
                    CreateDate = conversationDb.CreateDate,
                    RecentMessages = conversationDb.RecentMessages,
                    Title = title60,
                    Summary = conversationDb.Summary,
                    TtlEpochSeconds = conversationDb.TtlEpochSeconds,
                    AccountID = conversationDb.AccountID,
                    Type = conversationDb.ChatType,
                    IsDeleted = conversationDb.IsDeleted,
                    LastResponseID = conversationDb.LastResponseID,
                    LastCollectionTool = conversationDb.LastCollectionTool,
                    ActiveJourneyInstanceID = conversationDb.ActiveJourneyInstanceID,
                    ActiveJourneyType = conversationDb.ActiveJourneyType,
                    DeletedAtUtc = conversationDb.DeletedAtUtc,
                    JourneyCompletedAtUtc = conversationDb.JourneyCompletedAtUtc,
                    JourneyCompletionState = conversationDb.JourneyCompletionState,
                    JourneyStage = conversationDb.JourneyStage,
                    JourneyStatus = conversationDb.JourneyStatus,
                    LastCompletedJourneyAction = conversationDb.LastCompletedJourneyAction,
                    LastJourneyInstanceID = conversationDb.LastJourneyInstanceID,
                    LastJourneyStage = conversationDb.LastJourneyStage,
                    LastJourneyStatus = conversationDb.LastJourneyStatus,
                    LastJourneyType = conversationDb.LastJourneyType,
                    LastUpdate = conversationDb.LastUpdate,
                    LastUpdateEpochMs = conversationDb.LastUpdateEpochMs,
                    Runway = conversationDb.Runway,
                    Channel = conversationDb.Channel
                };
            }

            return conversation;
        }

        public static async Task<List<Conversation>> GetConversationsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<Conversation>? conversations = null;
            try
            {
                if (useCache)
                {
                    conversations = MemcachedStore.Get<List<Conversation>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_CONVERSATION_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.IsNull(conversations))
                {
                    conversations = new List<Conversation>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(organizationID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "Conversation",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<ConversationDb> conversationDbs = DbCRUD<ConversationDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(conversationDbs))
                    {

                        await foreach (ConversationDb conversationDb in conversationDbs)
                        {
                            Conversation? conversation = ConversationFromDb(conversationDb);
                            if (conversation != null)
                            {
                                conversations.Add(conversation);
                            }
                        }
                        if (useCache)
                        {
                            if (FormatValue.NotNull(conversations) && conversations.Count > 0)
                            {
                                MemcachedStore.AddOrUpdate<List<Conversation>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_CONVERSATION_FORMAT_KEY, organizationID), conversations, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AIOperation::GetConversationsAsync", ex, context);
                throw;
            }

            return conversations ?? new List<Conversation>();
        }

        public static async Task<string> CreateConversationAsync(
            string chatType,
            string organizationID,
            string message,
            ILambdaContext context,
            string channel = "")
        {
            string conversationID = FormatValue.NewID();

            try
            {
                ConversationDb dbConversation = new ConversationDb()
                {
                    ConversationID = conversationID,
                    CreateDate = DateTime.UtcNow,

                    RecentMessages =
                        string.Equals(
                            chatType,
                            ChatType.TypeToString(ChatType.Type.AIUtility),
                            StringComparison.OrdinalIgnoreCase)
                        ? new List<ChatMessage>()
                        : new List<ChatMessage>
                        {
                    new ChatMessage("user", message)
                        },

                    Title = conversationID,
                    AccountID = organizationID,
                    ChatType = chatType,
                    ActiveJourneyType = channel,
                    LastUpdate = DefaultValue.UtcNow(),
                    IsDeleted = false,
                    Runway = GetAlias(context),
                };

                await DbCRUD<ConversationDb>.CreateAsync(
                    dbConversation,
                    context);

                await RefreshConversationCacheAsync(
                    organizationID,
                    context,
                    false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    $"AIOperation::CreateConversationAsync",
                    ex,
                    context);

                throw;
            }

            return conversationID;
        }

        public static async Task RemoveConversationAsync(string organizationID, string conversationID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(conversationID))
                {
                    ConversationDb dbConversation = await DbCRUD<ConversationDb>.ReadAsync(conversationID, context);
                    if (FormatValue.NotNull(dbConversation))
                    {
                        await DbCRUD<ConversationDb>.DeleteAsync(conversationID, context);

                        // refresh cache
                        await RefreshConversationCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AIOperation::CreateConversationAsync", ex, context);
                throw;
            }
        }


#if false
        public static async Task<Conversation?> GetConversationAsync(string organizationID, string conversationID, ILambdaContext context, bool useCache = true)
        {
            Conversation? conversation = null;
            try
            {
                List<Conversation> conversations = await GetConversationsAsync(organizationID, context, useCache);
                if (FormatValue.NotNull(conversations))
                {
                    conversation = conversations.FirstOrDefault(c => c.ConversationID == conversationID);
                }

            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AIOperation::GetConversationsAsync", ex, context);
                throw;
            }
            return conversation;
        }
#endif
        public static async Task<Conversation?> GetConversationAsync(
            string? organizationID,
            string? conversationID,
            ILambdaContext? context,
            bool? useCache = true)
        {
            try
            {
                // IMPORTANT:
                // Single conversation reads should bypass
                // cached conversation lists to avoid stale
                // LastCollectionTool / LastResponseID values.
                var conversationDb =
                    await DbCRUD<ConversationDb>.ReadAsync(
                        conversationID,
                        context);

                if (conversationDb == null)
                    return null;

                if (!string.Equals(
                        conversationDb.AccountID,
                        organizationID,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                string rawTitle =
                    (conversationDb.Title ?? "")
                    .Trim();

                string title60 =
                    rawTitle.Length <= 60
                        ? rawTitle
                        : rawTitle.Substring(0, 60);

                return new Conversation()
                {
                    ConversationID =
                        conversationDb.ConversationID,

                    CreateDate =
                        conversationDb.CreateDate,

                    RecentMessages =
                        conversationDb.RecentMessages,

                    Title =
                        title60,

                    Summary =
                        conversationDb.Summary,

                    TtlEpochSeconds =
                        conversationDb.TtlEpochSeconds,

                    AccountID =
                        conversationDb.AccountID,

                    Type =
                        conversationDb.ChatType,

                    IsDeleted =
                        conversationDb.IsDeleted,

                    LastResponseID =
                        conversationDb.LastResponseID ?? "",

                    // IMPORTANT FIX
                    LastCollectionTool =
                        conversationDb.LastCollectionTool ?? ""
                };
            }
            catch (Exception ex)
                when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AIOperation::GetConversationAsync",
                    ex,
                    context);

                throw;
            }
        }

        public static async Task RefreshConversationCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<Conversation>? conversations = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    conversations = MemcachedStore.Get<List<Conversation>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_CONVERSATION_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(conversations) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    conversations = await GetConversationsAsync(accountID, context, false);

                    if (conversations.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<Conversation>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_CONVERSATION_FORMAT_KEY, accountID), conversations, context);
                    }
                }
            }
        }

        public static Conversation ConversationFromDB(ConversationDb db)
        {
            if (db == null) return new Conversation();

            // Normalize
            var createUtc = EnsureUtc(db.CreateDate);
            var lastUtc = EnsureUtc(db.LastUpdate);

            var lastEpoch = db.LastUpdateEpochMs;

            // If one is missing, derive it from the other
            if (lastEpoch <= 0 && lastUtc != default && lastUtc != DateTime.MinValue)
                lastEpoch = new DateTimeOffset(lastUtc).ToUnixTimeMilliseconds();

            if ((lastUtc == default || lastUtc == DateTime.MinValue) && lastEpoch > 0)
                lastUtc = DateTimeOffset.FromUnixTimeMilliseconds(lastEpoch).UtcDateTime;

            // Recent messages: never null
            var recent = db.RecentMessages ?? new List<ChatMessage>();

            return new Conversation
            {
                ConversationID = db.ConversationID,
                AccountID = db.AccountID,

                Title = db.Title ?? "",
                Summary = db.Summary ?? "",
                Type = db.ChatType ?? "",

                // IMPORTANT: do NOT stamp DateTime.UtcNow here
                CreateDate = createUtc == default ? db.CreateDate : createUtc,
                LastUpdate = lastUtc == default ? db.LastUpdate : lastUtc,
                LastUpdateEpochMs = lastEpoch,

                TtlEpochSeconds = db.TtlEpochSeconds,

                IsDeleted = db.IsDeleted,
                // If your API model has DeletedAtUtc, map it too:
                // DeletedAtUtc = EnsureUtc(db.DeletedAtUtc),

                RecentMessages = recent,
                LastResponseID = db.LastResponseID,
                LastCollectionTool = db.LastCollectionTool
            };
        }

        private static DateTime EnsureUtc(DateTime dt)
        {
            if (dt == default || dt == DateTime.MinValue) return dt;
            if (dt.Kind == DateTimeKind.Utc) return dt;
            if (dt.Kind == DateTimeKind.Local) return dt.ToUniversalTime();
            // Unspecified -> treat as UTC (since you store UTC)
            return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        }

        public static async Task<RecentChatsResponse> GetRecentChatsAsync(
            string accountId,
            long lastRecentChats,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(
                    accountId))
            {
                throw ResponseStatusFactory.BadRequest(
                    nameof(accountId));
            }

            /*
             * IMPORTANT:
             *
             * Recent Chats is used to restore the current conversation
             * and journey UI.
             *
             * Do not use the cached conversation list here because
             * ProcessChat updates ConversationDb.RecentMessages and
             * journey metadata independently of the conversation-list
             * cache.
             *
             * Reading directly from DynamoDB ensures RecentMessages,
             * journey stage/status, and title are current.
             */
            List<Conversation> conversations =
                await GetConversationsAsync(
                    accountId,
                    context,
                    useCache: false);

            int take =
                (int)Math.Clamp(
                    lastRecentChats <= 0
                        ? 10
                        : lastRecentChats,
                    1,
                    50);

            List<Conversation> recentConversations =
                conversations
                    .OrderByDescending(
                        c => c.LastUpdate)
                    .Take(
                        take)
                    .ToList();

            RecentChatsResponse response =
                LambdaResponseFactory
                    .Success<RecentChatsResponse>();

            response.TotatCount =
                recentConversations.Count;

            response.LastRecentConversations =
                take;

            response.Conversations =
                ToConversationViews(
                    recentConversations);

            return response;
        }

        private static List<ChatMessage> GetRecentMessages(Dictionary<string, AttributeValue> item)
        {
            if (item == null)
                return new List<ChatMessage>();

            if (!item.TryGetValue("RecentMessages", out var av) || av?.L == null)
                return new List<ChatMessage>();

            var list = new List<ChatMessage>(av.L.Count);

            foreach (var entry in av.L)
            {
                if (entry?.M == null)
                    continue;

                var role = entry.M.TryGetValue("Role", out var r) ? r.S ?? "" : "";
                var content = entry.M.TryGetValue("Content", out var t) ? t.S ?? "" : "";

                list.Add(new ChatMessage
                {
                    Role = role,
                    Content = content
                });
            }

            return list;
        }

        private static string? GetS(Dictionary<string, AttributeValue> item, string key)
            => item != null && item.TryGetValue(key, out var v) ? v.S : null;

        private static bool? GetBool(Dictionary<string, AttributeValue> item, string key)
            => item != null && item.TryGetValue(key, out var v) ? v.BOOL : null;

        private static long? GetNLong(Dictionary<string, AttributeValue> item, string key)
        {
            if (item == null) return null;
            if (!item.TryGetValue(key, out var v) || string.IsNullOrWhiteSpace(v.N)) return null;
            if (long.TryParse(v.N, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)) return n;
            return null;
        }

        private static DateTime? GetDateTimeIsoUtc(Dictionary<string, AttributeValue> item, string key)
        {
            var s = GetS(item, key);
            if (string.IsNullOrWhiteSpace(s)) return null;

            if (DateTime.TryParse(
                    s,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                    out var dt))
            {
                return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
            }

            return null;
        }

        public static async Task<Conversation?> GetConversationIfActiveAsync(string? organizationID, string? conversationID, ILambdaContext? context)
        {
            Conversation? conversation = await GetConversationAsync(organizationID, conversationID, context);
            if (conversation == null || conversation.IsDeleted)
                return null;

            return conversation;
        }

        public static async Task<DeleteChatResponse?> DeleteChatAsync(string organizationID, string conversationID, ILambdaContext context)
        {
            DeleteChatResponse? response = null;

            var conversation = await GetConversationAsync(organizationID, conversationID, context);
            if (conversation == null || conversation.IsDeleted)
            {
                response = new DeleteChatResponse
                {
                    ConversationID = conversationID,
                    Message = FormatValue.IsNull(conversation) ? "Conversation was not found!" : "Conversation is already deleted!",
                    Status = StatusStateType.StatusToString(StatusStateType.Type.Success)
                };

                return response;
            }

            await DbCRUD<ConversationDb>.DeleteAsync(conversationID, context);
            await RefreshConversationCacheAsync(organizationID, context, false);

            response = new DeleteChatResponse
            {
                ConversationID = conversationID,
                Message = "Conversation is deleted successfully!",
                Status = StatusStateType.StatusToString(StatusStateType.Type.Success),
                DeletedAt = DefaultValue.UtcNow()
            };

            return response;
        }

        private static List<ConversationView> ToConversationViews(List<Conversation>? conversations)
        {
            if (conversations == null || conversations.Count == 0)
                return new List<ConversationView>();

            return conversations
                .Select(ToConversationView)
                .ToList();
        }

        public static ConversationView ToConversationView(Conversation c)
        {
            return new ConversationView
            {
                ConversationID = c.ConversationID ?? "",
                AccountID = c.AccountID ?? "",
                Title = c.Title ?? "",
                Summary = c.Summary ?? "",
                Type = c.Type ?? "",
                IsDeleted = c.IsDeleted,
                TtlEpochSeconds = c.TtlEpochSeconds,
                LastUpdateEpochMs = c.LastUpdateEpochMs,
                CreateDate = c.CreateDate,
                LastUpdate = c.LastUpdate,
                RecentMessages = (c.RecentMessages ?? new List<ChatMessage>())
                    .Select(ToMessageView)
                    .ToList(),
                Channel = c.Channel,
                JourneyCompletedAtUtc = c.JourneyCompletedAtUtc,
                JourneyCompletionState = c.JourneyCompletionState,
                JourneyStage = c.JourneyStage,
                JourneyStatus = c.JourneyStatus,
                LastCompletedJourneyAction = c.LastCompletedJourneyAction,
                LastJourneyInstanceID = c.LastJourneyInstanceID,
                LastJourneyStage = c.LastJourneyStage,
                LastJourneyStatus = c.LastJourneyStatus,
                LastJourneyType = c.LastJourneyType,
            };
        }

        private static ConversationMessageView ToMessageView(
            ChatMessage message)
        {
            if (message == null)
            {
                return new ConversationMessageView();
            }

            string role =
                message.Role?.Trim()
                ?? DefaultValue.EMPTY_STRING;

            string content =
                message.Content
                ?? DefaultValue.EMPTY_STRING;

            List<ChatBlock> blocks =
                new List<ChatBlock>();

            bool isAssistant =
                string.Equals(
                    role,
                    "assistant",
                    StringComparison.OrdinalIgnoreCase);

            /*
             * ---------------------------------------------------------
             * STRUCTURED BLOCKS
             * ---------------------------------------------------------
             *
             * Prefer already-structured blocks when they exist.
             */
            if (message.Blocks != null &&
                message.Blocks.Count > 0)
            {
                blocks =
                    NormalizeAssistantBlocks(
                        message.Blocks);
            }
            /*
             * ---------------------------------------------------------
             * SERIALIZED ASSISTANT BLOCKS
             * ---------------------------------------------------------
             *
             * ProcessChat intentionally persists assistant UI blocks as
             * JSON text inside ChatMessage.Content because PocoDynamo
             * should not traverse JObject/JArray/JValue instances nested
             * inside ChatBlock.Data.
             *
             * Reconstruct the original ChatBlock[] here for API clients.
             */
            else if (
                isAssistant &&
                !string.IsNullOrWhiteSpace(
                    content))
            {
                blocks =
                    ParseAssistantMessageBlocks(
                        content);
            }

            /*
             * IMPORTANT:
             *
             * Once assistant Content has successfully been reconstructed
             * into real ChatBlock objects, do not also return the serialized
             * JSON as display text. Otherwise the frontend can render both
             * the raw JSON string and the structured UI card.
             *
             * User/plain-text assistant messages keep Content unchanged.
             */
            string displayContent =
                isAssistant &&
                blocks.Count > 0
                    ? DefaultValue.EMPTY_STRING
                    : content;

            return new ConversationMessageView
            {
                Role =
                    role,

                Content =
                    displayContent,

                Blocks =
                    blocks
            };
        }

        private static List<ChatBlock> ParseAssistantMessageBlocks(
            string content)
        {
            if (string.IsNullOrWhiteSpace(
                    content))
            {
                return new List<ChatBlock>();
            }

            string normalized =
                content.Trim();

            /*
             * Primary durable format written by ProcessChat:
             *
             * [
             *   {
             *     "type": "journey_form",
             *     ...
             *   }
             * ]
             */
            if (LooksLikeChatBlockJsonArray(
                    normalized))
            {
                try
                {
                    List<ChatBlock>? parsed =
                        JsonConvert.DeserializeObject<List<ChatBlock>>(
                            normalized);

                    if (parsed != null &&
                        parsed.Count > 0)
                    {
                        return NormalizeAssistantBlocks(
                            parsed);
                    }
                }
                catch (JsonException)
                {
                    /*
                     * Fall through to the compatibility parser below.
                     */
                }
            }

            List<ChatBlock> mapped =
                ChatBlockMapper.ParseAssistantBlocks(
                    normalized)
                ?? new List<ChatBlock>();

            return NormalizeAssistantBlocks(
                mapped);
        }

        private static List<ChatBlock> NormalizeAssistantBlocks(
            IEnumerable<ChatBlock>? blocks)
        {
            List<ChatBlock> result =
                new List<ChatBlock>();

            if (blocks == null)
            {
                return result;
            }

            foreach (ChatBlock? block in blocks)
            {
                if (block == null)
                {
                    continue;
                }

                /*
                 * Compatibility with older mapper output:
                 *
                 * {
                 *   "type": "text",
                 *   "data": {
                 *      "text": "[{ ... original ChatBlock JSON ... }]"
                 *   }
                 * }
                 *
                 * Unwrap that transport wrapper into the original blocks.
                 */
                if (string.Equals(
                        block.Type,
                        "text",
                        StringComparison.OrdinalIgnoreCase) &&
                    block.Data is Newtonsoft.Json.Linq.JObject data)
                {
                    string wrapped =
                        data["text"]?.ToString()?.Trim()
                        ?? DefaultValue.EMPTY_STRING;

                    if (LooksLikeChatBlockJsonArray(
                            wrapped))
                    {
                        try
                        {
                            List<ChatBlock>? nested =
                                JsonConvert.DeserializeObject<List<ChatBlock>>(
                                    wrapped);

                            if (nested != null &&
                                nested.Count > 0)
                            {
                                result.AddRange(
                                    nested.Where(
                                        item => item != null));

                                continue;
                            }
                        }
                        catch (JsonException)
                        {
                            /*
                             * Preserve the original block when wrapper
                             * deserialization fails.
                             */
                        }
                    }
                }

                result.Add(
                    block);
            }

            return result;
        }

        private static bool LooksLikeChatBlockJsonArray(
            string? value)
        {
            if (string.IsNullOrWhiteSpace(
                    value))
            {
                return false;
            }

            string trimmed =
                value.Trim();

            return trimmed.StartsWith(
                       "[",
                       StringComparison.Ordinal) &&
                   trimmed.EndsWith(
                       "]",
                       StringComparison.Ordinal);
        }

        public static async Task AddRecommendationAssetAsync(string recommendationID, AIAsset asset, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(recommendationID) || FormatValue.IsNull(asset))
            {
                // don't throw error
                return;
            }

            AIAssetManifest manifest = await GetRecommendationAssetManifestAsync(recommendationID, context);
            if (FormatValue.IsNull(manifest))
            {
                manifest = new AIAssetManifest();
            }

            AIRecommendationDb dbRecommendation = await DbCRUD<AIRecommendationDb>.ReadAsync(recommendationID, context);
            if (FormatValue.NotNull(dbRecommendation))
            {
                manifest =
                    JsonConvert.DeserializeObject<AIAssetManifest>(
                        dbRecommendation.AssetManifestJson)
                    ?? new AIAssetManifest();

                manifest.Assets.Add(asset);

                await UpdateRecommendationAssetManifestAsync(recommendationID, manifest, context);
            }
        }

        public static async Task<AIAssetManifest> GetRecommendationAssetManifestAsync(string recommendationID, ILambdaContext context)
        {
            AIAssetManifest manifest = new AIAssetManifest();
            if (FormatValue.NotEmptyValue(recommendationID))
            {
                AIRecommendationDb dbRecommendation = await DbCRUD<AIRecommendationDb>.ReadAsync(recommendationID, context);
                if (FormatValue.NotNull(dbRecommendation))
                {
                    manifest =
                        JsonConvert.DeserializeObject<AIAssetManifest>(
                            dbRecommendation.AssetManifestJson)
                        ?? new AIAssetManifest();
                }
            }

            return manifest;
        }

        public static async Task<AIAssetManifest> UpdateRecommendationAssetManifestAsync(string recommendationID, AIAssetManifest manifest, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(recommendationID))
            {
                AIRecommendationDb dbRecommendation = await DbCRUD<AIRecommendationDb>.ReadAsync(recommendationID, context);
                if (FormatValue.NotNull(dbRecommendation))
                {
                    if (FormatValue.IsNull(manifest))
                    {
                        manifest = new AIAssetManifest();
                    }

                    await DbCRUD<AIRecommendationDb>.UpdateAsync(recommendationID, context, put: () => new AIRecommendationDb
                    {
                        AssetManifestJson = JsonConvert.SerializeObject(manifest),
                        LastUpdate = DefaultValue.UtcNow()
                    });
                }
            }

            return manifest;
        }

        public static async Task RefreshOutreachScheduleCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<OutreachSchedule>? schedules = null;

            if (FormatValue.NotEmptyValue(accountID))
            {

                if (checkCacheExists)
                {
                    schedules = MemcachedStore.Get<List<OutreachSchedule>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_OUTREACH_SCHEDULE_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(schedules) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    schedules = await GetOutreachSchedulesAsync(accountID, context, false);

                    if (schedules.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<OutreachSchedule>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_OUTREACH_SCHEDULE_FORMAT_KEY, accountID), schedules, context);
                    }
                }
            }
        }


        private static OutreachSchedule? OutreachScheduleFromDb(OutreachScheduleDb dbItem)
        {
            OutreachSchedule? outreachSchedule = null;
            if (dbItem != null)
            {
                outreachSchedule = new OutreachSchedule()
                {
                    AccountID = dbItem.AccountID,
                    AssetID = dbItem.AssetID,
                    AssetType = dbItem.AssetType,
                    AttemptCount = dbItem.AttemptCount,
                    CompletedDate = dbItem.CompletedDate,
                    ConversationID = dbItem.ConversationID,
                    CreateDate = dbItem.CreateDate,
                    Description = dbItem.Description,
                    DonorGroupsJson = dbItem.DonorGroupsJson,
                    JourneyInstanceID = dbItem.JourneyInstanceID,
                    LastError = dbItem.LastError,
                    LastUpdate = dbItem.LastUpdate,
                    OutreachScheduleID = dbItem.OutreachScheduleID,
                    ProcessingDate = dbItem.ProcessingDate,
                    RetryAfterDate = dbItem.RetryAfterDate,
                    ScheduledDate = dbItem.ScheduledDate,
                    StatusState = dbItem.StatusState,
                    Title = dbItem.Title
                };
            }

            return outreachSchedule;
        }

        public static async Task<List<OutreachSchedule>> GetOutreachSchedulesAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<OutreachSchedule>? outreachSchedules = null;
            try
            {
                if (useCache)
                {
                    outreachSchedules = MemcachedStore.Get<List<OutreachSchedule>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_OUTREACH_SCHEDULE_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.IsNull(outreachSchedules))
                {
                    outreachSchedules = new List<OutreachSchedule>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(organizationID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "OutreachSchedule",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<OutreachScheduleDb> outreachScheduleDbs = DbCRUD<OutreachScheduleDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(outreachScheduleDbs))
                    {
                        await foreach (OutreachScheduleDb outreachScheduleDb in outreachScheduleDbs)
                        {
                            OutreachSchedule? outreachSchedule = OutreachScheduleFromDb(outreachScheduleDb);
                            if (outreachSchedule != null)
                            {
                                outreachSchedules.Add(outreachSchedule);
                            }
                        }
                        if (useCache)
                        {
                            if (FormatValue.NotNull(outreachSchedules) && outreachSchedules.Count > 0)
                            {
                                MemcachedStore.AddOrUpdate<List<OutreachSchedule>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_OUTREACH_SCHEDULE_FORMAT_KEY, organizationID), outreachSchedules, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AIOperation::GetOutreachSchedulesAsync", ex, context);
                throw;
            }

            return outreachSchedules ?? new List<OutreachSchedule>();
        }

        public static async Task<List<OutreachSchedule>> GetConversationOutreachSchedulesAsync(string organizationID, string conversationID, ILambdaContext context, bool useCache = true)
        {
            List<OutreachSchedule>? schedules = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    schedules = await GetOutreachSchedulesAsync(organizationID, context, useCache);
                    if (FormatValue.NotNull(schedules) && FormatValue.NotEmptyValue(conversationID))
                    {
                        schedules = schedules.Where(s => string.Equals(s.ConversationID, conversationID, StringComparison.OrdinalIgnoreCase)).ToList();
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AIOperation::GetConversationOutreachSchedulesAsync", ex, context);
                throw;
            }


            return schedules ?? new List<OutreachSchedule>();
        }

        public static async Task<AIRecommendationResult?> GetRecommendationResultAsync(string aiRecommendationID, ILambdaContext context)
        {
            AIRecommendationResult? result = null;

            if (FormatValue.NotEmptyValue(aiRecommendationID))
            {
                AIRecommendationDb db = await DbCRUD<AIRecommendationDb>.ReadAsync(aiRecommendationID, context);
                if (FormatValue.NotNull(db))
                {
                    if (FormatValue.NotEmptyValue(db.ResultJson))
                    {
                        result = JsonConvert.DeserializeObject<AIRecommendationResult>(db.ResultJson);
                        if (result != null)
                        {
                            string recommendedDescription = "";
                            AIRecommendedImage image = result.Images?.FirstOrDefault();
                            if (result.RecommendedValues != null)
                            {
                                recommendedDescription =
                                    result.RecommendedValues.TryGetValue(
                                        "description",
                                        out var value)
                                            ? Convert.ToString(value) ?? string.Empty
                                            : string.Empty;
                            }
                        }
                    }
                }
            }

            return result;
        }
    }
}
