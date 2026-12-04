using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Logger = ScanPay.Utility.Model.Logger;

namespace ScanPay.Utility.Model
{
    public class MemcachedStore
    {
        // {0} = organization_id | contains dashboard info for the org
        public const string DASHBOARD_INFO_FORMAT_KEY = "dashboard-info-{0}";

        // {0} = organization_id | contains list of campaign info for the org 
        public const string CAMPAIGN_INFO_LIST_FORMAT_KEY = "campaign-info-list-{0}";

        // {0} = campaignid | result string for the supported runway 
        public const string CAMPAIGN_RESULT_FORMAT_KEY = "campaign-result-{0}";

        // {0} = campaignid | intake settings 
        public const string CAMPAIGN_INTAKE_SETTINGS_FORMAT_KEY = "campaign-intake-settings-{0}";

        // {0} = runway | app config setting for the specified runway 
        public const string APP_CONFIG_SETTINGS_FORMAT_KEY = "app-config-settings-{0}";

        // {0} = runway | app config setting for the specified runway 
        public const string ENVIRONMENT_VARIABLES_FORMAT_KEY = "environment-variables-{0}";

        // {0} = organization_id | personalization info for the org
        public const string ORGANIZATION_PERSONALIZATION_SETTINGS_FORMAT_KEY = "organization-personalization-settings-{0}";

        // {0} = organization_id | profile for the org
        public const string ORGANIZATION_PROFILE_FORMAT_KEY = "organization-profile-{0}";

        // {0} = organization_id | profile for the org
        public const string ORGANIZATION_ABOUTUS_FORMAT_KEY = "organization-aboutus-{0}";

        // {0} = organization_id | list of locations
        public const string ORGANIZATION_LOCATIONS_FORMAT_KEY = "organization-locations-{0}";

        // {0} = organization_id | list of locations
        public const string ORGANIZATION_SENT_EMAILS_FORMAT_KEY = "organization-sent-emails-{0}";

        // {0} = organization_id | MASTER ORG ID as default
        public const string ORGANIZATION_REFERRAL_PROGRAMS_FORMAT_KEY = "organization-referral-programs-{0}";

        // {0} = organization_id | MASTER ORG ID as default
        public const string ORGANIZATION_ADDON_MENU_ITEMS_FORMAT_KEY = "organization-addon-menu-items-{0}";

        // {0} = organization_id | MASTER ORG ID as default
        public const string ORGANIZATION_SUBSCRIPTION_ADDON_ITEMS_FORMAT_KEY = "organization-subscription-addon-items-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_TRANSPORTATION_SERVICES_FORMAT_KEY = "organization-transportation-services-{0}";

        // {0} = organization_id = 00000000-0000-0000-0000-000000000000
        public const string ORGANIZATION_TRANSPORTATION_DATAFIELDS_FORMAT_KEY = "organization-transportation-datafields-00000000-0000-0000-0000-000000000000";

        // {0} = organization_id 
        public const string ORGANIZATION_CONVERSATION_FORMAT_KEY = "organization-conversation-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_SOCIAL_ACCOUNTS_FORMAT_KEY = "organization-social-accounts-{0}";

        // {0} = conversation_id 
        public const string CONVERSATION_OUTREACH_SCHEDULES_FORMAT_KEY = "conversation-outreach-schedules-{0}";

        // {0} = organization_id | profile json for the org
        public const string BULLETIN_ITEMS_FORMAT_KEY = "organization-bulletin-items-{0}";

        // {0} = organization_id | profile json for the org
        public const string VIDEO_ITEMS_FORMAT_KEY = "organization-video-items-{0}";


        // {0} = source_id
        public const string UPDATE_ITEMS_FORMAT_KEY = "source-update-items-{0}";

        // {0} = organization_id | accepted payment sources 
        public const string ORGANIZATION_OVERVIEW_FORMAT_KEY = "organization-overview-{0}";

        // {0} = organization_id | settings 
        public const string ORGANIZATION_SETTINGS_FORMAT_KEY = "organization-settings-{0}";

        // {0} = organization_id | settings 
        public const string ORGANIZATION_PAYMENT_SOURCES_FORMAT_KEY = "organization-payment-sources-{0}";

