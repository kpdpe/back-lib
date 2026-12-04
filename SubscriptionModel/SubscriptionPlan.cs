using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Organization.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;
using SubscriptionInfo = ScanPay.DataModel.Model.SubscriptionInfo;

namespace ScanPay.Subscription.Model
{
    public abstract class SubscriptionPlan : BaseLambdaClass
    {
#if false
        // force access through method
        private FeeTypeItem _feeTypeItem = null;
#endif

        //  id of account
        protected string _accountID = DefaultValue.EMPTY_STRING;

        //  type of account
        private string _accountType = DefaultValue.EMPTY_STRING;

        //  billing cycle
        protected string _billingCycle = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        protected DataModel.Model.Subscription _subscription = null;
        
        // force explicit constructor
        protected SubscriptionPlan() { }

        public SubscriptionPlan(string accountID, string billingCycle, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
            _billingCycle = billingCycle.ToLower().Trim();
        }

        public SubscriptionPlan(string accountID, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
        }

        public bool IsStartSubscription()
        {
            return SubscriptionType.StringToType(GetSubscriptionType()) == SubscriptionType.Type.Start;
        }

        public bool IsGrowSubscription()
        {
            return SubscriptionType.StringToType(GetSubscriptionType()) == SubscriptionType.Type.Grow;
        }

        public bool IsImpactSubscription()
        {
            return SubscriptionType.StringToType(GetSubscriptionType()) == SubscriptionType.Type.Impact;
        }

        public bool IsCustomSubscription()
        {
            return SubscriptionType.StringToType(GetSubscriptionType()) == SubscriptionType.Type.Custom;
        }

        // subscription - free, basic, etc
        public abstract string GetSubscriptionType();

        // ID = acct_type-subscription
        public async Task<string> GetSubscriptionIDAsync() { return await GetSubscriptionIDAsync(GetSubscriptionType()); }

        // account owner of the subscription
        public string GetAccountID() { return _accountID; }

        // account type
        public async Task<string> GetAccountTypeAsync() 
        {
            if(FormatValue.EmptyValue(_accountType))
            {
                _accountType = await GetAccountTypeAsync(_accountID, _context);
            }

            return _accountType; 
        }

        public static async Task<string> GetAccountTypeAsync(string accountID, ILambdaContext context)
        {
            string accountType = AccountType.TypeToString(AccountType.Type.Organization);

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                accountType = dbAccount.AccountType;
            }

            return accountType;
        }

        // billing cycle
        public string GetBillingCycle() { return _billingCycle; }

        // price based on billing cycle 
        public async Task<decimal> GetPriceAsync()
        {
            decimal price = 0;

            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                if (subscription.Prices.ContainsKey(GetBillingCycle()))
                {
                    price = subscription.Prices[GetBillingCycle()];
                }
            }

            return price;
        }

        public async Task<decimal> GetMonthlyPriceAsync()
        {
            decimal price = 0;

            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                if (subscription.Prices.ContainsKey(RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly)))
                {
                    price = subscription.Prices[RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly)];
                }
            }

            return price;
        }

        public async Task<decimal> GetAnnualPriceAsync()
        {
            decimal price = 0;

            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                if (subscription.Prices.ContainsKey(RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Yearly)))
                {
                    price = subscription.Prices[RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Yearly)];
                }
            }

            return price;
        }

        public async Task<long> GetMonthlyEmailsAsync()
        {
            long monthlyEmails = 0;

            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                monthlyEmails = subscription.MonthlyEmailAllowance;
            }

            return monthlyEmails;
        }

        public async Task<FeeStructure> GetChannelFeeAsync(string channel)
        {
            FeeStructure feeStructure = null;

            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                if (FormatValue.NotNull(subscription.ChannelFees))
                {
                    feeStructure = subscription.ChannelFees.ContainsKey(channel) ? subscription.ChannelFees[channel] : null;
                }
            }

            return feeStructure;
        }

        public async Task<string> GetSubscriptionIDAsync(string subscriptionType)
        {
            return $"{await GetAccountTypeAsync()}-{subscriptionType}";
        }

        public async Task<SubscriptionInfo> GetSubscriptionInfoAsync()
        {
            SubscriptionInfo info = null;

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(_accountID, _context);
            if (FormatValue.NotNull(dbAccount)) 
            {
                info = dbAccount.SubscriptionInfo;
            }

            return info;
        }

