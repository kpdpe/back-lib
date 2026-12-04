using Amazon.Lambda.Core;
using Enyim.Caching.Memcached.Protocol.Binary;
using ScanPay.Class.Model;
using ScanPay.CRM.Model;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.Organization.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Subscription.Model
{
    public class SubscriptionValidator : BaseService
    {
        protected string _accountID = "";
        protected string _unclaimedAddOnItemID = "";

        protected SubscriptionValidator()
          : base()
        {
        }

        protected SubscriptionValidator(ILambdaContext context)
          : base(context)
        {
        }

        public SubscriptionValidator(string accountID, ILambdaContext context)
         : base(context)
        {
            _accountID = accountID;
        }

        protected async Task<string> GetUnclaimedAddOnItemIDAsync(string addOnItemType)
        {
            if (FormatValue.EmptyValue(_unclaimedAddOnItemID))
            {
                _unclaimedAddOnItemID = await GetUnclaimedAddOnItemAsync(addOnItemType);
            }

            return _unclaimedAddOnItemID;
        }


        protected async Task<bool> HasClaimAddOnItemAsync(string addOnItemType)
        {
            string itemID = await GetUnclaimedAddOnItemIDAsync(addOnItemType);
            return FormatValue.NotEmptyValue(itemID);
        }

        protected async Task<bool> CanCreateAsync(SubscriptionPlan plan, string addOnItemType)
        {
            bool canCreate = false;

            switch (AddOnItemType.StringToType(addOnItemType)) 
            {
                case AddOnItemType.Type.Class: canCreate = await plan.CanCreateClassAsync(); break;
                case AddOnItemType.Type.Staff: canCreate = await plan.CanCreateStaffAsync(); break;
                case AddOnItemType.Type.Store: canCreate = await plan.CanCreateStoreAsync(); break;
                case AddOnItemType.Type.Event: canCreate = await plan.CanCreateTicketAsync(); break;
                case AddOnItemType.Type.Raffle: canCreate = await plan.CanCreateRaffleAsync(); break;
                case AddOnItemType.Type.Auction: canCreate = await plan.CanCreateAuctionAsync(); break;
                case AddOnItemType.Type.Campaign: canCreate = await plan.CanCreateCampaignAsync(); break;
                default: canCreate = false; break;
            }

            return canCreate;
        }

        protected async Task<long> GetClassUsageCountAsync()
        {
            long currentClassCount = 0;

            List<DataModel.Model.Class> classes = await ClassOperation.GetClassesAsync(_accountID, _context);
            if (FormatValue.NotNull(classes))
            {
                currentClassCount = classes.Count;
            }

            return currentClassCount;
        }

        protected async Task<long> GetStoreUsageCountAsync()
        {
            long currentStoreCount = 0;

            List<StoreFront> stores = await Store.Model.StoreOperation.GetStoreFrontsAsync(_accountID, _context);
            if (FormatValue.NotNull(stores))
            {
                currentStoreCount = stores.Count;
            }

            return currentStoreCount;
        }

        protected async Task<long> GetEventUsageCountAsync()
        {
            long currentEventUsageCount = 0;
            List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(_accountID, EventType.TypeToString(EventType.Type.Event), _context);
            if (FormatValue.NotNull(events)) 
            {
                currentEventUsageCount = events.Count;
            }
            return currentEventUsageCount;
        }

        protected async Task<long> GetRaffleUsageCountAsync()
        {
            long currentEventUsageCount = 0;
            List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(_accountID, EventType.TypeToString(EventType.Type.Raffle), _context);
            if (FormatValue.NotNull(events))
            {
                currentEventUsageCount = events.Count;
            }
            return currentEventUsageCount;
        }

        protected async Task<long> GetAuctionUsageCountAsync()
        {
            long currentEventUsageCount = 0;
            List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(_accountID, EventType.TypeToString(EventType.Type.Auction), _context);
            if (FormatValue.NotNull(events))
            {
                currentEventUsageCount = events.Count;
            }
            return currentEventUsageCount;
        }

        protected async Task<long> GetStaffUsageCountAsync()
        {
            long currentStaffCount = 0;

            List<OrganizationStaff> staffs = await OrganizationOperation.GetStaffsAsync(_accountID, _context);
            if (FormatValue.NotNull(staffs)) 
            {
                currentStaffCount = staffs.Count;
            }

            return currentStaffCount;
        }

        protected async Task<long> GetMonthlyEmailUsageCountAsync()
        {
            long monthlyEmailUsageCount = 0;

            SubscriptionActivity activity = await SubscriptionOperation.CreateNewIfNotExistSubscriptionActivityAsync(_accountID, FormatValue.GetYearMonth(), _context);
            if ((FormatValue.NotNull(activity)))
            {
                monthlyEmailUsageCount = activity.MonthlyEmailsSent;
            }

            return monthlyEmailUsageCount;
        }

        protected async Task<long> GetContactUsageCountAsync()
        {
            long currentContactCount = 0;
            List<DonorContact> contacts = await CRMOperation.GetDonorContactsAsync(_accountID, _context);
            if (FormatValue.NotNull(contacts)) 
            {
                currentContactCount = contacts.Count;
            }

            return currentContactCount;
        }

        protected async Task<long> GetCampaignUsageCountAsync()
        {
            long currentCampaignCount = 0;
            List<CampaignInfo> campaigns = await CampaignOperation.GetCampaignsAsync(_accountID, _context);
            if (FormatValue.NotNull(campaigns)) 
            {
                currentCampaignCount = campaigns.Count;
            }
            return currentCampaignCount;
        }


        protected async Task<long> GetUsageCountAsync(string addOnItemType)
        {
            long usage = 0;

            switch (AddOnItemType.StringToType(addOnItemType))
            {
                case AddOnItemType.Type.Class: usage = await GetClassUsageCountAsync(); break;
                case AddOnItemType.Type.Staff: usage = await GetStaffUsageCountAsync(); break;
                case AddOnItemType.Type.Store: usage = await GetStoreUsageCountAsync(); break;
                case AddOnItemType.Type.Event: usage = await GetEventUsageCountAsync(); break;
                case AddOnItemType.Type.Raffle: usage = await GetRaffleUsageCountAsync(); break;
                case AddOnItemType.Type.Auction: usage = await GetAuctionUsageCountAsync(); break;
                case AddOnItemType.Type.Campaign: usage = await GetCampaignUsageCountAsync(); break;
                case AddOnItemType.Type.Email: usage = await GetMonthlyEmailUsageCountAsync(); break;
                case AddOnItemType.Type.Contact: usage = await GetContactUsageCountAsync(); break;
                default: usage = long.MaxValue; break;
            }
            
            return usage;
        }

        protected async Task<bool> WithinAllowanceAsync(SubscriptionPlan plan, string addOnItemType)
        {
            bool withinAllowance = false;
            long usageCount = await GetUsageCountAsync(addOnItemType);

            switch (AddOnItemType.StringToType(addOnItemType))
            {
                case AddOnItemType.Type.Class: withinAllowance = await plan.WithinClassAllowanceAsync(usageCount); break;
                case AddOnItemType.Type.Staff: withinAllowance = await plan.WithinStaffAllowanceAsync(usageCount); break;
                case AddOnItemType.Type.Store: withinAllowance = await plan.WithinStoreAllowanceAsync(usageCount); break;
                case AddOnItemType.Type.Event: withinAllowance = await plan.WithinTicketAllowanceAsync(usageCount); break;
                case AddOnItemType.Type.Raffle: withinAllowance = await plan.WithinRaffleAllowanceAsync(usageCount); break;
                case AddOnItemType.Type.Auction: withinAllowance = await plan.WithinAuctionAllowanceAsync(usageCount); break;
                case AddOnItemType.Type.Campaign: withinAllowance = await plan.WithinCampaignAllowanceAsync(usageCount); break;
                case AddOnItemType.Type.Contact: withinAllowance = await plan.WithinContactAllowanceAsync(usageCount); break;
                default: withinAllowance = false; break;
            }

            return withinAllowance;
        }

        public async Task CheckSubscriptionAsync(string accountID, string addOnItemType)
        {
            // apply subscription rule
            SubscriptionPlan plan = await SubscriptionPlan.GetPlanAsync(accountID, _context);
            if (FormatValue.NotNull(plan))
            {
                if (!await CanCreateAsync(plan, addOnItemType))
                {
                    throw ResponseStatusFactory.BadRequest($"There is no allowance for creating {addOnItemType} with your {plan.GetSubscriptionType()}!");
                }

                if (!await WithinAllowanceAsync(plan, addOnItemType))
                {
                    if (!await HasClaimAddOnItemAsync(addOnItemType))
                    {
                        throw ResponseStatusFactory.TooManyRequests($"You exceeded allowable {addOnItemType} creation for subscription plan - {plan.GetSubscriptionType()}!");
                    }
                }
            }
        }

        protected async Task<string> GetUnclaimedAddOnItemAsync( string addOnItemType)
        {
            string unclaimedAddOnItemID = "";
            try
            {
                List<SubscriptionAddOnItem> addOnItems = await SubscriptionOperation.GetSubscriptionAddOnItemsAsync(_accountID, _context);
                foreach (SubscriptionAddOnItem addOnItem in addOnItems)
                {
                    // look for active addon item
                    if (FormatValue.IsEqual(addOnItem.ItemType, addOnItemType) && StatusStateType.StringToStatus(addOnItem.StatusState) == StatusStateType.Type.Active)
                    {
                        unclaimedAddOnItemID = addOnItem.SubscriptionAddOnItemID;
                        break;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionValidator::GetUnclaimedAddOnItemAsync", ex, _context);
                throw;
            }
            return unclaimedAddOnItemID;
        }

        public async Task ClaimAddOnItemAsync(string accountID, string addOnItemType, long quantity=1)
        {
            try
            {
                if (await HasClaimAddOnItemAsync(addOnItemType))
                {
                    string unclaimedAddOnItemID = await GetUnclaimedAddOnItemIDAsync(addOnItemType);
                    if (FormatValue.NotEmptyValue(unclaimedAddOnItemID))
                    {
                        SubscriptionAddOnItemDb dbItem = await DbCRUD<SubscriptionAddOnItemDb>.ReadAsync(unclaimedAddOnItemID, _context);
                        if (FormatValue.NotNull(dbItem))
                        {
                            if (dbItem.ClaimedUnitQuantity < dbItem.PurchasedUnitQuantity)
                            {
                                // nonprofit could have bought more than 1 class.... make sure claimed = purchased to toggle AddOnItem as claimed. 
                                long claimedUnitQuantity = dbItem.ClaimedUnitQuantity + quantity;
                                await DbCRUD<SubscriptionAddOnItemDb>.UpdateAsync(unclaimedAddOnItemID, _context, put: () => new SubscriptionAddOnItemDb
                                {
                                    ClaimedUnitQuantity = claimedUnitQuantity,
                                    LastUpdate = DefaultValue.UtcNow(),
                                    StatusState = claimedUnitQuantity >= dbItem.PurchasedUnitQuantity ? StatusStateType.StatusToString(StatusStateType.Type.Claimed) : dbItem.StatusState
                                });

                                await SubscriptionOperation.RefreshSubscriptionAddOnItemCacheAsync(accountID, _context);

                                // update subscription activity
                                await SubscriptionOperation.AdjustSubscriptionAddOnsAsync(accountID, dbItem.AddOnMenuItemID, quantity, _context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SubscriptionValidator::GetUnclaimedAddOnItemAsync", ex, _context);
                throw;
            }
        }
    }
}