        public const string ORGANIZATION_INTAKE_RULES_FORMAT_KEY = "organization-intake-rules-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_STORES_FORMAT_KEY = "organization-stores-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_CLASSES_FORMAT_KEY = "organization-classes-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_OUTREACH_SCHEDULE_FORMAT_KEY = "organization-outreach-schedule-{0}";

        // {0} = active_class_id 
        public const string CLASS_PICKUPS_FORMAT_KEY = "class-pickups-{0}";

        // {0} = campaign_id - teams that a campaign owns
        public const string CAMPAIGN_TEAMS_FORMAT_KEY = "campaign-teams-{0}";

        // {0} = account_id - teams that an organization owns
        public const string ORGANIZATION_TEAMS_FORMAT_KEY = "organization-teams-{0}";

        // {0} = account_id - teams that an individual owns
        public const string SPONSOR_TEAMS_FORMAT_KEY = "sponsor-teams-{0}";

        // {0} = account_id - teams that an individual is a member of
        public const string INDIVIDUAL_TEAMS_FORMAT_KEY = "individual-teams-{0}";

        // {0} = team_id 
        public const string TEAM_MEMBERS_FORMAT_KEY = "team-members-{0}";

        // {0} = team_id 
        public const string TEAM_DASHBOARD_INFO_FORMAT_KEY = "team-dashboard-info-{0}";

        // {0} = individual_id / email
        public const string INDIVIDUAL_DASHBOARD_INFO_FORMAT_KEY = "individual-dashboard-info-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_TICKET_EVENTS_FORMAT_KEY = "organization-ticket-events-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_RAFFLE_EVENTS_FORMAT_KEY = "organization-raffle-events-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_AUCTION_EVENTS_FORMAT_KEY = "organization-auction-events-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_STORE_ITEMS_FORMAT_KEY = "organization-store-items-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_STORE_ITEM_ATTRIBUTES_FORMAT_KEY = "organization-store-item-attributes-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_TICKETS_FORMAT_KEY = "organization-event-tickets-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_TICKET_PRICE_CATEGORY_FORMAT_KEY = "organization-price-categories-v2-{0}";

        // {0} = event_id 
        public const string ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY = "organization-event-ticket-types-{0}";

        // {0} = event_id 
        public const string ORGANIZATION_EVENT_SPONSORSHIP_PACKAGES_FORMAT_KEY = "organization-event-sponsorship-packages-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_TICKET_ATTRIBUTES_FORMAT_KEY = "organization-ticket-attributes-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_STAFF_LIST_FORMAT_KEY = "organization-staff-list-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_FREE_TRIALS_FORMAT_KEY = "organization-free-trials-{0}";

        // {0} = organization_id -- list of contact IDs
        public const string ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY = "organization-donor-contacts-{0}";

        // {0} = contact_id -- individual contact
        public const string DONOR_CONTACT_FORMAT_KEY = "donor-contact-{0}";

        // {0} = group_id -- list of contact IDs 
        public const string GROUP_DONOR_CONTACTS_FORMAT_KEY = "group-donor-contacts-{0}";

        // {0} = organization_id -- list of donor contact groups 
        public const string ORGANIZATION_DONOR_CONTACT_GROUPS_FORMAT_KEY = "organization-donor-contact-groups-{0}";

        // {0} = source_id -- list of source fields 
        public const string SOURCE_FIELDS_FORMAT_KEY = "source-fields-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_EMAIL_ADDRESSES_FORMAT_KEY = "organization-email-addresses-{0}";

        // {0} = class_id 
        public const string ACTIVE_CLASSES_FORMAT_KEY = "active-classes-{0}";

        // {0} = contact_id 
        public const string DONOR_CONTACT_NOTES_FORMAT_KEY = "donor-contact-notes-{0}";

        // {0} = contact_id 
        public const string DONOR_CONTACT_DOCUMENTS_FORMAT_KEY = "donor-contact-documents-{0}";

        // {0} = contact_id 
        public const string DONOR_CONTACT_PLEDGES_FORMAT_KEY = "donor-contact-pledges-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_SCHEDULE_NOTIFICATION_FORMAT_KEY = "organization-schedule-notifications-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_EMAIL_TEMPLATES_FORMAT_KEY = "organization-email-templates-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_TRACKABLE_ACTIONS_FORMAT_KEY = "organization-trackable-actions-{0}";

