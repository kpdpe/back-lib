using Amazon.DynamoDBv2.Model;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Organization.Model;
using ScanPay.PromoCode.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Subscription.Model
{
    public class SubscriptionOperation : BaseLambdaClass
    {
        // subscriptionID = $"{accountype}-{subscriptiontype}"... organization-basic
        public static async Task<DataModel.Model.Subscription> GetSubscriptionAsync(string subscriptionID, ILambdaContext context, bool useCache = true)
        {
            DataModel.Model.Subscription subscription = null;

            if (useCache)
            {
                subscription = MemcachedStore.Get<DataModel.Model.Subscription>(
                    MemcachedStore.GetCacheKey(MemcachedStore.SUBSCRIPTION_FORMAT_KEY, subscriptionID), context);
            }

            if (FormatValue.IsNull(subscription))
            {
                SubscriptionDb dbSubscription = await DbCRUD<SubscriptionDb>.ReadAsync(subscriptionID, context);
                if (FormatValue.NotNull(dbSubscription))
                {
                    subscription = new DataModel.Model.Subscription()
                    {
                        AccountType = dbSubscription.AccountType,
                        Prices = dbSubscription.Prices,
                        CampaignAllowance = dbSubscription.CampaignAllowance,
                        CRMFeatureSupported = dbSubscription.CRMFeatureSupported,
                        ReportingFeatureSupported = dbSubscription.ReportingFeatureSupported,
                        CommunitySupport = dbSubscription.CommunitySupport,
                        LastUpdate = dbSubscription.LastUpdate,
                        MonthlyEmailAllowance = dbSubscription.MonthlyEmailAllowance,
                        MonthlySMSCreditsAllowance = dbSubscription.SMSCreditsAllowance,
                        Name = dbSubscription.Name,
                        StaffAllowance = dbSubscription.StaffAllowance,
                        StoreAllowance = dbSubscription.StoreAllowance,
                        TicketAllowance = dbSubscription.TicketAllowance,
                        ClassAllowance = dbSubscription.ClassAllowance,
                        RaffleAllowance = dbSubscription.RaffleAllowance,
                        AuctionAllowance = dbSubscription.AuctionAllowance,
                        ContactAllowance = dbSubscription.ContactAllowance,
                        SMSCreditsAllowance = dbSubscription.SMSCreditsAllowance,
                        StoreTracking = dbSubscription.StoreTracking,
                        DesignateBankAccount = dbSubscription.DesignateBankAccount,
                        ChannelFees = dbSubscription.ChannelFees,
                        UpsellMessage = dbSubscription.UpsellMessage,
                        BenefitsMessage = dbSubscription.BenefitsMessage,
                    };

                    if (useCache)
                    {
                        if (FormatValue.NotNull(subscription))
                        {
                            MemcachedStore.AddOrUpdate<DataModel.Model.Subscription>(MemcachedStore.GetCacheKey(MemcachedStore.SUBSCRIPTION_FORMAT_KEY, subscriptionID), subscription, context);
                        }
                    }
                }
            }

            return subscription;
        }

        public static SubscriptionActivity SubscriptionActivityFromDb(SubscriptionActivityDb dbActivity, ILambdaContext context)
        {
            SubscriptionActivity activity = null;

            if (FormatValue.NotNull(dbActivity))
            {
                activity = new SubscriptionActivity()
                {
                    ActivityID = dbActivity.SubscriptionActivityID,
                    AccountID = dbActivity.AccountID,
                    AuctionsClosed = dbActivity.AuctionsClosed,
                    AuctionsCreated = dbActivity.AuctionsCreated,
                    AuctionsOpened = dbActivity.AuctionsOpened,
                    CampaignsClosed = dbActivity.CampaignsClosed,
                    CampaignsCreated = dbActivity.CampaignsCreated,
                    CampaignsOpened = dbActivity.CampaignsOpened,
                    ContactsAdded = dbActivity.ContactsAdded,
                    ContactsCount = dbActivity.ContactsCount,
                    ContactsRemoved = dbActivity.ContactsRemoved,
                    CreateDate = dbActivity.CreateDate,
                    EmailCount = dbActivity.EmailCount,
                    MonthlyEmailsSent = dbActivity.MonthlyEmailsSent,
                    MonthlyEmailRemaining = dbActivity.MonthlyEmailRemaining,
                    MonthlySMSCreditsRemaining = dbActivity.MonthlySMSCreditsRemaining,
                    MonthlySMSCreditsUsed = dbActivity.MonthlySMSCreditsUsed,
                    AddOnMonthlySMSCreditsPurchased = dbActivity.AddOnMonthlySMSCreditsPurchased,
                    Frequency = dbActivity.Frequency,
                    LastUpdate = dbActivity.LastUpdate,
                    RafflesClosed = dbActivity.RafflesClosed,
                    RafflesCreated = dbActivity.RafflesCreated,
                    RafflesOpened = dbActivity.RafflesOpened,
                    StaffMembersCount = dbActivity.StaffMembersCount,
                    StaffMembersAdded = dbActivity.StaffMembersAdded,
                    StaffMembersRemoved = dbActivity.StaffMembersRemoved,
                    StoresClosed = dbActivity.StoresClosed,
                    StoresCreated = dbActivity.StoresCreated,
                    StoresOpened = dbActivity.StoresOpened,
                    Subscription = dbActivity.Subscription,
                    TicketEventsClosed = dbActivity.TicketEventsClosed,
                    TicketEventsCreated = dbActivity.TicketEventsCreated,
                    TicketEventsOpened = dbActivity.TicketEventsOpened,
                    ClassesClosed = dbActivity.ClassesClosed,
                    ClassesCreated = dbActivity.ClassesCreated,
                    ClassesOpened = dbActivity.ClassesOpened,
                    YearMonth = dbActivity.YearMonth,
                    Runway = FormatValue.EmptyValue(dbActivity.Runway) ? GetAlias(context) : dbActivity.Runway,
                    AddOnRafflesPurchased = dbActivity.AddOnRafflesPurchased,
                    AddOnRafflesClaimed = dbActivity.AddOnRafflesClaimed,
                    AuctionsRemaining = dbActivity.AuctionsRemaining,
                    AddOnMonthlyBranding = dbActivity.AddOnMonthlyBranding,
                    AddOnMonthlyBICapabilities = dbActivity.AddOnMonthlyBICapabilities,
                    AddOnStoresPurchased = dbActivity.AddOnStoresPurchased,
                    AddOnStoresClaimed = dbActivity.AddOnStoresClaimed,
                    AddOnClassesPurchased = dbActivity.AddOnClassesPurchased,
                    AddOnClassesClaimed = dbActivity.AddOnClassesClaimed,
                    AddOnContactsPurchased = dbActivity.AddOnContactsPurchased,
                    AddOnContactsClaimed = dbActivity.AddOnContactsClaimed,
                    AddOnAuctionsPurchased = dbActivity.AddOnAuctionsPurchased,
                    AddOnAuctionsClaimed = dbActivity.AddOnAuctionsClaimed,
                    AddOnMonthlyAICapabilities = dbActivity.AddOnMonthlyAICapabilities,
                    AddOnMonthlyEmailsPurchased = dbActivity.AddOnMonthlyEmailsPurchased,
                    AddOnMonthlyPrioritySupport = dbActivity.AddOnMonthlyPrioritySupport,
                    AddOnTicketEventsPurchased = dbActivity.AddOnTicketEventsPurchased,
                    AddOnTicketEventsClaimed = dbActivity.AddOnTicketEventsClaimed,
                    ClassesRemaining = dbActivity.ClassesRemaining,
                    ContactsRemaining = dbActivity.ContactsRemaining,
                    MonthlyEmailOverage = dbActivity.MonthlyEmailOverage,
                    RafflesRemaining = dbActivity.RafflesRemaining,
                    StoresRemaining = dbActivity.StoresRemaining,
                    TicketEventsRemaining = dbActivity.TicketEventsRemaining
                };
            }

            return activity;
        }

        public static async Task<SubscriptionActivity> GetSubscriptionActivityAsync(string accountID, string month, ILambdaContext context)
        {
            SubscriptionActivity activity = null;
            try
            {
                List<SubscriptionActivity> activities = await GetSubscriptionActivitiesAsync(accountID, context);
                if (FormatValue.NotNull(activities))
                {
                    if (activities.Count > 0)
                    {
                        activity = activities.Find(item => FormatValue.IsEqual(item.YearMonth, month));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"DataOperation::GetSubscriptionActivity", ex, context);
                throw;
            }
            return activity;
        }

        public static async Task<bool> SubscriptionActivityExistsAsync(string organizationID, string yearMonth, ILambdaContext context)
        {
            string month = FormatValue.NotEmptyValue(yearMonth) ? yearMonth : FormatValue.GetYearMonth();
            SubscriptionActivity activity = await GetSubscriptionActivityAsync(organizationID, month, context);
            return FormatValue.NotNull(activity);
        }

        public static async Task<SubscriptionActivity> GetPreviousMonthActivityAsync(string organizationID, string month, ILambdaContext context)
        {
            SubscriptionActivity previousMonthActivity = null;
            if (FormatValue.NotEmptyValue(month))
            {
                if (DateTime.TryParseExact(month, "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out DateTime dtMonth))
                {
                    // get previous month
                    dtMonth = dtMonth.AddMonths(-1);
                    string previousYearMonth = FormatValue.GetYearMonth(dtMonth);
                    previousMonthActivity = await GetSubscriptionActivityAsync(organizationID, previousYearMonth, context);
                }
            }

            return previousMonthActivity;
        }

        protected static async Task<string> CreateSubscriptionActivityAsync(string organizationID, string month, ILambdaContext context)
        {
            string activityID = "";
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (await SubscriptionActivityExistsAsync(organizationID, month, context))
                    {
                        return ""; // Existing activity: do not apply monthly add-ons twice.
                    }
                    else
                    {
                        SubscriptionActivity activity = new SubscriptionActivity();

                        // a new monthly activity - use plan as a base
                        SubscriptionPlan plan = await SubscriptionPlan.GetPlanAsync(organizationID, context);
                        if (FormatValue.IsNull(plan))
                        {
                            throw ResponseStatusFactory.BadRequest($"There is no associated plan for organization with id - {organizationID}");
                        }

                        // set initial activity for the month - carry previous month forward
                        DataModel.Model.Subscription subscription = await plan.GetSubscriptionAsync();
                        if (FormatValue.IsNull(subscription))
                        {
                            throw ResponseStatusFactory.BadRequest($"There is no associated subscription for plan - {plan.GetSubscriptionType()}");
                        }

                        SubscriptionActivity previousMonthActivity = await GetPreviousMonthActivityAsync(organizationID, month, context);
                        if (FormatValue.NotNull(previousMonthActivity))
                        {
                            // there is a previous month - determine what need to be carry over to start a new month.

                            // use previous month as base
                            activity = previousMonthActivity;

                            // reset recurring items
                            activity.MonthlyEmailRemaining = subscription.MonthlyEmailAllowance;
                        }
                        else
                        {
                            activity.StoresRemaining = subscription.StoreAllowance;
                            activity.TicketEventsRemaining = subscription.TicketAllowance;
                            activity.ClassesRemaining = subscription.ClassAllowance;
                            activity.AuctionsRemaining = subscription.AuctionAllowance;
                            activity.RafflesRemaining = subscription.RaffleAllowance;
                            activity.ContactsRemaining = subscription.ContactAllowance;
                            activity.MonthlyEmailRemaining = subscription.MonthlyEmailAllowance;
                            activity.MonthlySMSCreditsRemaining = subscription.MonthlySMSCreditsAllowance;
                        }

                        activity.MonthlySMSCreditsRemaining = subscription.MonthlySMSCreditsAllowance;
                        activity.MonthlySMSCreditsUsed = 0;
                        activity.AddOnMonthlySMSCreditsPurchased = 0;
                        activityID = FormatValue.NewID();
                        SubscriptionActivityDb dbActivity = new SubscriptionActivityDb()
                        {
                            SubscriptionActivityID = activityID,
                            AccountID = organizationID,
                            AuctionsClosed = activity.AuctionsClosed,
                            AuctionsCreated = activity.AuctionsCreated,
                            AuctionsOpened = activity.AuctionsOpened,
                            CampaignsClosed = activity.CampaignsClosed,
                            CampaignsCreated = activity.CampaignsCreated,
                            CampaignsOpened = activity.CampaignsOpened,
                            ContactsAdded = activity.ContactsAdded,
                            ContactsCount = activity.ContactsCount,
                            ContactsRemoved = activity.ContactsRemoved,
                            CreateDate = activity.CreateDate,
                            EmailCount = activity.EmailCount,
                            MonthlyEmailsSent = activity.MonthlyEmailsSent,
                            MonthlyEmailRemaining = activity.MonthlyEmailRemaining,
                            MonthlySMSCreditsRemaining = activity.MonthlySMSCreditsRemaining,
                            MonthlySMSCreditsUsed = activity.MonthlySMSCreditsUsed,
                            AddOnMonthlySMSCreditsPurchased = activity.AddOnMonthlySMSCreditsPurchased,
                            Frequency = activity.Frequency,
                            LastUpdate = activity.LastUpdate,
                            RafflesClosed = activity.RafflesClosed,
                            RafflesCreated = activity.RafflesCreated,
                            RafflesOpened = activity.RafflesOpened,
                            StaffMembersCount = activity.StaffMembersCount,
                            StaffMembersAdded = activity.StaffMembersAdded,
                            StaffMembersRemoved = activity.StaffMembersRemoved,
                            StoresClosed = activity.StoresClosed,
                            StoresCreated = activity.StoresCreated,
                            StoresOpened = activity.StoresOpened,
                            Subscription = activity.Subscription,
                            TicketEventsClosed = activity.TicketEventsClosed,
                            TicketEventsCreated = activity.TicketEventsCreated,
                            TicketEventsOpened = activity.TicketEventsOpened,
                            ClassesClosed = activity.ClassesClosed,
                            ClassesCreated = activity.ClassesCreated,
                            ClassesOpened = activity.ClassesOpened,
                            YearMonth = month,
                            Runway = GetAlias(context),
                            AddOnAuctionsPurchased = activity.AddOnAuctionsPurchased,
                            AddOnAuctionsClaimed = activity.AddOnAuctionsClaimed,
                            AddOnClassesPurchased = activity.AddOnClassesPurchased,
                            AddOnClassesClaimed = activity.AddOnClassesClaimed,
                            AddOnContactsPurchased = activity.AddOnContactsPurchased,
                            AddOnContactsClaimed = activity.AddOnContactsClaimed,
                            AddOnMonthlyAICapabilities = activity.AddOnMonthlyAICapabilities,
                            AddOnMonthlyBICapabilities = activity.AddOnMonthlyBICapabilities,
                            AddOnMonthlyBranding = activity.AddOnMonthlyBranding,
                            AddOnMonthlyEmailsPurchased = activity.AddOnMonthlyEmailsPurchased,
                            AddOnMonthlyPrioritySupport = activity.AddOnMonthlyPrioritySupport,
                            AddOnRafflesPurchased = activity.AddOnRafflesPurchased,
                            AddOnRafflesClaimed = activity.AddOnRafflesClaimed,
                            AddOnStoresPurchased = activity.AddOnStoresPurchased,
                            AddOnStoresClaimed = activity.AddOnStoresClaimed,
                            AddOnTicketEventsPurchased = activity.AddOnTicketEventsPurchased,
                            AddOnTicketEventsClaimed = activity.AddOnTicketEventsClaimed,
                            AuctionsRemaining = activity.AuctionsRemaining,
                            ClassesRemaining = activity.ClassesRemaining,
                            ContactsRemaining = activity.ContactsRemaining,
                            MonthlyEmailOverage = activity.MonthlyEmailOverage,
                            RafflesRemaining = activity.RafflesRemaining,
                            StoresRemaining = activity.StoresRemaining,
                            TicketEventsRemaining = activity.TicketEventsRemaining
                        };

                        using var client = DbCRUD<SubscriptionActivityDb>.DBClient(context);
                        try
                        {
                            await client.PutItemAsync(new PutItemRequest
                            {
                                TableName = "SubscriptionActivity",
                                Item = Document.FromJson(JsonConvert.SerializeObject(dbActivity)).ToAttributeMap(),
                                ConditionExpression = "attribute_not_exists(SubscriptionActivityID)"
                            });
                        }
                        catch (ConditionalCheckFailedException)
                        {
                            // An activity already exists with this ID.
                            // Never overwrite its balance or usage counters.
                            return "";
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"DataOperation::CreateSubscriptionActivity", ex, context);
                throw;
            }

            return activityID;
        }

        public static async Task<List<SubscriptionActivity>> GetSubscriptionActivitiesAsync(string accountID, ILambdaContext context)
        {
            List<SubscriptionActivity> activities = new List<SubscriptionActivity>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SubscriptionActivity",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SubscriptionActivityDb> activityDbs = DbCRUD<SubscriptionActivityDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(activityDbs))
                    {
                        await foreach (SubscriptionActivityDb activityDb in activityDbs)
                        {
                            activities.Add(SubscriptionActivityFromDb(activityDb, context));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"DataOperation::GetSubscriptionActivities", ex, context);
                throw;
            }
            return activities;
        }

        public static async Task<List<SubscriptionActivity>> GetSubscriptionActivitiesByMonthAsync(string month, ILambdaContext context)
        {
            List<SubscriptionActivity> activities = new List<SubscriptionActivity>();
            try
            {
                if (FormatValue.NotEmptyValue(month))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_YearMonth", new AttributeValue(month));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SubscriptionActivity",
                        IndexName = "YearMonth-index",
                        KeyConditionExpression = "YearMonth = :v_YearMonth",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SubscriptionActivityDb> activityDbs = DbCRUD<SubscriptionActivityDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(activityDbs))
                    {
                        await foreach (SubscriptionActivityDb activityDb in activityDbs)
                        {
                            activities.Add(SubscriptionActivityFromDb(activityDb, context));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"DataOperation::GetSubscriptionActivitiesByMonth", ex, context);
                throw;
            }
            return activities;
        }

        public static async Task UpdateSubscriptionActivityAsync(string organizationID, string month, SubscriptionActivity activity, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(month))
                {
                    SubscriptionActivity monthlyActivity = await GetSubscriptionActivityAsync(organizationID, month, context);
                    if (FormatValue.NotNull(monthlyActivity))
                    {
                        await DbCRUD<SubscriptionActivityDb>.UpdateAsync(monthlyActivity.ActivityID, context, put: () =>
                        new SubscriptionActivityDb
                        {
                            AuctionsClosed = activity.AuctionsClosed > 0 ? activity.AuctionsClosed : monthlyActivity.AuctionsClosed,
                            AuctionsCreated = activity.AuctionsCreated > 0 ? activity.AuctionsCreated : monthlyActivity.AuctionsCreated,
                            AuctionsOpened = activity.AuctionsOpened > 0 ? activity.AuctionsOpened : monthlyActivity.AuctionsOpened,
                            CampaignsClosed = activity.CampaignsClosed > 0 ? activity.CampaignsClosed : monthlyActivity.CampaignsClosed,
                            CampaignsCreated = activity.CampaignsCreated > 0 ? activity.CampaignsCreated : monthlyActivity.CampaignsCreated,
                            CampaignsOpened = activity.CampaignsOpened > 0 ? activity.CampaignsOpened : monthlyActivity.CampaignsOpened,
                            ContactsAdded = activity.ContactsAdded > 0 ? activity.ContactsAdded : monthlyActivity.ContactsAdded,
                            ContactsCount = activity.ContactsCount > 0 ? activity.ContactsCount : monthlyActivity.ContactsCount,
                            ContactsRemoved = activity.ContactsRemoved > 0 ? activity.ContactsRemoved : monthlyActivity.ContactsRemoved,
                            EmailCount = activity.EmailCount > 0 ? activity.EmailCount : monthlyActivity.EmailCount,
                            MonthlyEmailsSent = activity.MonthlyEmailsSent > 0 ? activity.MonthlyEmailsSent : monthlyActivity.MonthlyEmailsSent,
                            Frequency = FormatValue.NotEmptyValue(activity.Frequency) ? activity.Frequency : monthlyActivity.Frequency,
                            LastUpdate = DefaultValue.UtcNow(),
                            RafflesClosed = activity.RafflesClosed > 0 ? activity.RafflesClosed : monthlyActivity.RafflesClosed,
                            RafflesCreated = activity.RafflesCreated > 0 ? activity.RafflesCreated : monthlyActivity.RafflesCreated,
                            RafflesOpened = activity.RafflesOpened > 0 ? activity.RafflesOpened : monthlyActivity.RafflesOpened,
                            StaffMembersCount = activity.StaffMembersCount > 0 ? activity.StaffMembersCount : monthlyActivity.StaffMembersCount,
                            StaffMembersAdded = activity.StaffMembersAdded > 0 ? activity.StaffMembersAdded : monthlyActivity.StaffMembersAdded,
                            StaffMembersRemoved = activity.StaffMembersRemoved > 0 ? activity.StaffMembersRemoved : monthlyActivity.StaffMembersRemoved,
                            StoresClosed = activity.StoresClosed > 0 ? activity.StoresClosed : monthlyActivity.StoresClosed,
                            StoresCreated = activity.StoresCreated > 0 ? activity.StoresCreated : monthlyActivity.StoresCreated,
                            StoresOpened = activity.StoresOpened > 0 ? activity.StoresOpened : monthlyActivity.StoresOpened,
                            Subscription = FormatValue.NotEmptyValue(activity.Subscription) ? activity.Subscription : monthlyActivity.Subscription,
                            TicketEventsClosed = activity.TicketEventsClosed > 0 ? activity.TicketEventsClosed : monthlyActivity.TicketEventsClosed,
                            TicketEventsCreated = activity.TicketEventsCreated > 0 ? activity.TicketEventsCreated : monthlyActivity.TicketEventsCreated,
                            TicketEventsOpened = activity.TicketEventsOpened > 0 ? activity.TicketEventsOpened : monthlyActivity.TicketEventsOpened,
                            ClassesClosed = activity.ClassesClosed > 0 ? activity.ClassesClosed : monthlyActivity.ClassesClosed,
                            ClassesCreated = activity.ClassesCreated > 0 ? activity.ClassesCreated : monthlyActivity.ClassesCreated,
                            ClassesOpened = activity.ClassesOpened > 0 ? activity.ClassesOpened : monthlyActivity.ClassesOpened,
                            AddOnAuctionsPurchased = activity.AddOnAuctionsPurchased > 0 ? activity.AddOnAuctionsPurchased : monthlyActivity.AddOnAuctionsPurchased,
                            AddOnAuctionsClaimed = activity.AddOnAuctionsClaimed > 0 ? activity.AddOnAuctionsClaimed : monthlyActivity.AddOnAuctionsClaimed,
                            AddOnClassesPurchased = activity.AddOnClassesPurchased > 0 ? activity.AddOnClassesPurchased : monthlyActivity.AddOnClassesPurchased,
                            AddOnClassesClaimed = activity.AddOnClassesClaimed > 0 ? activity.AddOnClassesClaimed : monthlyActivity.AddOnClassesClaimed,
                            AddOnContactsPurchased = activity.AddOnContactsPurchased > 0 ? activity.AddOnContactsPurchased : monthlyActivity.AddOnContactsPurchased,
                            AddOnContactsClaimed = activity.AddOnContactsClaimed > 0 ? activity.AddOnContactsClaimed : monthlyActivity.AddOnContactsClaimed,
                            AddOnMonthlyAICapabilities = activity.AddOnMonthlyAICapabilities != monthlyActivity.AddOnMonthlyAICapabilities ? activity.AddOnMonthlyAICapabilities : monthlyActivity.AddOnMonthlyAICapabilities,
                            AddOnMonthlyBICapabilities = activity.AddOnMonthlyBICapabilities != monthlyActivity.AddOnMonthlyBICapabilities ? activity.AddOnMonthlyBICapabilities : monthlyActivity.AddOnMonthlyBICapabilities,
                            AddOnMonthlyBranding = activity.AddOnMonthlyBranding != monthlyActivity.AddOnMonthlyBranding ? activity.AddOnMonthlyBranding : monthlyActivity.AddOnMonthlyBranding,
                            AddOnMonthlyEmailsPurchased = activity.AddOnMonthlyEmailsPurchased > 0 ? activity.AddOnMonthlyEmailsPurchased : monthlyActivity.AddOnMonthlyEmailsPurchased,
                            AddOnMonthlyPrioritySupport = activity.AddOnMonthlyPrioritySupport != monthlyActivity.AddOnMonthlyPrioritySupport ? activity.AddOnMonthlyPrioritySupport : monthlyActivity.AddOnMonthlyPrioritySupport,
                            AddOnRafflesPurchased = activity.AddOnRafflesPurchased > 0 ? activity.AddOnRafflesPurchased : monthlyActivity.AddOnRafflesPurchased,
                            AddOnRafflesClaimed = activity.AddOnRafflesClaimed > 0 ? activity.AddOnRafflesClaimed : monthlyActivity.AddOnRafflesClaimed,
                            AddOnStoresPurchased = activity.AddOnStoresPurchased > 0 ? activity.AddOnStoresPurchased : monthlyActivity.AddOnStoresPurchased,
                            AddOnTicketEventsPurchased = activity.AddOnTicketEventsPurchased > 0 ? activity.AddOnTicketEventsPurchased : monthlyActivity.AddOnTicketEventsPurchased,
                            AddOnTicketEventsClaimed = activity.AddOnTicketEventsClaimed > 0 ? activity.AddOnTicketEventsClaimed : monthlyActivity.AddOnTicketEventsClaimed,
                            RafflesRemaining = activity.RafflesRemaining > 0 ? activity.RafflesRemaining : monthlyActivity.RafflesRemaining,
                            StoresRemaining = activity.StoresRemaining > 0 ? activity.StoresRemaining : monthlyActivity.StoresRemaining,
                            ClassesRemaining = activity.ClassesRemaining > 0 ? activity.ClassesRemaining : monthlyActivity.ClassesRemaining,
                            AuctionsRemaining = activity.AuctionsRemaining > 0 ? activity.AuctionsRemaining : monthlyActivity.AuctionsRemaining,
                            ContactsRemaining = activity.ContactsRemaining > 0 ? activity.ContactsRemaining : monthlyActivity.ContactsRemaining,
                            TicketEventsRemaining = activity.TicketEventsRemaining > 0 ? activity.TicketEventsRemaining : monthlyActivity.TicketEventsRemaining,
                            MonthlyEmailRemaining = activity.MonthlyEmailRemaining > 0 ? activity.MonthlyEmailRemaining : monthlyActivity.MonthlyEmailRemaining,
                        });
                    }
#if false
                    else
                    {
                        throw ResponseStatusFactory.NotFound($"Update Subscription Activity encountered an error: organizationID={organizationID} and month={month}.");
                    }
#endif
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"DataOperation::UpdateSubscriptionActivity", ex, context);
                throw;
            }
        }

        public static async Task UpdateSubscriptionActivityAsync(string organizationID, SubscriptionActivity activity, ILambdaContext context)
        {
            await UpdateSubscriptionActivityAsync(organizationID, FormatValue.GetYearMonth(), activity, context);
        }

        public static async Task<SubscriptionActivity> GetSubscriptionActivityAsync(string organizationID, ILambdaContext context)
        {
            return await GetSubscriptionActivityAsync(organizationID, FormatValue.GetYearMonth(), context);
        }

        public static async Task<SubscriptionActivity> CreateNewIfNotExistSubscriptionActivityAsync(string organizationID, string month, ILambdaContext context)
        {
            SubscriptionActivity activity = await GetSubscriptionActivityAsync(organizationID, month, context);
            if ((FormatValue.IsNull(activity)))
            {
                string activityID = await CreateSubscriptionActivityAsync(organizationID, month, context);
                if (FormatValue.NotEmptyValue(activityID))
                {
                    List<SubscriptionAddOnItem> addonItems = await GetSubscriptionAddOnItemsAsync(organizationID, context);
                    if (FormatValue.NotNull(addonItems) && addonItems.Count > 0)
                    {
                        var now = DefaultValue.UtcNow();
                        foreach (var addonItem in addonItems)
                        {
                            // Cart entries and expired/future add-ons grant no current allowance.
                            if (StatusStateType.StringToStatus(addonItem.StatusState) != StatusStateType.Type.Active ||
                                addonItem.StartOn > now ||
                                (addonItem.EndOn.HasValue && addonItem.EndOn.Value <= now))
                                continue;
                            await AdjustSubscriptionAddOnsAsync(organizationID, addonItem.AddOnMenuItemID, addonItem.PurchasedUnitQuantity, context);
                        }
                    }
                }
            }

            return activity ?? await GetSubscriptionActivityAsync(organizationID, month, context);
        }

        public static async Task<long> CheckIfEmailUsageExceedAllowanceAsync(string organizationID, long emailSendCount, ILambdaContext context)
        {
            long remainingEmailAllowance = 0;

            SubscriptionActivity activity = await CreateNewIfNotExistSubscriptionActivityAsync(organizationID, FormatValue.GetYearMonth(), context);
            if ((FormatValue.NotNull(activity)))
            {
                long monthlyRemaining = activity.MonthlyEmailRemaining;
                long monthlyEmailsSent = emailSendCount;

                remainingEmailAllowance = monthlyRemaining - monthlyEmailsSent;
                if (remainingEmailAllowance < 0)
                {
                    throw ResponseStatusFactory.TooManyRequests($"You have exceeded your monthly email allowance!");                   
                }
            }

            return remainingEmailAllowance;
        }

        public static async Task<long> CheckIfSMSCreditsUsageExceedAllowanceAsync(string organizationID, long smsCreditsSendCount, ILambdaContext context)
        {
            long remainingSMSCreditsAllowance = 0;

            SubscriptionActivity activity = await CreateNewIfNotExistSubscriptionActivityAsync(organizationID, FormatValue.GetYearMonth(), context);
            if ((FormatValue.NotNull(activity)))
            {
                long monthlyRemaining = activity.MonthlySMSCreditsRemaining;
                long monthlySMSCreditsSent = smsCreditsSendCount;

                remainingSMSCreditsAllowance = monthlyRemaining - monthlySMSCreditsSent;
                if (remainingSMSCreditsAllowance < 0)
                {
                    throw ResponseStatusFactory.TooManyRequests($"You have exceeded your monthly SMS credits allowance!");
                }
            }

            return remainingSMSCreditsAllowance;
        }

        public static async Task UpdateEmailUsageAsync(string organizationID, long emailSent, ILambdaContext context)
        {
            if (emailSent > 0)
            {
                SubscriptionActivity activity = await GetSubscriptionActivityAsync(organizationID, FormatValue.GetYearMonth(), context);
                if ((FormatValue.NotNull(activity)))
                {
                    // update count
                    activity.MonthlyEmailsSent += emailSent;
                    activity.EmailCount += emailSent;  // running total
                    activity.MonthlyEmailRemaining -= emailSent;


                    // update email usage
                    await UpdateSubscriptionActivityAsync(organizationID, activity, context);
                }
            }
        }

        public static async Task PutSubscriptionActivityOnQueueAsync(SubscriptionActivity updateActivity, ILambdaContext context)
        {
            if (FormatValue.NotNull(updateActivity))
            {
                QueuePayload payload = new QueuePayload()
                {
                    QueueName = QueueName.NameToString(QueueName.Name.Processing),
                    AppName = AWSBaseClass.GetAliasApp(context),
                    Runway = AWSBaseClass.GetAlias(context),
                    Data = JsonConvert.SerializeObject(updateActivity),
                    Type = PayloadType.TypeToString(PayloadType.Type.ProcessSubscriptionActivity)
                };

                await QueueHandling.PutOnQueueAsync(QueueName.Name.Processing, payload, context);
            }
        }

        public static async Task<DataModel.Model.SubscriptionInfo> GetSubscriptionInfoAsync(string organizationID, ILambdaContext context)
        {
            DataModel.Model.SubscriptionInfo info = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    info = MemcachedStore.Get<DataModel.Model.SubscriptionInfo>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SUBSCRIPTION_INFO_FORMAT_KEY, organizationID), context);

                    if (FormatValue.IsNull(info))
                    {
                        AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(organizationID, context);
                        if (FormatValue.NotNull(dbAccount))
                        {
                            info = dbAccount.SubscriptionInfo;
                        }

                        if (FormatValue.NotNull(info))
                        {
                            MemcachedStore.AddOrUpdate<DataModel.Model.SubscriptionInfo>(
                                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SUBSCRIPTION_INFO_FORMAT_KEY, organizationID), info, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetSubscriptionInfoAsync", ex, context);
                throw;
            }

            return info;
        }

        public static async Task UpdateSubscriptionInfoAsync(string organizationID, DataModel.Model.SubscriptionInfo info, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (FormatValue.NotNull(info))
                    {
                        await DbCRUD<AccountDb>.UpdateAsync(organizationID, context, put: () =>
                             new AccountDb
                             {
                                 SubscriptionInfo = info,
                                 LastUpdate = info.LastUpdate,
                             });

                        MemcachedStore.AddOrUpdate<DataModel.Model.SubscriptionInfo>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_SUBSCRIPTION_INFO_FORMAT_KEY, organizationID), info, context);

                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::UpdateSubscriptionInfoAsync", ex, context);
                throw;
            }
        }

        public static async Task<SubscriptionPlan> GetSubscriptionPlanAsync(string accountID, ILambdaContext context)
        {
            SubscriptionPlan plan = null;

            try
            {
                plan = await SubscriptionPlan.GetPlanAsync(accountID, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetSubscriptionPlan", ex, context);
                throw;
            }

            return plan;
        }

        public static async Task UpdatePromoCodeUsedAsync(string accountID, string promoCodeUsed, SubscriptionPromoCode subPromo, ILambdaContext context)
        {
            if (FormatValue.NotNull(subPromo))
            {
                // update usage
                PromoCodeEvaluator evaluator = new PromoCodeEvaluator(accountID, subPromo.Code, context);
                PromoCodeAttributes attributes = await evaluator.GetCodeAttributesAsync();
                if (FormatValue.NotNull(attributes))
                {
                    if (attributes.Count <= 1)
                    {
                        // single pay cycle
                        subPromo.StatusState = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Used);
                        subPromo.UseStartDate = DateTime.UtcNow;
                        subPromo.UseEndDate = DateTime.UtcNow;
                    }
                    else
                    {
                        // multiple pay cycle
                        if (FormatValue.IsNull(subPromo.UseStartDate))
                        {
                            // 1st in the cycle
                            subPromo.StatusState = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Inprogress);
                            subPromo.UseStartDate = DateTime.UtcNow;
                        }
                        else
                        {
                            // cycle/month completed?
                            int months = FormatValue.MonthsBetween(DateTime.UtcNow, (DateTime)subPromo.UseStartDate);
                            if (months >= attributes.Count)
                            {
                                // done
                                subPromo.StatusState = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Used);
                                subPromo.UseEndDate = DateTime.UtcNow;
                            }
                        }
                    }
                }

                // update database
                await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                {
                    SubscriptionPromoCode = subPromo,
                    LastUpdate = DefaultValue.UtcNow()
                });
            }
        }

        public static async Task<SubscriptionSummary> GetSubscriptionSummaryAsync(string organizationID, ILambdaContext context)
        {
            SubscriptionSummary summary = null;
            try
            {
                CampaignSummary campaignSummary = new CampaignSummary(organizationID, context);
                SummaryDetailInfo campaignSummaryDetails = await campaignSummary.GetSummaryDetailInfoAsync();

                StoreSummary storeSummary = new StoreSummary(organizationID, context);
                SummaryDetailInfo storeSummaryDetails = await storeSummary.GetSummaryDetailInfoAsync();

                EventSummary eventSummary = new EventSummary(organizationID, context);
                SummaryDetailInfo eventSummaryDetails = await eventSummary.GetSummaryDetailInfoAsync();

                AuctionSummary auctionSummary = new AuctionSummary(organizationID, context);
                SummaryDetailInfo auctionSummaryDetails = await auctionSummary.GetSummaryDetailInfoAsync();

                RaffleSummary raffleSummary = new RaffleSummary(organizationID, context);
                SummaryDetailInfo raffleSummaryDetails = await raffleSummary.GetSummaryDetailInfoAsync();

                ClassSummary classSummary = new ClassSummary(organizationID, context);
                SummaryDetailInfo classSummaryDetails = await classSummary.GetSummaryDetailInfoAsync();

                summary = new SubscriptionSummary()
                {
                    AuctionSummary = auctionSummaryDetails,
                    CampaignSummary = campaignSummaryDetails,
                    EventSummary = eventSummaryDetails,
                    RaffleSummary = raffleSummaryDetails,
                    StoreSummary = storeSummaryDetails,
                    ClassSummary = classSummaryDetails
                };
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationManager::GetSubscriptionSummaryAsync", ex, context);
                throw;
            }

            return summary;
        }

        public static async Task<SubscriptionSummary> GetSubscriptionSummaryAsync(string organizationID, DateTime dtStart, DateTime dtEnd, ILambdaContext context)
        {
            SubscriptionSummary summary = null;
            try
            {
                CampaignSummary campaignSummary = new CampaignSummary(organizationID, context);
                SummaryDetailInfo campaignSummaryDetails = await campaignSummary.GetSummaryDetailInfoAsync(dtStart, dtEnd);

                StoreSummary storeSummary = new StoreSummary(organizationID, context);
                SummaryDetailInfo storeSummaryDetails = await storeSummary.GetSummaryDetailInfoAsync(dtStart, dtEnd);

                EventSummary eventSummary = new EventSummary(organizationID, context);
                SummaryDetailInfo eventSummaryDetails = await eventSummary.GetSummaryDetailInfoAsync(dtStart, dtEnd);

                AuctionSummary auctionSummary = new AuctionSummary(organizationID, context);
                SummaryDetailInfo auctionSummaryDetails = await auctionSummary.GetSummaryDetailInfoAsync(dtStart, dtEnd);

                RaffleSummary raffleSummary = new RaffleSummary(organizationID, context);
                SummaryDetailInfo raffleSummaryDetails = await raffleSummary.GetSummaryDetailInfoAsync(dtStart, dtEnd);

                ClassSummary classSummary = new ClassSummary(organizationID, context);
                SummaryDetailInfo classSummaryDetails = await classSummary.GetSummaryDetailInfoAsync(dtStart, dtEnd);

                summary = new SubscriptionSummary()
                {
                    AuctionSummary = auctionSummaryDetails,
                    CampaignSummary = campaignSummaryDetails,
                    EventSummary = eventSummaryDetails,
                    RaffleSummary = raffleSummaryDetails,
                    StoreSummary = storeSummaryDetails,
                    ClassSummary = classSummaryDetails
                };
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationManager::GetSubscriptionSummaryAsync", ex, context);
                throw;
            }

            return summary;
        }

        public static async Task<ChannelActivityByMonthRangeResponse> GetChannelActivityByMonthRangeAsync(string organizationID, DateTime startDate, DateTime endDate, ILambdaContext context)
        {
            ChannelActivityByMonthRangeResponse response = null;

            try
            {
                List<SubscriptionActivity> activities = await GetSubscriptionActivitiesAsync(organizationID, context);
                if (FormatValue.NotNull(activities))
                {
                    DateTime startYearMonth = new DateTime(startDate.Year, startDate.Month, 1);
                    DateTime endYearMonth = new DateTime(endDate.Year, endDate.Month, 1);

                    List<MonthlyChannelActivity> monthlyChannelActivities = new List<MonthlyChannelActivity>();

                    foreach (SubscriptionActivity activity in activities)
                    {
                        DateTime dtYearMonth = FormatValue.YearMonthToDateTime(activity.YearMonth);
                        if (dtYearMonth >= startYearMonth && dtYearMonth <= endYearMonth)
                        {
                            if (FormatValue.IsNull(response))
                            {
                                response = new ChannelActivityByMonthRangeResponse();
                                response.Summary = await GetSubscriptionSummaryAsync(organizationID, context);
                            }

                            MonthlyChannelActivity monthlyChannelActivity = new MonthlyChannelActivity()
                            {
                                Month = dtYearMonth,
                                Activity = new ChannelActivity()
                                {
                                    CreatedCount = activity.AuctionsCreated + activity.CampaignsCreated + activity.RafflesCreated + activity.StoresCreated + activity.TicketEventsCreated + activity.ClassesCreated,
                                    RunningCount = activity.AuctionsOpened + activity.CampaignsOpened + activity.RafflesOpened + activity.StoresOpened + activity.TicketEventsOpened + activity.ClassesOpened,
                                    ExpiredCount = activity.AuctionsClosed + activity.CampaignsClosed + activity.RafflesClosed + activity.StoresClosed + activity.TicketEventsClosed + activity.ClassesClosed
                                }
                            };

                            monthlyChannelActivities.Add(monthlyChannelActivity);
                        }
                    }

                    if (FormatValue.NotNull(response))
                    {
                        response.MonthlyActivities = monthlyChannelActivities;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetChannelActivityByMonthRangeAsync", ex, context);
                throw;
            }

            return response;
        }

        public static async Task<AddOnMenuItem> AddOnMenuItemExistsAsync(string name, ILambdaContext context)
        {
            List<AddOnMenuItem> items = await GetAddOnMenuItemsAsync(context);
            AddOnMenuItem item = items.Find(item => FormatValue.IsEqual(item.Name, name));
            return item;
        }

        public static AddOnMenuItem AddOnMenuItemFromDb(AddOnMenuItemDb dbAddOnMenuItem, ILambdaContext context)
        {
            AddOnMenuItem item = null;
            if (FormatValue.NotNull(dbAddOnMenuItem))
            {
                item = new AddOnMenuItem()
                {
                    AddOnMenuItemID = dbAddOnMenuItem.AddOnMenuItemID,
                    Name = dbAddOnMenuItem.Name,
                    StatusState = dbAddOnMenuItem.StatusState,
                    ItemType = dbAddOnMenuItem.ItemType,
                    Type = dbAddOnMenuItem.Type,
                    Frequency = dbAddOnMenuItem.Frequency,
                    Tiers = dbAddOnMenuItem.Tiers,
                    UnitPrice = dbAddOnMenuItem.UnitPrice,
                    UnitQuantity = dbAddOnMenuItem.UnitQuantity,
                    Category = dbAddOnMenuItem.Category,
                };
            }

            return item;
        }

        public static async Task<List<AddOnMenuItem>> GetAddOnMenuItemsAsync(ILambdaContext context, bool useCache = true)
        {
            List<AddOnMenuItem> items = null;
            try
            {
                if (useCache)
                {
                    items = MemcachedStore.Get<List<AddOnMenuItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_ADDON_MENU_ITEMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), context);
                }

                if (FormatValue.IsNull(items))
                {
                    items = new List<AddOnMenuItem>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_OrganizationID", new AttributeValue(AppConfigSettings.MASTER_ACCOUNT_ID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "AddOnMenuItem",
                        IndexName = "OrganizationID-index",
                        KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<AddOnMenuItemDb> itemDbs = DbCRUD<AddOnMenuItemDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(itemDbs))
                    {
                        await foreach (AddOnMenuItemDb itemDb in itemDbs)
                        {
                            items.Add(AddOnMenuItemFromDb(itemDb, context));
                        }

                        if (useCache)
                        {
                            if (FormatValue.NotNull(items))
                            {
                                if (items.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<AddOnMenuItem>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.ORGANIZATION_ADDON_MENU_ITEMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), items, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetAddOnMenuItemsAsync", ex, context);
                throw;
            }

            return items;
        }

        public static async Task<List<AddOnMenuItem>> GetAddOnMenuItemsByStatusAsync(string status, ILambdaContext context)
        {
            List<AddOnMenuItem> statusItems = new List<AddOnMenuItem>();
            try
            {
                List<AddOnMenuItem> allItems = await GetAddOnMenuItemsAsync(context);
                foreach (AddOnMenuItem item in allItems)
                {
                    if (FormatValue.IsEqual(item.StatusState, status))
                    {
                        statusItems.Add(item);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetAddOnMenuItemsByStatusAsync", ex, context);
                throw;
            }

            return statusItems;
        }


        public static async Task<AddOnMenuItem> GetAddOnMenuItemAsync(string itemID, ILambdaContext context, bool useCache = true)
        {
            AddOnMenuItem item = null;

            List<AddOnMenuItem> items = await GetAddOnMenuItemsAsync(context, useCache);
            if (FormatValue.NotNull(items))
            {
                item = items.Find(item => FormatValue.IsEqual(item.AddOnMenuItemID, itemID));
            }

            return item;
        }

        public static async Task RefreshAddOnMenuItemCacheAsync(ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<AddOnMenuItem> items = null;

            if (checkCacheExists)
            {
                items = MemcachedStore.Get<List<AddOnMenuItem>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_ADDON_MENU_ITEMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), context);
            }

            if (FormatValue.NotNull(items) || (!checkCacheExists))
            {
                // cache exists, refresh it
                items = await GetAddOnMenuItemsAsync(context, false);

                if (items.Count >= 0)
                {
                    MemcachedStore.AddOrUpdate<List<AddOnMenuItem>>(MemcachedStore.GetCacheKey(
                        MemcachedStore.ORGANIZATION_ADDON_MENU_ITEMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), items, context);
                }
            }
        }

        public static async Task<string> CreateAddOnMenuItemAsync(AddOnMenuItem item, ILambdaContext context)
        {
            string itemID = "";
            try
            {
                if (FormatValue.NotNull(item))
                {
                    if (FormatValue.NotNull(await AddOnMenuItemExistsAsync(item.Name, context)))
                    {
                        throw ResponseStatusFactory.BadRequest($"Name already exist!");
                    }
                    else
                    {
                        itemID = FormatValue.NewID();

                        AddOnMenuItemDb dbAddOnMenuItem = new AddOnMenuItemDb()
                        {
                            AddOnMenuItemID = itemID,
                            OrganizationID = AppConfigSettings.MASTER_ACCOUNT_ID,
                            Name = item.Name,
                            StatusState = item.StatusState,
                            ItemType = item.ItemType,
                            Frequency = item.Frequency,
                            Tiers = item.Tiers,
                            UnitPrice = item.UnitPrice,
                            UnitQuantity = item.UnitQuantity,
                            CreateDate = DefaultValue.UtcNow(),
                            LastUpdate = DefaultValue.UtcNow(),
                            Runway = GetAlias(context),
                            Category = item.Category
                        };

                        await DbCRUD<AddOnMenuItemDb>.CreateAsync(dbAddOnMenuItem, context);
                        await RefreshAddOnMenuItemCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::CreateAddOnMenuItemAsync", ex, context);
                throw;
            }

            return itemID;
        }

        public static async Task UpdateAddOnMenuItemAsync(string itemID, AddOnMenuItem item, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(itemID))
                {
                    // does the default store exists?
                    AddOnMenuItemDb dbAddOnMenuItem = await DbCRUD<AddOnMenuItemDb>.ReadAsync(itemID, context);
                    if (FormatValue.NotNull(dbAddOnMenuItem))
                    {
                        string runway = GetAlias(context);
                        await DbCRUD<AddOnMenuItemDb>.UpdateAsync(itemID, context, put: () =>
                            new AddOnMenuItemDb
                            {
                                StatusState = FormatValue.NotEmptyValue(item.StatusState) ? item.StatusState : dbAddOnMenuItem.StatusState,
                                LastUpdate = DefaultValue.UtcNow(),
                                Runway = FormatValue.EmptyValue(dbAddOnMenuItem.Runway) ? runway : dbAddOnMenuItem.Runway,
                                Frequency = FormatValue.NotEmptyValue(item.Frequency) ? item.Frequency : dbAddOnMenuItem.Frequency,
                                Tiers = FormatValue.NotNull(item.Tiers) ? item.Tiers : dbAddOnMenuItem.Tiers,
                                UnitPrice = item.UnitPrice > 0 ? item.UnitPrice : dbAddOnMenuItem.UnitPrice,
                                UnitQuantity = item.UnitQuantity > 0 ? item.UnitQuantity : dbAddOnMenuItem.UnitQuantity,
                                Name = FormatValue.NotEmptyValue(item.Name) ? item.Name : dbAddOnMenuItem.Name,
                                ItemType = FormatValue.NotEmptyValue(item.ItemType) ? item.ItemType : dbAddOnMenuItem.ItemType,
                                Category = FormatValue.NotEmptyValue(item.Category) ? item.Category : dbAddOnMenuItem.Category,
                            });

                        await RefreshAddOnMenuItemCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::UpdateAddOnMenuItemAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveAddOnMenuItemAsync(string itemID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(itemID))
                {
                    AddOnMenuItemDb dbItem = await DbCRUD<AddOnMenuItemDb>.ReadAsync(itemID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<AddOnMenuItemDb>.DeleteAsync(itemID, context);
                        await RefreshAddOnMenuItemCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::RemoveAddOnMenuItemAsync", ex, context);
                throw;
            }
        }

        public static async Task<SubscriptionAddOnItem> SubscriptionAddOnItemExistsAsync(string organizationID, string itemType, ILambdaContext context)
        {
            List<SubscriptionAddOnItem> items = await GetSubscriptionAddOnItemsAsync(organizationID, context);
            SubscriptionAddOnItem item = items.Find(item => FormatValue.IsEqual(item.ItemType, itemType));
            return item;
        }

        public static SubscriptionAddOnItem SubscriptionAddOnItemFromDb(SubscriptionAddOnItemDb dbSubscriptionAddOnItem, ILambdaContext context)
        {
            SubscriptionAddOnItem item = null;
            if (FormatValue.NotNull(dbSubscriptionAddOnItem))
            {
                item = new SubscriptionAddOnItem()
                {
                    Frequency = dbSubscriptionAddOnItem.Frequency,
                    AddOnMenuItemID = dbSubscriptionAddOnItem.AddOnMenuItemID,
                    StartOn = dbSubscriptionAddOnItem.StartOn,
                    EndOn = dbSubscriptionAddOnItem.EndOn,
                    StatusState = dbSubscriptionAddOnItem.StatusState,
                    SubscriptionAddOnItemID = dbSubscriptionAddOnItem.SubscriptionAddOnItemID,
                    UnitPrice = dbSubscriptionAddOnItem.UnitPrice,
                    UnitQuantity = dbSubscriptionAddOnItem.UnitQuantity,
                    PurchasedUnitQuantity = dbSubscriptionAddOnItem.PurchasedUnitQuantity,
                    ClaimedUnitQuantity = dbSubscriptionAddOnItem.ClaimedUnitQuantity,
                    Type = dbSubscriptionAddOnItem.Type,
                    ItemType = dbSubscriptionAddOnItem.ItemType,
                    Tiers = dbSubscriptionAddOnItem.Tiers,
                    Runway = dbSubscriptionAddOnItem.Runway,
                    OrganizationID = dbSubscriptionAddOnItem.OrganizationID,
                    ClaimedIDs = dbSubscriptionAddOnItem.ClaimedIDs,
                    PaymentID = dbSubscriptionAddOnItem.PaymentID,
                    Name = dbSubscriptionAddOnItem.Name
                };
            }

            return item;
        }

        public static async Task<List<SubscriptionAddOnItem>> GetSubscriptionAddOnItemsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<SubscriptionAddOnItem> items = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        items = MemcachedStore.Get<List<SubscriptionAddOnItem>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SUBSCRIPTION_ADDON_ITEMS_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(items))
                    {
                        items = new List<SubscriptionAddOnItem>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "SubscriptionAddOnItem",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<SubscriptionAddOnItemDb> itemDbs = DbCRUD<SubscriptionAddOnItemDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(itemDbs))
                        {
                            await foreach (SubscriptionAddOnItemDb itemDb in itemDbs)
                            {
                                items.Add(SubscriptionAddOnItemFromDb(itemDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(items))
                                {
                                    if (items.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<SubscriptionAddOnItem>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_SUBSCRIPTION_ADDON_ITEMS_FORMAT_KEY, organizationID), items, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetSubscriptionAddOnItemsAsync", ex, context);
                throw;
            }
            return items;
        }

        public static async Task<List<SubscriptionAddOnItem>> GetSubscriptionAddOnItemsByStatusAsync(string organizationID, string status, ILambdaContext context)
        {
            List<SubscriptionAddOnItem> statusItems = new List<SubscriptionAddOnItem>();
            try
            {
                List<SubscriptionAddOnItem> allItems = await GetSubscriptionAddOnItemsAsync(organizationID, context);
                foreach (SubscriptionAddOnItem item in allItems)
                {
                    if (FormatValue.IsEqual(item.StatusState, status))
                    {
                        statusItems.Add(item);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetSubscriptionAddOnItemsByStatusAsync", ex, context);
                throw;
            }

            return statusItems;
        }

        public static async Task<List<SubscriptionAddOnItem>> GetSubscriptionAddOnItemsByMenuIDAsync(string organizationID, string addOnMenuItemID, ILambdaContext context)
        {
            List<SubscriptionAddOnItem> statusItems = new List<SubscriptionAddOnItem>();
            try
            {
                List<SubscriptionAddOnItem> allItems = await GetSubscriptionAddOnItemsAsync(organizationID, context);
                foreach (SubscriptionAddOnItem item in allItems)
                {
                    if (FormatValue.IsEqual(item.AddOnMenuItemID, addOnMenuItemID))
                    {
                        statusItems.Add(item);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetSubscriptionAddOnItemsByMenuIDAsync", ex, context);
                throw;
            }

            return statusItems;
        }

        public static async Task<SubscriptionAddOnItem> GetSubscriptionAddOnItemAsync(string organizationID, string itemID, ILambdaContext context, bool useCache = true)
        {
            SubscriptionAddOnItem item = null;

            List<SubscriptionAddOnItem> items = await GetSubscriptionAddOnItemsAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(items))
            {
                item = items.Find(item => FormatValue.IsEqual(item.SubscriptionAddOnItemID, itemID));
            }

            return item;
        }

        public static async Task RefreshSubscriptionAddOnItemCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<SubscriptionAddOnItem> items = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    items = MemcachedStore.Get<List<SubscriptionAddOnItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SUBSCRIPTION_ADDON_ITEMS_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.NotNull(items) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    items = await GetSubscriptionAddOnItemsAsync(organizationID, context, false);

                    if (items.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<SubscriptionAddOnItem>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_SUBSCRIPTION_ADDON_ITEMS_FORMAT_KEY, organizationID), items, context);
                    }
                }
            }
        }

        public static async Task<List<SubscriptionAddOnItem>> GetSubscriptionAddOnItemsInCartAsync(string organizationID, ILambdaContext context)
        {
            List<SubscriptionAddOnItem> statusItems = new List<SubscriptionAddOnItem>();
            try
            {
                List<SubscriptionAddOnItem> allItems = await GetSubscriptionAddOnItemsAsync(organizationID, context);
                foreach (SubscriptionAddOnItem item in allItems)
                {
                    if (FormatValue.IsEqual(item.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Carted)))
                    {
                        statusItems.Add(item);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetAddOnItemsInCartAsync", ex, context);
                throw;
            }

            return statusItems;
        }

        public static async Task<LambdaResponse> AddSubscriptionAddOnItemToCartAsync(string organizationID, string addOnMenuItemID, long qunatity, ILambdaContext context)
        {
            // adding an add-on item to the subscription cart
            LambdaResponse lambdaResponse = null;
            try
            {
                if (FormatValue.NotEmptyValue(addOnMenuItemID))
                {
                    List<SubscriptionAddOnItem> addOnMenuItems = await GetSubscriptionAddOnItemsByStatusAsync(organizationID, StatusStateType.StatusToString(StatusStateType.Type.Carted), context);
                    if (FormatValue.NotNull(addOnMenuItems) && addOnMenuItems.Count > 0)
                    {
                        foreach (SubscriptionAddOnItem addOnItem in addOnMenuItems)
                        {
                            // add-on item already exists, check if it's in cart
                            if (FormatValue.IsEqual(addOnItem.AddOnMenuItemID, addOnMenuItemID))
                            {
                                // it's the same add-on item in the cart already - bump up the quantity
                                if (FormatValue.IsEqual(addOnItem.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Carted)))
                                {
                                    // already in cart, update quantity
                                    await UpdateSubscriptionAddOnItemAsyncAsync(organizationID, addOnItem.SubscriptionAddOnItemID, new SubscriptionAddOnItem()
                                    {
                                        PurchasedUnitQuantity = addOnItem.PurchasedUnitQuantity + qunatity
                                    },
                                    context);

                                    // no need to loop anymore as we are guaranteed only one carted item per add-on menu item
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        // cart is empty - add new add-on item to cart
                        AddOnMenuItem item = await GetAddOnMenuItemAsync(addOnMenuItemID, context);
                        if (FormatValue.IsNull(item))
                        {
                            throw ResponseStatusFactory.BadRequest($"AddOnMenuItemID {addOnMenuItemID} does not exist!");
                        }

                        string itemID = FormatValue.NewID();
                        SubscriptionAddOnItemDb dbAddOnItem = new SubscriptionAddOnItemDb()
                        {
                            AddOnMenuItemID = addOnMenuItemID,
                            OrganizationID = organizationID,
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Carted),
                            Type = item.Type,
                            ItemType = item.ItemType,
                            Frequency = item.Frequency,
                            Tiers = item.Tiers,
                            UnitPrice = item.UnitPrice,
                            UnitQuantity = item.UnitQuantity,
                            CreateDate = DefaultValue.UtcNow(),
                            LastUpdate = DefaultValue.UtcNow(),
                            Runway = GetAlias(context),
                            SubscriptionAddOnItemID = itemID,
                            PurchasedUnitQuantity = qunatity,
                            Name = item.Name,
                        };

                        await DbCRUD<SubscriptionAddOnItemDb>.CreateAsync(dbAddOnItem, context);
                        await RefreshSubscriptionAddOnItemCacheAsync(organizationID, context, false);
                    }
                }
                else
                {
                    lambdaResponse = LambdaResponseFactory.Failed<LambdaResponse>($"Can not find addon menu item - {addOnMenuItemID}");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::AddSubscriptionAddOnItemToCartAsync", ex, context);
                throw;
            }

            return lambdaResponse;
        }


        public static async Task<string> CreateSubscriptionAddOnItemAsync(string organizationID, SubscriptionAddOnItem item, ILambdaContext context)
        {
            string itemID = "";
            try
            {
                if (FormatValue.NotNull(item))
                {
                    if (FormatValue.NotNull(await SubscriptionAddOnItemExistsAsync(organizationID, item.SubscriptionAddOnItemID, context)))
                    {
                        throw ResponseStatusFactory.BadRequest($"SubscriptionAddOnItem already exist!");
                    }
                    else
                    {
                        itemID = FormatValue.NewID();

                        SubscriptionAddOnItemDb dbAddOnItem = new SubscriptionAddOnItemDb()
                        {
                            AddOnMenuItemID = item.AddOnMenuItemID,
                            OrganizationID = organizationID,
                            StatusState = item.StatusState,
                            Type = item.Type,
                            ItemType = item.ItemType,
                            Frequency = item.Frequency,
                            Tiers = item.Tiers,
                            UnitPrice = item.UnitPrice,
                            UnitQuantity = item.UnitQuantity,
                            CreateDate = DefaultValue.UtcNow(),
                            LastUpdate = DefaultValue.UtcNow(),
                            Runway = GetAlias(context),
                            SubscriptionAddOnItemID = itemID,
                            StartOn = item.StartOn,
                            EndOn = item.EndOn,
                            PurchasedUnitQuantity = item.PurchasedUnitQuantity,
                            Name = item.Name,
                            PaymentID = item.PaymentID
                        };

                        await DbCRUD<SubscriptionAddOnItemDb>.CreateAsync(dbAddOnItem, context);
                        await RefreshSubscriptionAddOnItemCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::CreateSubscriptionAddOnItemAsync", ex, context);
                throw;
            }

            return itemID;
        }


        public static async Task<LambdaResponse> UpdateSubscriptionAddOnItemAsyncAsync(
            string organizationID,
            string itemID,
            SubscriptionAddOnItem item,
            ILambdaContext context)
        {
            LambdaResponse lambdaResponse = null;

            try
            {
                if (FormatValue.EmptyValue(itemID))
                    return lambdaResponse;

                SubscriptionAddOnItemDb dbAddOnItem =
                    await DbCRUD<SubscriptionAddOnItemDb>.ReadAsync(itemID, context);

                if (FormatValue.IsNull(dbAddOnItem))
                {
                    return LambdaResponseFactory.Failed<LambdaResponse>(
                        $"SubscriptionAddOnItemID {itemID} does not exist!");
                }

                bool updatePurchasedQuantity =
                    item.PurchasedUnitQuantity > 0 ||
                    item.PurchasedUnitQuantity != dbAddOnItem.PurchasedUnitQuantity;

                Logger.LogLine($"UpdateSubscriptionAddOnItemAsyncAsync - updatePurchasedQuantity={updatePurchasedQuantity} | PurchasedUnitQuantity={item.PurchasedUnitQuantity} ", context);

                bool updateClaimedQuantity =
                    item.ClaimedUnitQuantity > 0 ||
                    item.ClaimedUnitQuantity != dbAddOnItem.ClaimedUnitQuantity;

                string runway = GetAlias(context);

                await DbCRUD<SubscriptionAddOnItemDb>.UpdateAsync(
                    itemID,
                    context,
                    put: () => new SubscriptionAddOnItemDb
                    {
                        StatusState = FormatValue.NotEmptyValue(item.StatusState)
                            ? item.StatusState
                            : dbAddOnItem.StatusState,

                        LastUpdate = DefaultValue.UtcNow(),

                        Frequency = FormatValue.NotEmptyValue(item.Frequency)
                            ? item.Frequency
                            : dbAddOnItem.Frequency,

                        Tiers = FormatValue.NotNull(item.Tiers)
                            ? item.Tiers
                            : dbAddOnItem.Tiers,

                        UnitPrice = item.UnitPrice > 0
                            ? item.UnitPrice
                            : dbAddOnItem.UnitPrice,

                        UnitQuantity = item.UnitQuantity > 0
                            ? item.UnitQuantity
                            : dbAddOnItem.UnitQuantity,

                        PurchasedUnitQuantity = updatePurchasedQuantity
                            ? item.PurchasedUnitQuantity
                            : dbAddOnItem.PurchasedUnitQuantity,

                        ClaimedUnitQuantity = updateClaimedQuantity
                            ? item.ClaimedUnitQuantity
                            : dbAddOnItem.ClaimedUnitQuantity,

                        Type = FormatValue.NotEmptyValue(item.Type)
                            ? item.Type
                            : dbAddOnItem.Type,

                        ItemType = FormatValue.NotEmptyValue(item.ItemType)
                            ? item.ItemType
                            : dbAddOnItem.ItemType,

                        StartOn = FormatValue.NotNull(item.StartOn)
                            ? item.StartOn
                            : dbAddOnItem.StartOn,

                        EndOn = FormatValue.NotNull(item.EndOn)
                            ? item.EndOn
                            : dbAddOnItem.EndOn,

                        PaymentID = FormatValue.NotEmptyValue(item.PaymentID)
                            ? item.PaymentID
                            : dbAddOnItem.PaymentID,

                        AddOnMenuItemID = FormatValue.NotEmptyValue(item.AddOnMenuItemID)
                            ? item.AddOnMenuItemID
                            : dbAddOnItem.AddOnMenuItemID,

                        OrganizationID = FormatValue.NotEmptyValue(item.OrganizationID)
                            ? item.OrganizationID
                            : dbAddOnItem.OrganizationID,

                        Name = FormatValue.NotEmptyValue(item.Name)
                            ? item.Name
                            : dbAddOnItem.Name,

                        Runway = FormatValue.EmptyValue(dbAddOnItem.Runway)
                            ? runway
                            : dbAddOnItem.Runway,

                        ClaimedIDs = FormatValue.NotNull(item.ClaimedIDs)
                            ? item.ClaimedIDs
                            : dbAddOnItem.ClaimedIDs
                    });

                await RefreshSubscriptionAddOnItemCacheAsync(
                    organizationID,
                    context,
                    false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::UpdateSubscriptionAddOnItemAsyncAsync", ex, context);
                throw;
            }

            return lambdaResponse;
        }

        public static async Task RemoveSubscriptionAddOnItemAsyncAsync(string organizationID, string itemID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(itemID))
                {
                    SubscriptionAddOnItemDb dbItem = await DbCRUD<SubscriptionAddOnItemDb>.ReadAsync(itemID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<SubscriptionAddOnItemDb>.DeleteAsync(itemID, context);
                        await RefreshSubscriptionAddOnItemCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::RemoveSubscriptionAddOnItemAsyncAsync", ex, context);
                throw;
            }
        }

        public static async Task CheckSubscriptionAsync(string organizationID, string addOnItemType, ILambdaContext context)
        {
            SubscriptionValidator validator = new SubscriptionValidator(organizationID, context);
            await validator.CheckSubscriptionAsync(organizationID, addOnItemType);
        }

        public static async Task ClaimAddOnItemAsync(string organizationID, string addOnItemType, ILambdaContext context)
        {
            SubscriptionValidator validator = new SubscriptionValidator(organizationID, context);
            await validator.ClaimAddOnItemAsync(organizationID, addOnItemType);
        }

        public static async Task AdjustSubscriptionAddOnsAsync(string accountID, string addOnMenuItemID, long quantity, ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(accountID))
                {
                    throw ResponseStatusFactory.BadRequest($"Please specify an account to adjust subscription allowance!");
                }

                if (FormatValue.EmptyValue(addOnMenuItemID))
                {
                    throw ResponseStatusFactory.BadRequest($"Please specify an addon menu item!");
                }

                AddOnMenuItem addonMenuItem = await SubscriptionOperation.GetAddOnMenuItemAsync(addOnMenuItemID, context);
                if (FormatValue.IsNull(addonMenuItem))
                {
                    throw ResponseStatusFactory.BadRequest($"Cannot find addon menu item with id = {addOnMenuItemID}!");
                }

                SubscriptionActivity subscriptionActivity = await CreateNewIfNotExistSubscriptionActivityAsync(accountID, FormatValue.GetYearMonth(), context);
                if (FormatValue.NotNull(subscriptionActivity))
                {

                    switch (AddOnItemType.StringToType(addonMenuItem.ItemType))
                    {
                        case AddOnItemType.Type.AI:
                            // use quantity to toggle on/off - 1=on/-1=off
                            await UpdateSubscriptionActivityAsync(accountID, new SubscriptionActivity() { AddOnMonthlyAICapabilities = (quantity == 1) }, context);
                            break;

                        case AddOnItemType.Type.Auction:
                            await UpdateSubscriptionActivityAsync(accountID,
                                 new SubscriptionActivity()
                                 {
                                     AddOnAuctionsPurchased = subscriptionActivity.AddOnAuctionsPurchased + quantity,
                                     AuctionsRemaining = subscriptionActivity.AuctionsRemaining + quantity,
                                 },
                                 context);
                            break;

                        case AddOnItemType.Type.BI:
                            // use quantity to toggle on/off - 1=on/-1=off
                            await UpdateSubscriptionActivityAsync(accountID, new SubscriptionActivity() { AddOnMonthlyBICapabilities = (quantity == 1) }, context);
                            break;

                        case AddOnItemType.Type.Branding:
                            // use quantity to toggle on/off - 1=on/-1=off
                            await UpdateSubscriptionActivityAsync(accountID, new SubscriptionActivity() { AddOnMonthlyBranding = (quantity == 1) }, context);
                            break;

                        case AddOnItemType.Type.Class:
                            await UpdateSubscriptionActivityAsync(accountID,
                                 new SubscriptionActivity()
                                 {
                                     AddOnClassesPurchased = subscriptionActivity.AddOnClassesPurchased + quantity,
                                     ClassesRemaining = subscriptionActivity.ClassesRemaining + quantity,
                                 },
                                 context);
                            break;

                        case AddOnItemType.Type.Contact:
                            await UpdateSubscriptionActivityAsync(accountID,
                                new SubscriptionActivity()
                                {
                                    AddOnContactsPurchased = quantity,
                                    ContactsRemaining = subscriptionActivity.ContactsRemaining + (quantity * addonMenuItem.UnitQuantity),
                                    AddOnContactsClaimed = quantity
                                },
                                context);
                            break;

                        case AddOnItemType.Type.SMSCredits:
                            var smsPlan = await SubscriptionPlan.GetPlanAsync(accountID, context);
                            var smsSubscription = await smsPlan.GetSubscriptionAsync();
                            long creditAdjustment = checked(quantity * addonMenuItem.UnitQuantity);
                            using (var smsClient = DbCRUD<SubscriptionActivityDb>.DBClient(context))
                            {
                                await smsClient.UpdateItemAsync(new UpdateItemRequest
                                {
                                    TableName = "SubscriptionActivity",
                                    Key = new Dictionary<string, AttributeValue> { ["SubscriptionActivityID"] = new AttributeValue(subscriptionActivity.ActivityID) },
                                    ConditionExpression = "attribute_exists(SubscriptionActivityID)",
                                    UpdateExpression = "SET MonthlySMSCreditsRemaining = if_not_exists(MonthlySMSCreditsRemaining, :base) + :credits ADD AddOnMonthlySMSCreditsPurchased :credits",
                                    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                                    {
                                        [":base"] = new AttributeValue { N = smsSubscription.MonthlySMSCreditsAllowance.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                                        [":credits"] = new AttributeValue { N = creditAdjustment.ToString(System.Globalization.CultureInfo.InvariantCulture) }
                                    }
                                });
                            }
                            break;

                        case AddOnItemType.Type.Email:
                            await UpdateSubscriptionActivityAsync(accountID,
                                new SubscriptionActivity()
                                {
                                    AddOnMonthlyEmailsPurchased =
                                        subscriptionActivity.AddOnMonthlyEmailsPurchased + quantity,

                                    MonthlyEmailRemaining =
                                        subscriptionActivity.MonthlyEmailRemaining +
                                        (quantity * addonMenuItem.UnitQuantity),
                                },
                                context);
                            break;

                        case AddOnItemType.Type.Event:
                            await UpdateSubscriptionActivityAsync(accountID,
                                 new SubscriptionActivity()
                                 {
                                     AddOnTicketEventsPurchased = subscriptionActivity.AddOnTicketEventsPurchased + quantity,
                                     TicketEventsRemaining = subscriptionActivity.TicketEventsRemaining + quantity,
                                 },
                                 context);
                            break;

                        case AddOnItemType.Type.Raffle:
                            await UpdateSubscriptionActivityAsync(accountID,
                                 new SubscriptionActivity()
                                 {
                                     AddOnRafflesPurchased = subscriptionActivity.AddOnRafflesPurchased + quantity,
                                     RafflesRemaining = subscriptionActivity.RafflesRemaining + quantity,
                                 },
                                 context);
                            break;

                        case AddOnItemType.Type.Store:
                            await UpdateSubscriptionActivityAsync(accountID,
                                 new SubscriptionActivity()
                                 {
                                     AddOnStoresPurchased = subscriptionActivity.AddOnStoresPurchased + quantity,
                                     StoresRemaining = subscriptionActivity.StoresRemaining + quantity,
                                 },
                                 context);
                            break;

                        case AddOnItemType.Type.Support:
                            // use quantity to toggle on/off - 1=on/-1=off
                            await UpdateSubscriptionActivityAsync(accountID, new SubscriptionActivity() { AddOnMonthlyPrioritySupport = (quantity == 1) }, context);
                            break;

                        case AddOnItemType.Type.Ticket:
                            await UpdateSubscriptionActivityAsync(accountID,
                                 new SubscriptionActivity()
                                 {
                                     AddOnTicketEventsPurchased = subscriptionActivity.AddOnTicketEventsPurchased + quantity,
                                     TicketEventsRemaining = subscriptionActivity.TicketEventsRemaining + quantity,
                                 },
                                 context);
                            break;

                        // no need to adjust for the following types
                        case AddOnItemType.Type.Staff: break;
                        case AddOnItemType.Type.Campaign: break;
                        default: break;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionManager::AdjustSubscriptionAddOnsAsync", ex, context);
                throw;
            }
        }

        public static async Task<SubscriptionDetails> GetSubscriptionDetailsAsync(string organizationID, ILambdaContext context)
        {
            SubscriptionDetails details = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    List<AddOnMenuItem> addOnMenuItems = await GetAddOnMenuItemsAsync(context);
                    List<SubscriptionAddOnItem> subscriptionAddOnItems = await GetSubscriptionAddOnItemsAsync(organizationID, context);

                    List<AddOnMenuItem> capacityAddOns = new List<AddOnMenuItem>();
                    List<AddOnMenuItem> channelAddOns = new List<AddOnMenuItem>();
                    List<AddOnMenuItem> premiumAddOns = new List<AddOnMenuItem>();

                    // need to consider only active add-on menu items

                    foreach (AddOnMenuItem addOnMenuItem in addOnMenuItems)
                    {
                        if (AddOnItemCategory.StringToCategory(addOnMenuItem.Category) == AddOnItemCategory.Category.Capacity)
                        {
                            capacityAddOns.Add(addOnMenuItem);
                        }
                        else if (AddOnItemCategory.StringToCategory(addOnMenuItem.Category) == AddOnItemCategory.Category.Channel)
                        {
                            // only include channel add-ons for Start plan
                            if (SubscriptionType.StringToType(addOnMenuItem.Type) == SubscriptionType.Type.Start)
                            {
                                channelAddOns.Add(addOnMenuItem);
                            }
                        }
                        else if (AddOnItemCategory.StringToCategory(addOnMenuItem.Category) == AddOnItemCategory.Category.Premium)
                        {
                            if (SubscriptionType.StringToType(addOnMenuItem.Type) == SubscriptionType.Type.Start ||
                                SubscriptionType.StringToType(addOnMenuItem.Type) == SubscriptionType.Type.Grow)
                            {
                                premiumAddOns.Add(addOnMenuItem);
                            }
                        }
                    }

                    SubscriptionPlan subscriptionPlan = await GetSubscriptionPlanAsync(organizationID, context);
                    if (FormatValue.NotNull(subscriptionPlan))
                    {
                        DataModel.Model.Subscription subscription = await subscriptionPlan.GetSubscriptionAsync();
                        if (FormatValue.NotNull(subscription))
                        {
                            long contactAllowance = subscription.ContactAllowance;
                            long emailAllowance = subscription.MonthlyEmailAllowance;
                            long smsCreditsAllowance = subscription.SMSCreditsAllowance;

                            ApplicationSettings appSettings = AppConfigSettings.GetApplicationSettings(context);
                            if (FormatValue.NotNull(appSettings))
                            {
                                decimal monthlyPrice = await subscriptionPlan.GetMonthlyPriceAsync();

                                FeeStructure premiumFeeStructure = await GetChannelFeeAsync(organizationID, ChannelType.TypeToString(ChannelType.Type.Event), context);
                                FeeStructure standardFeeStructure = await GetChannelFeeAsync(organizationID, ChannelType.TypeToString(ChannelType.Type.Donate), context);

                                decimal premiumPlatformFee = 0;
                                decimal standardPlatformFee = 0;

                                premiumPlatformFee = FormatValue.NotNull(premiumFeeStructure) ? premiumFeeStructure.PerTransactionPercent : 5.0M;
                                standardPlatformFee = FormatValue.NotNull(standardFeeStructure) ? standardFeeStructure.PerTransactionPercent : 2.0M;

                                details = new SubscriptionDetails()
                                {
                                    CapacityAddOns = capacityAddOns,
                                    ChannelAddOns = channelAddOns,
                                    PremiumAddOns = premiumAddOns,
                                    SubscriptionAddOnItems = subscriptionAddOnItems,
                                    ContactAllowance = contactAllowance,
                                    EmailAllowance = emailAllowance,
                                    SMSCreditsAllowance = subscription.SMSCreditsAllowance,
                                    MonthlyPrice = monthlyPrice,
                                    PremiumPlatformFee = premiumPlatformFee,
                                    StandardPlatformFee = standardPlatformFee
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionOperation::GetSubscriptionDetailsAsync", ex, context);
                throw;
            }

            return details;
        }

        public static async Task<FeeStructure> GetChannelFeeAsync(string organizationID, string channel, ILambdaContext context)
        {
            FeeStructure channelFee = null;

            try
            {
                string adjustedChannel = channel;
                // adjust channel for offering - map it into donate
                if (TransactionType.StringToType(channel) == TransactionType.Type.Pledge)
                {
                    adjustedChannel = TransactionType.TypeToString(TransactionType.Type.Donate);
                }

                // adjust channel for offering - map it into donate
                if (TransactionType.StringToType(channel) == TransactionType.Type.Political)
                {
                    adjustedChannel = TransactionType.TypeToString(TransactionType.Type.Donate);
                }

                if (TransactionType.StringToType(channel) == TransactionType.Type.Offering)
                {
                    adjustedChannel = TransactionType.TypeToString(TransactionType.Type.Donate);
                }

                if (TransactionType.StringToType(channel) == TransactionType.Type.Campaign)
                {
                    adjustedChannel = TransactionType.TypeToString(TransactionType.Type.Donate);
                }

                if (TransactionType.StringToType(channel) == TransactionType.Type.Ticket)
                {
                    adjustedChannel = TransactionType.TypeToString(TransactionType.Type.Event);
                }

                Dictionary<string, FeeStructure> orgChannelFees = null;
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    OrganizationProfile organizationProfile = await OrganizationOperation.GetProfileAsync(organizationID, context);
                    if (FormatValue.NotNull(organizationProfile))
                    {
                        orgChannelFees = organizationProfile.CustomChannelFees;
                    }
                }

                // if organization has cutom channel fees use it. 
                if (FormatValue.NotNull(orgChannelFees))
                {
                    channelFee = orgChannelFees.GetValueOrDefault<string, FeeStructure>(adjustedChannel, null);
                }

                if (FormatValue.IsNull(channelFee))
                {
                    // no customization channel fee, use subscription channel fee
                    SubscriptionPlan plan = await SubscriptionOperation.GetSubscriptionPlanAsync(organizationID, context);
                    if (FormatValue.IsNull(plan))
                    {
                        throw ResponseStatusFactory.BadRequest($"Organization - {organizationID} does not have a valid subscription plan!");
                    }

                    // use the plan channel fee
                    channelFee = await plan.GetChannelFeeAsync(adjustedChannel);
                    if (FormatValue.IsNull(channelFee))
                    {
                        // use the default channel fee if subscription plan doesn't have a channel fee
                        ApplicationSettings applicationSettings = AppConfigSettings.GetApplicationSettings(context);
                        if (FormatValue.NotNull(applicationSettings))
                        {
                            if (FormatValue.NotNull(applicationSettings.ChannelFees))
                            {
                                channelFee = applicationSettings.ChannelFees.GetValueOrDefault<string, FeeStructure>(adjustedChannel, null);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetChannelFee", ex, context);
                throw;
            }

            return channelFee;
        }

        public static async Task<bool> AllowPersonalizationAsync(string organizationID, ILambdaContext context)
        {
            bool allowPersonalization = false;
            if (FormatValue.NotEmptyValue(organizationID))
            {
                // Grow and Impact include branding. Other plans require the branding add-on.
                // if not eligible, return default personalization - GGA branding from cache
                // if eligible, get org personalization from cache/db
                // a new monthly activity - use plan as a base
                SubscriptionPlan plan = await SubscriptionPlan.GetPlanAsync(organizationID, context);
                if (FormatValue.IsNull(plan))
                {
                    throw ResponseStatusFactory.BadRequest($"There is no associated plan for organization with id - {organizationID}");
                }

                if (plan.IsGrowSubscription() || plan.IsImpactSubscription())
                {
                    // Both included-branding plans allow personalization.
                    allowPersonalization = true;
                }
                else
                {
                    // is there an add-on item for branding?
                    SubscriptionAddOnItem brandingAddOnItem = await SubscriptionAddOnItemExistsAsync(organizationID, AddOnItemType.TypeToString(AddOnItemType.Type.Branding), context);
                    if (FormatValue.NotNull(brandingAddOnItem))
                    {
                        // has branding add-on, bought addon - allow branding personalization
                        allowPersonalization = true;
                    }
                }
            }

            return allowPersonalization;
        }

        public static async Task<OrganizationPersonalization> GetPersonalizationAsync(string organizationID, ILambdaContext context)
        {
            OrganizationPersonalization organizationPersonalization = null;

            if (await AllowPersonalizationAsync(organizationID, context))
            {
                // get org personalization from cache/db
                organizationPersonalization = await OrganizationOperation.GetPersonalizationAsync(organizationID, context);
            }
            else 
            {
                ApplicationSettings appSettings = AppConfigSettings.GetApplicationSettings(context);
                if (FormatValue.NotNull(appSettings) && FormatValue.NotNull(appSettings.Personalization))
                {
                    organizationPersonalization = appSettings.Personalization;
                }
            }

            return organizationPersonalization;
        }
    }
}
