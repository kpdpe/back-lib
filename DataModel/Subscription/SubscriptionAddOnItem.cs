using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SubscriptionAddOnItem
    {
        [JsonProperty("subscription_addon_item_id")]
        public string SubscriptionAddOnItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization is the owner of the subscription
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // associated add on item ID
        [JsonProperty("addon_menuitem_id")]
        public string AddOnMenuItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // name
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // price of the add-on item
        [JsonProperty("unit_price")]
        public decimal UnitPrice { get; set; } = 0;

        // quantity 
        [JsonProperty("unit_quantity")]
        public long UnitQuantity { get; set; } = 0;

        // quantity 
        [JsonProperty("target_purchased_unit_quantity")]
        public long TargetPurchasedUnitQuantity { get; set; } = 0;

        // recurring frequency: day, week, month, year
        [JsonProperty("frequency")]
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        // json for tiers if type is tiered
        [JsonProperty("tiers")]
        public string Tiers { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the add-on item: flat, tiered, metered, seatbased
        [JsonProperty("type")]
        public string Type { get; set; } = AddOnType.TypeToString(AddOnType.Type.Flat);

        // type of the add-on item: class, store, event,...,etc.
        [JsonProperty("item_type")]
        public string ItemType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("start_on")]
        public DateTime StartOn { get; set; } = DefaultValue.UtcNow();

        // when does this item end
        [JsonProperty("end_on")]
        public DateTime? EndOn { get; set; } = null;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Carted);

        // available unit quantity of the add-on item - use to track metered add-on items
        [JsonProperty("purchased_unit_quantity")]
        public long PurchasedUnitQuantity { get; set; } = 0;

        [JsonProperty("claimed_unit_quantity")]
        public long ClaimedUnitQuantity { get; set; } = 0;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("claimed_ids")]
        public List<string> ClaimedIDs { get; set; } = new List<string>();

        // payment id -> onetime - PaymentTransactionID, recurring - SchedulePaymentID
        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        // action - add/cancel
        [JsonProperty("action")]
        public string Action { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("quantity_change")]
        public long QuantityChange { get; set; } = 0;
    }
}