        // {0} = organization_id-trigger_event 
        public const string ORGANIZATION_TRIGGER_RESULT_FORMAT_KEY = "organization-trigger-result-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_PROMO_CODES_FORMAT_KEY = "organization-promo-codes-{0}";

        // {0} = organization_id 
        public const string ORGANIZATION_SUBSCRIPTION_INFO_FORMAT_KEY = "organization-subscription-info-{0}";

        // {0} = community_id 
        public const string COMMUNITY_MEMBERS_FORMAT_KEY = "community-members-{0}";

        // {0} = organization_id 
        public const string COMMUNITY_DASHBOARDINFO_FORMAT_KEY = "community-dashboardinfo-{0}";

        // {0} = member_id 
        public const string MEMBER_COMMUNITIES_FORMAT_KEY = "member-communities-{0}";

        // {0} = community_id -- 00000000-0000-0000-0000-000000000000 -> platform  
        public const string SPOTLIGHT_ITEMS_FORMAT_KEY = "spotlight-items-{0}";

        // {0} = runway | list of Resource Center content items
        public const string RESOURCE_CENTER_CONTENT_ITEMS_FORMAT_KEY = "resource-center-content-items-{0}";

        // {0} = runway | list of Resource Center testimonials
        public const string RESOURCE_CENTER_TESTIMONIALS_FORMAT_KEY = "resource-center-testimonials-{0}";

        // {0} = community_id   
        public const string ARTIFACT_ITEMS_FORMAT_KEY = "artifact-items-{0}";

        // {0} = pledge_id 
        public const string PLEDGE_PAYMENTS_FORMAT_KEY = "pledge-payments-{0}";

        // {0} = referrer_id 
        public const string REFERRALS_FORMAT_KEY = "referrals-{0}";

        // {0} = account_id 
        public const string REFERRAL_CREDIT_FORMAT_KEY = "referral-credit-{0}";

        // {0} = individual_id | settings 
        public const string INDIVIDUAL_SETTINGS_FORMAT_KEY = "individual-settings-{0}";

        // {0} = subscription_id
        public const string SUBSCRIPTION_FORMAT_KEY = "subscription-{0}";

        // {0} = order_id 
        public const string ORDER_ITEMS_FORMAT_KEY = "order-items-{0}";

        // {0} = order_id 
        public const string TICKET_ORDER_ITEMS_FORMAT_KEY = "ticket-order-items-{0}";

        // {0} = order_id 
        public const string TICKET_ORDER_INFO_RESPONSE_FORMAT_KEY = "ticket-order-info-{0}";

        // {0} = order_id 
        public const string CLASS_ORDER_ITEMS_FORMAT_KEY = "class-order-items-{0}";

        // {0} = order_id 
        public const string CLASS_ORDER_INFO_RESPONSE_FORMAT_KEY = "class-order-info-{0}";

        // {0} = order_id 
        public const string RAFFLE_ORDER_INFO_RESPONSE_FORMAT_KEY = "raffle-order-info-{0}";

        // {0} = event_id 
        public const string AUCTION_EVENT_ITEMS_FORMAT_KEY = "auction-event-items-{0}";

        // {0} = auction_item_id 
        public const string AUCTION_ITEM_BIDS_FORMAT_KEY = "auction-item-bids-{0}";

        // {0} = qrcode_id | info 
        public const string QRCODE_INFO_FORMAT_KEY = "qrcode-info-{0}";

        // {0} = event_id 
        public const string EVENT_PRIZES_FORMAT_KEY = "event-prize-{0}";

        // {0} = event_id 
        public const string EVENT_DRAWINGS_FORMAT_KEY = "event-drawing-{0}";

        // {0} = user_id | wallet 
        public const string WALLET_FORMAT_KEY = "wallet-{0}";

        //{0} = account type - organization, individual,...,etc
        public const string CATEGORIES_FORMAT_KEY = "{0}-categories";

        // {0} = bucket-key
        public const string MARKETING_EMAIL_CONTENT_FORMAT_KEY = "marketing-email-content-{0}";

        // {0} = emailname-runway 
        public const string EMAIL_CONTENT_FORMAT_KEY = "email-content-{0}";