#if false
        public async Task<TrialSubscription> GetFreeTrialAsync(string accountID)
        {
            TrialSubscription trialPlan = null;

            FreeTrial free = await SubscriptionOperation.GetFreeTrialAsync(accountID, _context);
            if (FormatValue.NotNull(free))
            {
                trialPlan = new TrialSubscription(accountID, free, _context);
            }
            return trialPlan;
        }
#endif

        // get the subscription model details 
        public virtual async Task<DataModel.Model.Subscription> GetSubscriptionAsync(bool useCache = true)
        {
            if (FormatValue.IsNull(_subscription)) 
            {
                _subscription = await SubscriptionOperation.GetSubscriptionAsync(await GetSubscriptionIDAsync(), _context, useCache);
            }
            return _subscription;
        }

        // plan instance factory
        protected static SubscriptionPlan CreateInstance(string accountID, string subscriptionType, string billingCycle, ILambdaContext context)
        {
            SubscriptionPlan subscriptionPlan = null;

            switch (SubscriptionType.StringToType(subscriptionType))
            {
                case SubscriptionType.Type.Free: subscriptionPlan = new FreeSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Basic: subscriptionPlan = new BasicSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Essential: subscriptionPlan = new EssentialSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Premium: subscriptionPlan = new PremiumSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Professional: subscriptionPlan = new ProfessionalSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Enterprise: subscriptionPlan = new EnterpriseSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Start: subscriptionPlan = new StartSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Grow: subscriptionPlan = new GrowSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Impact: subscriptionPlan = new ImpactSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Custom: subscriptionPlan = new CustomSubscription(accountID, billingCycle, context); break;
                default: subscriptionPlan = new FreeSubscription(accountID, billingCycle, context); break;
            }

            return subscriptionPlan;
        }


        public static async Task <SubscriptionPlan> GetPlanAsync(string accountID, ILambdaContext context)
        {
            SubscriptionPlan subscriptionPlan = null;

            string organizationID = accountID;
            string accountType = "";
            SubscriptionInfo subscriptionInfo = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                // need to check account type as it could be a staff member
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    accountType = dbAccount.AccountType;
                    subscriptionInfo = dbAccount.SubscriptionInfo;

                    // need to check account type as it could be a staff member
                    if (AccountType.StringToType(dbAccount.AccountType) == AccountType.Type.Staff)
                    {
                        // need to switch over to the organization account
                        OrganizationStaffDb dbStaff = await DbCRUD<OrganizationStaffDb>.ReadAsync(accountID, context);
                        if (FormatValue.NotNull(dbStaff))
                        {
                            organizationID = dbStaff.OrganizationID;
                            accountType = AccountType.TypeToString(AccountType.Type.Organization);

                            AccountDb dbOrganization = await DbCRUD<AccountDb>.ReadAsync(organizationID, context);
                            if (FormatValue.NotNull(dbOrganization))
                            {
                                subscriptionInfo = dbOrganization.SubscriptionInfo;
                            }
                        }
                    }

                    // make sure the account has a subscription plan for backward compatibility
                    if (FormatValue.IsNull(subscriptionInfo))
                    {
                        subscriptionInfo = new SubscriptionInfo()
                        {
                            BillingCycle = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly),
                            Subscription = SubscriptionType.TypeToString(SubscriptionType.Type.Free)
                        };

                        await DbCRUD<AccountDb>.UpdateAsync(organizationID, context, put: () => new AccountDb
                        {
                            SubscriptionInfo = subscriptionInfo,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                    }

                    subscriptionPlan = CreateInstance(organizationID, subscriptionInfo.Subscription, subscriptionInfo.BillingCycle, context);
                }
            }

            return subscriptionPlan;
        }

        public static SubscriptionPlan GetPlan(string accountID, SubscriptionInfo info, ILambdaContext context)
        {
            return CreateInstance(accountID, info.Subscription, info.BillingCycle, context);
        }

