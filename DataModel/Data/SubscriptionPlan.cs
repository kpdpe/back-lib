using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Microsoft.AspNetCore.Identity;
using ScanPay.Utility.Model;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public abstract class SubscriptionPlan : BaseLambdaClass
    {
        // force access through method
        private FeeTypeItem _feeTypeItem = null;

        //  id of account
        protected string _accountID = DefaultValue.EMPTY_STRING;

        //  type of account
        protected string _accountType = DefaultValue.EMPTY_STRING;

        //  billing cycle
        protected string _billingCycle = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        protected Subscription _subscription = null;

        // force explicit constructor
        protected SubscriptionPlan() { }

        public SubscriptionPlan(string accountID, string billingCycle, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
            _billingCycle = billingCycle.ToLower();
            _accountType = GetAccountType(accountID, context);
        }

        // subscription - free, basic, etc
        public abstract string GetSubscriptionType();

        // ID = acct_type-subscription
        public string GetSubscriptionID() { return GetSubscriptionID(GetSubscriptionType()); }

        // account owner of the subscription
        public string GetAccountID() { return _accountID; }

        // account type
        public string GetAccountType() 
        {
            if(FormatValue.EmptyValue(_accountType))
            {
                _accountType = GetAccountType(_accountID, _context);
            }

            return _accountType; 
        }

        public static string GetAccountType(string accountID, ILambdaContext context)
        {
            string accountType = AccountType.TypeToString(AccountType.Type.Organization);

            AccountDb dbAccount = DbCRUD<AccountDb>.Read(accountID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                accountType = dbAccount.AccountType;
            }

            return accountType;
        }

        // billing cycle
        public string GetBillingCycle() { return _billingCycle; }

        // price based on billing cycle 
        public decimal GetPrice()
        {
            decimal price = 0;

            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                if (subscription.Prices.ContainsKey(GetBillingCycle()))
                {
                    price = subscription.Prices[GetBillingCycle()];
                }
            }

            return price;
        }

        public long GetEmailAllowance()
        {
            long emailAllowance = 0;

            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                emailAllowance = subscription.MonthlyEmailAllowance;
            }

            return emailAllowance;
        }

        public string GetSubscriptionID(string subscriptionType)
        {
            return $"{GetAccountType()}-{subscriptionType}";
        }

        public SubscriptionInfo GetSubscriptionInfo()
        {
            SubscriptionInfo info = null;

            AccountDb dbAccount = DbCRUD<AccountDb>.Read(_accountID, _context);
            if (FormatValue.NotNull(dbAccount)) 
            {
                info = dbAccount.SubscriptionInfo;
            }

            return info;
        }

        // get the subscription model details 
        public Subscription GetSubscription(bool useCache = true)
        {
            if (FormatValue.IsNull(_subscription)) 
            {
                _subscription = SubscriptionOperation.GetSubscription(GetSubscriptionID(), _context, useCache);
            }
            return _subscription;
        }

        // free trials associated with this plan
        public List<FreeTrial> GetFreeTrials()
        {
            return GetFreeTrials(_accountID, _context);
        }

        protected static FreeTrial FreeTrialFromDb(FreeTrialDb dbFreeTrial, ILambdaContext context)
        {
            FreeTrial freeTrial = null;
            if (FormatValue.NotNull(dbFreeTrial))
            {
                freeTrial = new FreeTrial()
                {
                    AccountID = dbFreeTrial.AccountID,
                    Capability = dbFreeTrial.Capability,
                    EndDate = dbFreeTrial.EndDate,
                    FreeTrialID = dbFreeTrial.FreeTrialID,
                    FromSubscriptionPlan = dbFreeTrial.FromSubscription,
                    LastUpdate = dbFreeTrial.LastUpdate,
                    CreateDate = dbFreeTrial.CreateDate,
                    NumberOfDays = dbFreeTrial.NumberOfDays,
                    StartDate = dbFreeTrial.StartDate,
                    ToSubscriptionPlan = dbFreeTrial.ToSubscription,
                    Upgraded = dbFreeTrial.Upgraded
                };
            }

            return freeTrial;
        }

        public static List<FreeTrial> GetFreeTrials(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<FreeTrial> trials = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        MemcachedStore.Add<List<FreeTrial>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_FREE_TRIALS_FORMAT_KEY, accountID), trials, context);
                    }

                    if (FormatValue.IsNull(trials))
                    {
                        trials = new List<FreeTrial>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "FreeTrial",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IEnumerable<FreeTrialDb> freeTrialDbs = DbCRUD<FreeTrialDb>.Query(request, context);
                        if (FormatValue.NotNull(freeTrialDbs))
                        {
                            foreach (FreeTrialDb freeTrialDb in freeTrialDbs)
                            {
                                trials.Add(FreeTrialFromDb(freeTrialDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(trials))
                                {
                                    if (trials.Count > 0)
                                    {
                                        MemcachedStore.Add<List<FreeTrial>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_FREE_TRIALS_FORMAT_KEY, accountID), trials, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("SubscriptionPlan::GetFreeTrials", ex, context);
            }

            return trials;
        }

        // plan instance factory
        protected static SubscriptionPlan CreateInstance(string accountID, string subscriptionType, string billingCycle, ILambdaContext context)
        {
            SubscriptionPlan subscriptionPlan = null;

            switch (SubscriptionType.StringToType(subscriptionType))
            {
                case SubscriptionType.Type.Free: subscriptionPlan = new FreeSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Basic: subscriptionPlan = new BasicSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Plus: subscriptionPlan = new PlusSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Premium: subscriptionPlan = new PremiumSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.PremiumPlus: subscriptionPlan = new PremiumPlusSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Essential: subscriptionPlan = new EssentialSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.TheWorks: subscriptionPlan = new TheWorksSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Professional: subscriptionPlan = new ProfessionalSubscription(accountID, billingCycle, context); break;
                case SubscriptionType.Type.Enterprise: subscriptionPlan = new EnterpriseSubscription(accountID, billingCycle, context); break;
                default: subscriptionPlan = new FreeSubscription(accountID, billingCycle, context); break;
            }

            return subscriptionPlan;
        }


        public static SubscriptionPlan GetPlan(string accountID, ILambdaContext context)
        {
            SubscriptionPlan subscriptionPlan = null;

            string organizationID = accountID;
            string accountType = "";
            SubscriptionInfo subscriptionInfo = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                // need to check account type as it could be a staff member
                AccountDb dbAccount = DbCRUD<AccountDb>.Read(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    accountType = dbAccount.AccountType;
                    subscriptionInfo = dbAccount.SubscriptionInfo;

                    // need to check account type as it could be a staff member
                    if (AccountType.StringToType(dbAccount.AccountType) == AccountType.Type.Staff)
                    {
                        // need to switch over to the organization account
                        OrganizationStaffDb dbStaff = DbCRUD<OrganizationStaffDb>.Read(accountID, context);
                        if (FormatValue.NotNull(dbStaff))
                        {
                            organizationID = dbStaff.OrganizationID;
                            accountType = AccountType.TypeToString(AccountType.Type.Organization);

                            AccountDb dbOrganization = DbCRUD<AccountDb>.Read(organizationID, context);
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

                        DbCRUD<AccountDb>.Update(organizationID, context, put: () => new AccountDb
                        {
                            SubscriptionInfo = subscriptionInfo,
                        });
                    }

                    subscriptionPlan = CreateInstance(organizationID, dbAccount.SubscriptionInfo.Subscription, subscriptionInfo.BillingCycle, context);
                }
            }

            return subscriptionPlan;
        }

        public static SubscriptionPlan GetPlan(string accountID, SubscriptionInfo info, ILambdaContext context)
        {
            return CreateInstance(accountID, info.Subscription, info.BillingCycle, context);
        }

        // discount for the account?  
        public FeeStructure GetFeeStructure()
        {
            FeeStructure feeStructure = null;
            FeeTypeItem feeType = GetFeeTypeItem($"{GetAccountType()}-{GetSubscriptionType()}");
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

        // subscription rules enforcement
        public bool CanCreateCampaign()
        {
            bool canCreate = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.CampaignAllowance > 0);
            }
            return canCreate;
        }
        
        public bool CanCreateStore()
        {
            bool canCreate = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.StoreAllowance > 0);
            }
            return canCreate;
        }

        public bool CanCreateTicket()
        {
            bool canCreate = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.TicketAllowance > 0);
            }
            return canCreate;
        }

        public bool CanCreateStaff()
        {
            bool canCreate = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.StaffAllowance > 0);
            }
            return canCreate;
        }

        public bool CanCreateRaffle()
        {
            bool canCreate = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.RaffleAllowance > 0);
            }
            return canCreate;
        }

        public bool CanCreateAuction()
        {
            bool canCreate = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.AuctionAllowance > 0);
            }
            return canCreate;
        }

        public bool CanCreateContact()
        {
            bool canCreate = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                canCreate = (subscription.ContactAllowance > 0);
            }
            return canCreate;
        }

        public bool WithinCampaignAllowance(long currentCampaignCount) 
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if(FormatValue.NotNull(subscription)) 
            {
                allow = (currentCampaignCount <= subscription.CampaignAllowance);
            }
            return allow;
        }

        public bool WithinStoreAllowance(long currentStoreCount)
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentStoreCount <= subscription.StoreAllowance);
            }
            return allow;
        }

        public bool WithinTicketAllowance(long currentTicketCount)
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentTicketCount <= subscription.TicketAllowance);
            }
            return allow;
        }

        public bool WithinStaffAllowance(long currentStaffCount)
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentStaffCount <= subscription.StaffAllowance);
            }
            return allow;
        }

        public bool WithinRaffleAllowance(long currentRaffleCount)
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentRaffleCount <= subscription.RaffleAllowance);
            }
            return allow;
        }

        public bool WithinAuctionAllowance(long currentAuctionCount)
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentAuctionCount <= subscription.AuctionAllowance);
            }
            return allow;
        }

        public bool WithinMonthlyAllowance(long currentEmailCount)
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentEmailCount <= subscription.MonthlyEmailAllowance);
            }
            return allow;
        }

        public bool WithinContactAllowance(long currentContactCount)
        {
            bool allow = false;
            Subscription subscription = GetSubscription();
            if (FormatValue.NotNull(subscription))
            {
                allow = (currentContactCount <= subscription.ContactAllowance);
            }
            return allow;
        }
    }

    public class FreeSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected FreeSubscription() { }

        public FreeSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Free);
        }
    }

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

    public class PlusSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected PlusSubscription() { }

        public PlusSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.Plus);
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

    public class PremiumPlusSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected PremiumPlusSubscription() { }

        public PremiumPlusSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.PremiumPlus);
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

    public class TheWorksSubscription : SubscriptionPlan
    {
        // force explicit construction
        protected TheWorksSubscription() { }

        public TheWorksSubscription(string accountID, string billingCycle, ILambdaContext context)
            : base(accountID, billingCycle, context)
        {
        }

        public override string GetSubscriptionType()
        {
            return SubscriptionType.TypeToString(SubscriptionType.Type.TheWorks);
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
}