        // {0} = template name: crm email template / flyer email template 
        public const string EMAIL_TEMPLATE_FORMAT_KEY = "email-template-{0}";

        // {0} = individual account id 
        public const string SPONSORED_CAMPAIGNS_FORMAT_KEY = "sponsored-campaigns-{0}";

        // {0} = content template name: 
        public const string CONTENT_TEMPLATE_FORMAT_KEY = "content-template-{0}";

        // {0} = user_id | crypto wallet 
        public const string CRYPTO_WALLET_FORMAT_KEY = "crypto-wallet-{0}";

        // {0} = account_id | processor info 
        public const string PROCESSOR_ACCOUNT_INFO_FORMAT_KEY = "processor-info-{0}";

        // {0} = short code | url 
        public const string TINY_URL_FORMAT_KEY = "tiny-url-{0}";


        public const string ACTIVE_REWARDS_POINTS_FORMAT_KEY = "active-rewards-points-{0}";
        public const string ACTIVE_LOYALTY_OFFER_FORMAT_KEY = "active-loyalty-offer-{0}";
        public const string ACTIVE_GIFT_CARD_FORMAT_KEY = "active-gift-card-{0}";
        public const string ACTIVE_FUNDING_PROJECT_FORMAT_KEY = "active-funding-project-{0}";

        public const string TEMPLATE_CONTENT = "template-content";
        public const string SCHEDULE_PAYMENT_FREQUENCIES = "recurring-frequencies";

        public const string USER_SETTINGS_FORMAT_KEY = "user-setting-{0}";
        public const string USER_SCHEDULE_PAYMENTS_FORMAT_KEY = "user-schedule-payments-{0}";
        public const string USER_RELOADABLE_CARD_FORMAT_KEY = "user-reloadable-card-{0}";
        public const string USER_GIFT_CARD_FORMAT_KEY = "user-gift-card-{0}";
        public const string USER_LOYALTY_OFFER_FORMAT_KEY = "user-loyalty-offer-{0}";
        public const string USER_REWARDS_POINTS_FORMAT_KEY = "user-rewards-points-{0}";

        // {0} = user_id | profile for the user
        public const string USER_PROFILE_FORMAT_KEY = "user-profile-{0}";

        // {0} = account_id 
        public const string ACCOUNT_MESSAGES_FORMAT_KEY = "account-messages-{0}";

        //{0} = command id (unique name)
        public const string SQL_COMMAND = "sql-command-{0}";

        //{0} = execution-key/id (unique id)
        public const string SQL_COMMAND_RESULT = "sql-command-result-{0}";

        public const string TOKEN_GLOSSARY = "token-glossary";

        public const string EVENT_TYPE_ICONS_KEY = "event-type-icons";

        public const string SPONSORSHIP_PACKAGE_ICONS_KEY = "sponsorship-package-icons";

        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        public static string GetCacheKey(string formatKey, string id)
        {
            if (string.IsNullOrWhiteSpace(formatKey))
                throw ResponseStatusFactory.BadRequest("formatKey is required.");

            if (string.IsNullOrWhiteSpace(id))
                throw ResponseStatusFactory.BadRequest("id is required.");

            return string.Format(formatKey, id.Trim());
        }

        private static DateTime GetDefaultExpireAtUtc(ILambdaContext? context)
        {
            // Assumes ConfigurationCachePolicy is in HOURS.
            var hours = LambdaEnvironment.ConfigurationCachePolicy(context);
            if (hours <= 0)
            {
                hours = 1;
            }

            return DateTime.UtcNow.AddHours(hours);
        }

        private static string SafeSerialize<T>(T value)
        {
            return JsonConvert.SerializeObject(value, JsonSettings);
        }

        private static T? SafeDeserialize<T>(string json, string operation, string key, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(json))
                return default;

            try
            {
                return JsonConvert.DeserializeObject<T>(json, JsonSettings);
            }
            catch (Exception ex)
            {
                Logger.Error($"{operation} deserialize failed. key={key}", ex, context);
                throw new ResponseStatusException(ResponseStatus.StatusCode.INTERNAL_SERVER_ERROR, $"Invalid cached JSON for key '{key}'.");
            }
        }