#if false
        // discount for the account?  
        public async Task<FeeStructure> GetFeeStructureAsync()
        {
            FeeStructure feeStructure = null;
            FeeTypeItem feeType = GetFeeTypeItem($"{await GetAccountTypeAsync()}-{GetSubscriptionType()}");
            if (FormatValue.NotNull(feeType))
            {
                feeStructure = feeType.FeeStructure;
            }
            return feeStructure;
        }

        protected FeeTypeItem GetFeeTypeItem(string feeType)
        {
            if (FormatValue.IsNull(_feeTypeItem))
            {
                _feeTypeItem = new FeeTypeItem(feeType, _context);
            }
            
            return _feeTypeItem;
        }
#endif

        // subscription rules enforcement
        public async Task<bool> CanAccessCommunityAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.CommunitySupport;
            }
            return canAccess;
        }

        public async Task<bool> CanCreateCampaignAsync()
        {
            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.CampaignAllowance > 0);
            }
            return canCreate;
        }
        
        public async Task<bool> CanCreateStoreAsync()
        {
            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = subscription.StoreAllowance > 0;
            }
            return canCreate;
        }

        public async Task<bool> CanManageStoreInventoryAsync()
        {
            bool canManage = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                // essential or above
                canManage = subscription.StoreTracking;
            }

            return canManage;
        }

        public async Task<bool> CanCreateTicketAsync()
        {
            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = subscription.TicketAllowance > 0;
            }

            return canCreate;
        }

        public async Task<bool> CanCreateClassAsync()
        {

            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = subscription.ClassAllowance > 0;
            }

            return canCreate;
        }

        public async Task<bool> CanCreateStaffAsync()
        {
            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = subscription.StaffAllowance > 0;
            }
            return canCreate;
        }

        public async Task<bool> CanCreateRaffleAsync()
        {
            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = subscription.RaffleAllowance > 0;
            }
            return canCreate;
        }

        public async Task<bool> CanCreateAuctionAsync()
        {
            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = subscription.AuctionAllowance > 0;
            }
            return canCreate;
        }

        public async Task<bool> CanCreateContactAsync()
        {
            bool canCreate = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = subscription.ContactAllowance > 0;
            }
            return canCreate;
        }

        public async Task<bool> CanAccessAdvanceCRMMetricsAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.AdvanceCRMMetrics;
            }
            return canAccess;
        }

        public bool CanAccessCRM()
        {
#if false
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = CRMFeature.StringToType(subscription.CRMFeatureSupported) == CRMFeature.Type.Essential ||
                            CRMFeature.StringToType(subscription.CRMFeatureSupported) == CRMFeature.Type.Premium ||
                            CRMFeature.StringToType(subscription.CRMFeatureSupported) == CRMFeature.Type.Professional ||
                            CRMFeature.StringToType(subscription.CRMFeatureSupported) == CRMFeature.Type.Starter ||
                            CRMFeature.StringToType(subscription.CRMFeatureSupported) == CRMFeature.Type.Growth ||
                            CRMFeature.StringToType(subscription.CRMFeatureSupported) == CRMFeature.Type.Impact ||
                            CRMFeature.StringToType(subscription.CRMFeatureSupported) == CRMFeature.Type.Beyond;
            }
            return canAccess;
