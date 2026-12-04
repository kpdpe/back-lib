using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("SubscriptionAddOnItem")]
    public class SubscriptionAddOnItemDb
    {
        [PrimaryKey]
        public string SubscriptionAddOnItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization is the owner of the subscription
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // associated add on item ID
        public string AddOnMenuItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // when is this item starting
        public DateTime StartOn { get; set; } = DefaultValue.UtcNow();

        // when is this item starting
        public DateTime? EndOn { get; set; } = null;

        // recurring frequency: day, week, month, year
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToFriendlyString(RecurringFrequency.Frequency.Onetime);

        // unit quantity of the add-on item: 1 store or 1000 emails
        public long UnitQuantity { get; set; } = 1;

        // price of the unit add-on item: $10 for 1 store or $5 for 1000 emails 
        public decimal UnitPrice { get; set; } = 0;

        // available unit quantity of the add-on item - use to track metered add-on items
        public long PurchasedUnitQuantity { get; set; } = 0;

        // claimed
        public long ClaimedUnitQuantity { get; set; } = 0;

        // item will not be deleted, only marked as inactive as we need it for accounting purposes
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Active);

        // create date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // json for tiers if type is tiered
        public string Tiers { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the add-on item: flat, tiered, metered, seatbased
        public string Type { get; set; } = AddOnType.TypeToString(AddOnType.Type.Flat);

        // what is the item type: store, class, event,...etc. 
        public string ItemType { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the claimed item
        public List<string> ClaimedIDs { get; set; } = new List<string>();

        // payment id -> onetime - PaymentTransactionID, recurring - SchedulePaymentID
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