        private static void DiagnosticLog(ILambdaContext? context, string message)
        {
            LambdaEnvironment.LogBootstrapDiagnostic(
                context,
                $"MemcachedStore.{message}");
        }

        private static Dictionary<string, T> ReadDictionary<T>(string key, ILambdaContext? context, string operation)
        {
            var raw = MemcachedOperation.Get(key);

            if (string.IsNullOrWhiteSpace(raw))
                return new Dictionary<string, T>(StringComparer.Ordinal);

            var dict = SafeDeserialize<Dictionary<string, T>>(raw, operation, key, context);
            return dict ?? new Dictionary<string, T>(StringComparer.Ordinal);
        }

        private static async Task<Dictionary<string, T>> ReadDictionaryAsync<T>(string key, ILambdaContext? context, string operation)
        {
            var raw = await MemcachedOperation.GetAsync(key);

            if (string.IsNullOrWhiteSpace(raw))
                return new Dictionary<string, T>(StringComparer.Ordinal);

            var dict = SafeDeserialize<Dictionary<string, T>>(raw, operation, key, context);
            return dict ?? new Dictionary<string, T>(StringComparer.Ordinal);
        }

        private static bool UpsertRaw(string key, string json, ILambdaContext? context, DateTime? expireAtUtc = null)
        {
            var existing = MemcachedOperation.Get(key);
            var expires = expireAtUtc ?? GetDefaultExpireAtUtc(context);

            return string.IsNullOrWhiteSpace(existing)
                ? MemcachedOperation.Add(key, json, expires)
                : MemcachedOperation.Update(key, json, expires);
        }

        private static async Task<bool> UpsertRawAsync(string key, string json, ILambdaContext? context, DateTime? expireAtUtc = null)
        {
            var existing = await MemcachedOperation.GetAsync(key);
            var expires = expireAtUtc ?? GetDefaultExpireAtUtc(context);

            return string.IsNullOrWhiteSpace(existing)
                ? await MemcachedOperation.AddAsync(key, json, expires)
                : await MemcachedOperation.UpdateAsync(key, json, expires);
        }

        public static bool AddItem<T>(string key, string id, T? item, ILambdaContext? context)
        {
            return AddOrUpdateItem(key, id, item, GetDefaultExpireAtUtc(context), context);
        }

        public static Task<bool> AddItemAsync<T>(string key, string id, T item, ILambdaContext? context)
        {
            return AddOrUpdateItemAsync(key, id, item, GetDefaultExpireAtUtc(context), context);
        }

        public static bool AddItem<T>(string key, string id, T item, TimeSpan expireSpan, ILambdaContext? context)
        {
            return AddOrUpdateItem(key, id, item, DateTime.UtcNow.Add(expireSpan), context);
        }

        public static Task<bool> AddItemAsync<T>(string key, string id, T item, TimeSpan expireSpan, ILambdaContext? context)
        {
            return AddOrUpdateItemAsync(key, id, item, DateTime.UtcNow.Add(expireSpan), context);
        }

        public static bool AddItem<T>(string key, string id, T item, DateTime expireAt, ILambdaContext? context)
        {
            return AddOrUpdateItem(key, id, item, expireAt.ToUniversalTime(), context);
        }

        public static Task<bool> AddItemAsync<T>(string key, string id, T item, DateTime expireAt, ILambdaContext? context)
        {
            return AddOrUpdateItemAsync(key, id, item, expireAt.ToUniversalTime(), context);
        }