#endif
            return true;
        }

        public async Task<bool> CanAccessOnlineBIAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.OnlineBI;

            }

            return canAccess;
        }

        public async Task<bool> CanAccessOfflineBIAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.OfflineBI;

            }
            return canAccess;
        }

        public async Task<bool> CanAccessAIAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.AI;

            }
            return canAccess;
        }

        public async Task<bool> CanAssignBankAccountAsync()
        {
            bool canAssign = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAssign = subscription.DesignateBankAccount;
            }
            return canAssign;
        }

        public async Task<bool> CanAccessOperationalInsightsAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.OperationalInsights;
            }
            return canAccess;
        }

        public async Task<bool> CanAccessCRMMetricsAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.CRMMetrics;
            }
            return canAccess;
        }

        public async Task<bool> CanAccessOperationalReportingAsync()
        {
            bool canAccess = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                canAccess = subscription.OperationalReporting;
            }
            return canAccess;
        }


        public async Task<bool> WithinSubscribedContactAllowanceAsync(long currentCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentCount < subscription.SubscribedContactAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinCampaignAllowanceAsync(long currentCampaignCount) 
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if(FormatValue.NotNull(subscription)) 
            {
                allow = (currentCampaignCount < subscription.CampaignAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinStoreAllowanceAsync(long currentStoreCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentStoreCount < subscription.StoreAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinTicketAllowanceAsync(long currentTicketCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentTicketCount < subscription.TicketAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinClassAllowanceAsync(long currentClassCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentClassCount < subscription.ClassAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinStaffAllowanceAsync(long currentStaffCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentStaffCount < subscription.StaffAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinRaffleAllowanceAsync(long currentRaffleCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentRaffleCount < subscription.RaffleAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinAuctionAllowanceAsync(long currentAuctionCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentAuctionCount < subscription.AuctionAllowance);
            }
            return allow;
        }

        public async Task<bool> WithinMonthlyEmailAllowanceAsync(long currentEmailCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentEmailCount < subscription.MonthlyEmailAllowance);
            }
            return allow;

        }

        public async Task<bool> WithinContactAllowanceAsync(long currentContactCount)
        {
            bool allow = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentContactCount < subscription.ContactAllowance);
            }
            return allow;
        }

        public async Task<bool> StoreTrackingAsync()
        {
            bool storeTracking = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                storeTracking = subscription.StoreTracking;
            }
            return storeTracking;
        }

        public async Task<bool> AIEnableAsync()
        {
            bool aiSupport = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                aiSupport = subscription.AI;
            }
            return aiSupport;
        }

        public async Task<bool> OfflineBIEnableAsync()
        {
            bool biSupport = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                biSupport = subscription.OfflineBI;
            }
            return biSupport;
        }

        public async Task <bool> OnlineBIEnableAsync()
        {
            bool biSupport = false;
            DataModel.Model.Subscription subscription = await GetSubscriptionAsync();
            if (FormatValue.NotNull(subscription))
            {
                biSupport = subscription.OnlineBI;
            }
            return biSupport;
        }
    }

    public class FreeSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected FreeSubscription() { }

        public FreeSubscription(string accountID, string billingCycle, ILambdaContext context, long trialDays=30)
            : base(accountID, billingCycle, context)
        {

        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Free);
        }
    }

#if false
    public class TrialSubscription : SubscriptionPlan
    {
        protected FreeTrial _freeTrial = null;
        
        // force explicit construction
        protected TrialSubscription() { }

        public TrialSubscription(string accountID, FreeTrial freeTrial, ILambdaContext context)
            : base(accountID, context)
        {
            _freeTrial = freeTrial;
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Trial);
        }

        public bool Expired()
        {
            bool expired = true;

            if (FormatValue.NotNull(_freeTrial)) 
            {
                expired = _freeTrial.EndDate < DateTime.UtcNow;
            }

            return expired;
        }
    }
#endif

    public class BasicSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected BasicSubscription() { }

        public BasicSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Basic);
        }
    }

    public class PremiumSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected PremiumSubscription() { }

        public PremiumSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Premium);
        }
    }


    public class EssentialSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected EssentialSubscription() { }

        public EssentialSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Essential);
        }
    }


    public class ProfessionalSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected ProfessionalSubscription() { }

        public ProfessionalSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Professional);
        }
    }

    public class EnterpriseSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected EnterpriseSubscription() { }

        public EnterpriseSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Enterprise);
        }
    }

    public class StartSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected StartSubscription() { }

        public StartSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Start);
        }
    }

    public class ScaleSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected ScaleSubscription() { }

        public ScaleSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Scale);
        }
    }

    public class GrowSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected GrowSubscription() { }

        public GrowSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Grow);
        }
    }

    public class EngageSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected EngageSubscription() { }

        public EngageSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Engage);
        }
    }

    public class ImpactSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected ImpactSubscription() { }

        public ImpactSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Impact);
        }
    }
    public class CustomSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected CustomSubscription() { }

        public CustomSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override async Task<DataModel.Model.Subscription> GetSubscriptionAsync(bool useCache = true)
        {
            if (FormatValue.IsNull(_subscription))
            {
                OrganizationProfile organizationProfile = await OrganizationOperation.GetProfileAsync(GetAccountID(), _context, useCache);
                if(FormatValue.NotNull(organizationProfile))
                {
                    _subscription = organizationProfile.CustomSubscription;
                }
            }
            return _subscription;
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Custom);
        }
    }
}
