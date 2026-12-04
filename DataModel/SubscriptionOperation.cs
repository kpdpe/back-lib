using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SubscriptionOperation : BaseLambdaClass
    {
        // subscriptionID = $"{accountype}-{subscriptiontype}"... organization-basic
        public static async Task<Subscription> GetSubscriptionAsync(string subscriptionID, ILambdaContext context, bool useCache = true)
        {
            Subscription subscription = null;

            if (useCache)
            {
                subscription = MemcachedStore.Get<Subscription>(
                    MemcachedStore.GetCacheKey(MemcachedStore.SUBSCRIPTION_FORMAT_KEY, subscriptionID), context);
            }

            if (FormatValue.IsNull(subscription))
            {
                SubscriptionDb dbSubscription = await DbCRUD<SubscriptionDb>.ReadAsync(subscriptionID, context);
                if (FormatValue.NotNull(dbSubscription))
                {
                    subscription = new Subscription()
                    {
                        AccountType = dbSubscription.AccountType,
                        Prices = dbSubscription.Prices,
                        CampaignAllowance = dbSubscription.CampaignAllowance,
                        CRMFeatureSupported = dbSubscription.CRMFeatureSupported,
                        ReportingFeatureSupported = dbSubscription.ReportingFeatureSupported,
                        CommunitySupport = dbSubscription.CommunitySupport,
                        LastUpdate = dbSubscription.LastUpdate,
                        MonthlyEmailAllowance = dbSubscription.MonthlyEmailAllowance,
                        Name = dbSubscription.Name,
                        StaffAllowance = dbSubscription.StaffAllowance,
                        StoreAllowance = dbSubscription.StoreAllowance,
                        TicketAllowance = dbSubscription.TicketAllowance,
                        RaffleAllowance = dbSubscription.RaffleAllowance,
                        AuctionAllowance = dbSubscription.AuctionAllowance,
                        ContactAllowance = dbSubscription.ContactAllowance,
                    };

                    if (useCache)
                    {
                        if (FormatValue.NotNull(subscription))
                        {
                            MemcachedStore.AddOrUpdate<Subscription>(MemcachedStore.GetCacheKey(MemcachedStore.SUBSCRIPTION_FORMAT_KEY, subscriptionID), subscription, context);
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
                    MonthlyEmailAllowance = dbActivity.MonthlyEmailAllowance,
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
                    YearMonth = dbActivity.YearMonth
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
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("DataOperation::GetSubscriptionActivity", ex, context);
            }

            return activity;
        }

        public static async Task<bool> SubscriptionActivityExistsAsync(string organizationID, string yearMonth, ILambdaContext context)
        {
            string month = FormatValue.NotEmptyValue(yearMonth) ? yearMonth : FormatValue.GetYearMonth();
            SubscriptionActivity activity = await GetSubscriptionActivityAsync(organizationID, month, context);
            return FormatValue.NotNull(activity);
        }

        protected static async Task<long> GetEventsCountAsync(string organizationID, string type, string month, ILambdaContext context)
        {
            long count = 0;

            SubscriptionActivity previousMonthActivity = await GetPreviousMonthActivityAsync(organizationID, month, context);
            if (FormatValue.NotNull(previousMonthActivity))
            {
                switch (EventType.StringToType(type))
                {
                    case EventType.Type.Auction:
                        count = previousMonthActivity.AuctionsCreated;
                        break;

                    case EventType.Type.Raffle:
                        count = previousMonthActivity.RafflesCreated;
                        break;

                    case EventType.Type.Ticket:
                        count = previousMonthActivity.TicketEventsCreated;
                        break;

                    default:
                        throw new Exception($"Unsupported event type - {type} encountered!");
                }
            }
            else
            {
                // see if it's an existing account prior to subscription being enforced -- could remove else {} portion later
                List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(organizationID, EventType.TypeToString(EventType.Type.Auction), context);
                if (FormatValue.NotNull(events))
                {
                    count = events.Count;
                }
            }

            return count;
        }

        protected static async Task<long> GetEmailCountAsync(string organizationID, string month, ILambdaContext context)
        {
            long emailCount = 0;

            SubscriptionActivity previousMonthActivity = await GetPreviousMonthActivityAsync(organizationID, month, context);
            if (FormatValue.NotNull(previousMonthActivity))
            {
                emailCount = previousMonthActivity.EmailCount;
            }

            return emailCount;
        }

        public static async Task<SubscriptionActivity> GetPreviousMonthActivityAsync(string organizationID, string month, ILambdaContext context)
        {
            SubscriptionActivity previousMonthActivity = null;
            if (FormatValue.NotEmptyValue(month))
            {
                if (DateTime.TryParseExact(month, "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out DateTime dtMonth))
                {
                    // get previous month
                    dtMonth.AddMonths(-1);
                    string previousYearMonth = FormatValue.GetYearMonth(dtMonth);
                    previousMonthActivity = await GetSubscriptionActivityAsync(organizationID, previousYearMonth, context);
                }
            }

            return previousMonthActivity;
        }

        protected static async Task<SubscriptionActivity> CreateSubscriptionActivityAsync(string organizationID, string month, ILambdaContext context)
        {
            SubscriptionActivity activity = new SubscriptionActivity();
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (await SubscriptionActivityExistsAsync(organizationID, month, context))
                    {
                        throw new Exception($"A {FormatValue.GetYearMonth()} subscription activity for organizationID({organizationID}) already exist!");
                    }
                    else
                    {
                        string activityID = FormatValue.NewID();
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
                            MonthlyEmailAllowance = activity.MonthlyEmailAllowance,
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
                            YearMonth = month
                        };

                        await DbCRUD<SubscriptionActivityDb>.CreateAsync(dbActivity, context);
                        activity.ActivityID = activityID;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("DataOperation::CreateSubscriptionActivity", ex, context);
            }

            return activity;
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
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("DataOperation::GetSubscriptionActivities", ex, context);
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
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("DataOperation::GetSubscriptionActivitiesByMonth", ex, context);
            }

            return activities;
        }

        public static async Task UpdateSubscriptionActivityAsync(string organizationID, string month, SubscriptionActivity activity, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(month))
                {
                    // does the default store exists?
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
                                MonthlyEmailAllowance = activity.MonthlyEmailAllowance > 0 ? activity.MonthlyEmailAllowance : monthlyActivity.MonthlyEmailAllowance,
                                MonthlyEmailRemaining = activity.MonthlyEmailRemaining > 0 ? activity.MonthlyEmailRemaining : monthlyActivity.MonthlyEmailRemaining,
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
                            });

                    }
                    else
                    {
                        throw new Exception($"Update Subscription Activity encountered an error: organizationID={organizationID} and month={month}.");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("DataOperation::UpdateSubscriptionActivity", ex, context);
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
                activity = await CreateSubscriptionActivityAsync(organizationID, month, context);
                if (FormatValue.NotNull(activity))
                {
                    // get org's subscription plan
                    SubscriptionPlan plan = await SubscriptionPlan.GetPlanAsync(organizationID, context);
                    if (FormatValue.NotNull(plan))
                    {
                        long monthlyEmailAllowance = await plan.GetMonthlyEmailsAsync();

                        activity.MonthlyEmailAllowance = monthlyEmailAllowance;
                        activity.MonthlyEmailRemaining = monthlyEmailAllowance;
                        activity.CampaignsCreated = await CampaignOperation.GetCampaignsCountAsync(organizationID, context);
                        activity.AuctionsCreated = await GetEventsCountAsync(organizationID, EventType.TypeToString(EventType.Type.Auction), month, context);
                        activity.RafflesCreated = await GetEventsCountAsync(organizationID, EventType.TypeToString(EventType.Type.Raffle), month, context);
                        activity.TicketEventsCreated = await GetEventsCountAsync(organizationID, EventType.TypeToString(EventType.Type.Ticket), month, context);

                        await UpdateSubscriptionActivityAsync(organizationID, month, activity, context);
                    }
                }
            }

            return activity;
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
                if (emailSendCount > remainingEmailAllowance)
                {
                    throw new Exception($"You have exceeded your monthly email allowance of {activity.MonthlyEmailAllowance}!  You have a remaining {remainingEmailAllowance} monthly allowable emails.");
                }
            }

            return remainingEmailAllowance;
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

        public static FreeTrial FreeTrialFromDb(FreeTrialDb dbFreeTrial, ILambdaContext context)
        {
            FreeTrial freeTrial = null;
            if (FormatValue.NotNull(dbFreeTrial))
            {
                freeTrial = new FreeTrial()
                {
                    EndDate = dbFreeTrial.EndDate,
                    FreeTrialID = dbFreeTrial.FreeTrialID,
                    UpgradeDate = dbFreeTrial.UpgradeDate,
                    CreateDate = dbFreeTrial.CreateDate,
                    NumberOfDays = dbFreeTrial.NumberOfDays,
                    StartDate = dbFreeTrial.StartDate,
                    UpgradeToSubscription = dbFreeTrial.UpgradeToSubscription,
                    Upgraded = dbFreeTrial.Upgraded,
                    Runway = dbFreeTrial.Runway,
                    StatusState = dbFreeTrial.StatusState
                };
            }

            return freeTrial;
        }

        public static async Task<FreeTrial> GetFreeTrialAsync(string freeTrailID, ILambdaContext context)
        {
            FreeTrial trial = null;
            try
            {
                if (FormatValue.NotEmptyValue(freeTrailID))
                {
                    FreeTrialDb dbFreeTrial = await DbCRUD<FreeTrialDb>.ReadAsync(freeTrailID, context);
                    if (FormatValue.NotNull(dbFreeTrial))
                    {
                        trial = new FreeTrial()
                        {
                            CreateDate = dbFreeTrial.CreateDate,
                            EndDate = dbFreeTrial.EndDate,
                            FreeTrialID = dbFreeTrial.FreeTrialID,
                            NumberOfDays = dbFreeTrial.NumberOfDays,
                            Runway = dbFreeTrial.Runway,
                            StartDate = dbFreeTrial.StartDate,
                            Upgraded = dbFreeTrial.Upgraded,
                            UpgradeDate = dbFreeTrial.UpgradeDate,
                            UpgradeToSubscription = dbFreeTrial.UpgradeToSubscription
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("SubscriptionOperation::GetFreeTrial", ex, context);
            }

            return trial;
        }

        public static async Task UpdateFreeTrialAsync(string freeTrailID, FreeTrial freeTrail, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(freeTrailID))
                {
                    FreeTrialDb dbFreeTrial = await DbCRUD<FreeTrialDb>.ReadAsync(freeTrailID, context);
                    if (FormatValue.NotNull(dbFreeTrial))
                    {
                        await DbCRUD<FreeTrialDb>.UpdateAsync(freeTrailID, context, put: () =>
                            new FreeTrialDb
                            {
                                Upgraded = FormatValue.NotEmptyValue(freeTrail.UpgradeToSubscription) ? true : dbFreeTrial.Upgraded,
                                UpgradeDate = FormatValue.NotEmptyValue(freeTrail.UpgradeToSubscription) ? DateTime.UtcNow : dbFreeTrial.UpgradeDate,
                                UpgradeToSubscription = FormatValue.NotEmptyValue(freeTrail.UpgradeToSubscription) ? freeTrail.UpgradeToSubscription : dbFreeTrial.UpgradeToSubscription,
                                StatusState = FormatValue.NotEmptyValue(freeTrail.StatusState) ? freeTrail.StatusState : dbFreeTrial.StatusState,
                                LastUpdate = DefaultValue.UtcNow()
                            });
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("SubscriptionOperation::UpdateFreeTrial", ex, context);
            }
        }

        public static async Task<List<FreeTrial>> GetFreeTrialsAsync(string statusState, ILambdaContext context)
        {
            List<FreeTrial> trials = new List<FreeTrial>();
            try
            {
                if (FormatValue.NotEmptyValue(statusState))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_StatusState", new AttributeValue(statusState));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "FreeTrial",
                        IndexName = "StatusState-index",
                        KeyConditionExpression = "StatusState = :v_StatusState",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<FreeTrialDb> freeTrialDbs = DbCRUD<FreeTrialDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(freeTrialDbs))
                    {
                        await foreach (FreeTrialDb freeTrialDb in freeTrialDbs)
                        {
                            trials.Add(FreeTrialFromDb(freeTrialDb, context));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("SubscriptionOperation::GetFreeTrials", ex, context);
            }

            return trials;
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
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("SubscriptionOperation::GetSubscriptionInfoAsync", ex, context);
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
                                 SubscriptionInfo = info
                             });

                        // manage cache
                        DataModel.Model.SubscriptionInfo cacheInfo = MemcachedStore.Get<DataModel.Model.SubscriptionInfo>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SUBSCRIPTION_INFO_FORMAT_KEY, organizationID), context);
                        if (FormatValue.IsNull(cacheInfo))
                        {
                            // add 
                            MemcachedStore.AddOrUpdate<DataModel.Model.SubscriptionInfo>(
                                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SUBSCRIPTION_INFO_FORMAT_KEY, organizationID), info, context);
                        }
                        else 
                        {
                            // update
                            MemcachedStore.AddOrUpdate<DataModel.Model.SubscriptionInfo>(
                                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SUBSCRIPTION_INFO_FORMAT_KEY, organizationID), info, context);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("SubscriptionOperation::UpdateSubscriptionInfoAsync", ex, context);
            }
        }
    }
}