        public static bool AddOrUpdateItem<T>(string key, string id, T item, DateTime expireAtUtc, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw ResponseStatusFactory.BadRequest("key is required.");

            if (string.IsNullOrWhiteSpace(id))
                throw ResponseStatusFactory.BadRequest("id is required.");

            try
            {
                var dict = ReadDictionary<T>(key, context, nameof(AddOrUpdateItem));
                dict[id] = item; // overwrite instead of throwing on duplicate
                return UpsertRaw(key, SafeSerialize(dict), context, expireAtUtc);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(AddOrUpdateItem), ex, context);
                throw;
            }
        }

        public static async Task<bool> AddOrUpdateItemAsync<T>(string key, string id, T item, DateTime expireAtUtc, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw ResponseStatusFactory.BadRequest("key is required.");

            if (string.IsNullOrWhiteSpace(id))
                throw ResponseStatusFactory.BadRequest("id is required.");

            try
            {
                var dict = await ReadDictionaryAsync<T>(key, context, nameof(AddOrUpdateItemAsync));
                dict[id] = item;
                return await UpsertRawAsync(key, SafeSerialize(dict), context, expireAtUtc);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(AddOrUpdateItemAsync), ex, context);
                throw;
            }
        }

        public static T? GetItem<T>(
            string key,
            string id,
            ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key) ||
                string.IsNullOrWhiteSpace(id))
            {
                return default;
            }

            try
            {
                if (context == null) 
                {
                    return default;
                }

                Dictionary<string, T> dict =
                    ReadDictionary<T>(
                        key,
                        context,
                        nameof(GetItem));

                return dict.TryGetValue(
                    id,
                    out T? item)
                    ? item
                    : default;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    nameof(GetItem),
                    ex,
                    context);

                throw;
            }
        }

        public static async Task<T?> GetItemAsync<T>(string key, string id, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(id))
                return default;

            try
            {
                var dict = await ReadDictionaryAsync<T>(key, context, nameof(GetItemAsync));
                return dict.TryGetValue(id, out var item) ? item : default;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(GetItemAsync), ex, context);
                throw;
            }
        }

        public static bool UpdateItem<T>(string key, string id, T? item, ILambdaContext? context)
        {
            return UpdateItem(key, id, item, GetDefaultExpireAtUtc(context), context);
        }

        public static Task<bool> UpdateItemAsync<T>(string key, string id, T item, ILambdaContext? context)
        {
            return UpdateItemAsync(key, id, item, GetDefaultExpireAtUtc(context), context);
        }

        public static bool UpdateItem<T>(string key, string id, T item, TimeSpan expireSpan, ILambdaContext? context)
        {
            return UpdateItem(key, id, item, DateTime.UtcNow.Add(expireSpan), context);
        }

        public static Task<bool> UpdateItemAsync<T>(string key, string id, T item, TimeSpan expireSpan, ILambdaContext? context)
        {
            return UpdateItemAsync(key, id, item, DateTime.UtcNow.Add(expireSpan), context);
        }

        public static bool UpdateItem<T>(string key, string id, T item, DateTime expireAtUtc, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(id))
                return false;

            try
            {
                var dict = ReadDictionary<T>(key, context, nameof(UpdateItem));
                if (!dict.ContainsKey(id))
                    return false;

                dict[id] = item;
                return UpsertRaw(key, SafeSerialize(dict), context, expireAtUtc.ToUniversalTime());
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(UpdateItem), ex, context);
                throw;
            }
        }

        public static async Task<bool> UpdateItemAsync<T>(string key, string id, T item, DateTime expireAtUtc, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(id))
                return false;

            try
            {
                var dict = await ReadDictionaryAsync<T>(key, context, nameof(UpdateItemAsync));
                if (!dict.ContainsKey(id))
                    return false;

                dict[id] = item;
                return await UpsertRawAsync(key, SafeSerialize(dict), context, expireAtUtc.ToUniversalTime());
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(UpdateItemAsync), ex, context);
                throw;
            }
        }

        public static bool DeleteItem<T>(string key, string id, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(id))
                return false;

            try
            {
                var dict = ReadDictionary<T>(key, context, nameof(DeleteItem));
                if (!dict.Remove(id))
                    return false;

                return UpsertRaw(key, SafeSerialize(dict), context, GetDefaultExpireAtUtc(context));
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(DeleteItem), ex, context);
                throw;
            }
        }

        public static async Task<bool> DeleteItemAsync<T>(string key, string id, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(id))
                return false;

            try
            {
                var dict = await ReadDictionaryAsync<T>(key, context, nameof(DeleteItemAsync));
                if (!dict.Remove(id))
                    return false;

                return await UpsertRawAsync(key, SafeSerialize(dict), context, GetDefaultExpireAtUtc(context));
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(DeleteItemAsync), ex, context);
                throw;
            }
        }

        public static bool AddOrUpdate<T>(string key, T value, ILambdaContext? context, int expiresInDays = 3)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw ResponseStatusFactory.BadRequest("key is required.");

            if (expiresInDays <= 0)
                expiresInDays = 1;

            var elapsed = Stopwatch.StartNew();
            DiagnosticLog(context, $"AddOrUpdate.start key={key} expires_days={expiresInDays}");

            try
            {
                bool stored =
                    UpsertRaw(
                        key,
                        SafeSerialize(value),
                        context,
                        DateTime.UtcNow.AddDays(expiresInDays));

                DiagnosticLog(
                    context,
                    $"AddOrUpdate.end key={key} stored={stored} elapsed_ms={elapsed.ElapsedMilliseconds}");

                return stored;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                DiagnosticLog(
                    context,
                    $"AddOrUpdate.error key={key} elapsed_ms={elapsed.ElapsedMilliseconds} error={ex.GetType().Name}");

                Logger.Error(nameof(AddOrUpdate), ex, context);
                throw;
            }
        }

        public static bool AddOrUpdate<T>(string key, T value, ILambdaContext? context, DateTime dtExpireAt)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw ResponseStatusFactory.BadRequest("key is required.");

            var elapsed = Stopwatch.StartNew();
            DiagnosticLog(context, $"AddOrUpdateAt.start key={key}");

            try
            {
                bool stored =
                    UpsertRaw(
                        key,
                        SafeSerialize(value),
                        context,
                        dtExpireAt.ToUniversalTime());

                DiagnosticLog(
                    context,
                    $"AddOrUpdateAt.end key={key} stored={stored} elapsed_ms={elapsed.ElapsedMilliseconds}");

                return stored;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                DiagnosticLog(
                    context,
                    $"AddOrUpdateAt.error key={key} elapsed_ms={elapsed.ElapsedMilliseconds} error={ex.GetType().Name}");

                Logger.Error(nameof(AddOrUpdate), ex, context);
                throw;
            }
        }

        public static T? Get<T>(string key, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key))
                return default;

            var elapsed = Stopwatch.StartNew();
            DiagnosticLog(context, $"Get.start key={key}");

            try
            {
                var raw = MemcachedOperation.Get(key);
                T? value = string.IsNullOrWhiteSpace(raw)
                    ? default
                    : SafeDeserialize<T>(raw, nameof(Get), key, context);

                DiagnosticLog(
                    context,
                    $"Get.end key={key} hit={!string.IsNullOrWhiteSpace(raw)} elapsed_ms={elapsed.ElapsedMilliseconds}");

                return value;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                DiagnosticLog(
                    context,
                    $"Get.error key={key} elapsed_ms={elapsed.ElapsedMilliseconds} error={ex.GetType().Name}");

                Logger.Error(nameof(Get), ex, context);
                throw;
            }
        }

        public static async Task<T?> GetAsync<T>(string key, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key))
                return default;

            var elapsed = Stopwatch.StartNew();
            DiagnosticLog(context, $"GetAsync.start key={key}");

            try
            {
                var raw = await MemcachedOperation.GetAsync(key);
                T? value = string.IsNullOrWhiteSpace(raw)
                    ? default
                    : SafeDeserialize<T>(raw, nameof(GetAsync), key, context);

                DiagnosticLog(
                    context,
                    $"GetAsync.end key={key} hit={!string.IsNullOrWhiteSpace(raw)} elapsed_ms={elapsed.ElapsedMilliseconds}");

                return value;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                DiagnosticLog(
                    context,
                    $"GetAsync.error key={key} elapsed_ms={elapsed.ElapsedMilliseconds} error={ex.GetType().Name}");

                Logger.Error(nameof(GetAsync), ex, context);
                throw;
            }
        }

        public static bool Delete(string key, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            try
            {
                return MemcachedOperation.Delete(key);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(Delete), ex, context);
                throw;
            }
        }

        public static async Task<bool> DeleteAsync(string key, ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            try
            {
                return await MemcachedOperation.DeleteAsync(key);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(nameof(DeleteAsync), ex, context);
                throw;
            }
        }

        public void FlushAll()
        {
            MemcachedOperation.FlushAll();
        }

        public async Task FlushAllAsync()
        {
            await MemcachedOperation.FlushAllAsync();
        }

        public void FlushItem(string key)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                MemcachedOperation.Delete(key);
            }
        }

        public async Task FlushItemAsync(string key)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                await MemcachedOperation.DeleteAsync(key);
            }
        }
    }
}
