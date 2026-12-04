using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AddOnMenuItem
    {
        [JsonProperty("addon_menuitem_id")]
        public string AddOnMenuItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        // price of the add-on item
        [JsonProperty("unit_price")]
        public decimal UnitPrice { get; set; } = 0;

        // quantity 
        [JsonProperty("unit_quantity")]
        public long UnitQuantity { get; set; } = 0;

        // recurring frequency: day, week, month, year
        [JsonProperty("frequency")]
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        // name of the add-on item
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // category of the add-on item
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // json for tiers if type is tiered
        [JsonProperty("tiers")]
        public string Tiers { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the add-on item: flat, tiered, metered, seatbased
        [JsonProperty("type")]
        public string Type { get; set; } = AddOnType.TypeToString(AddOnType.Type.Flat);

        // type of the add-on item: flat, tiered, metered, seatbased
        [JsonProperty("item_type")]
        public string ItemType { get; set; } = DefaultValue.EMPTY_STRING;

        // item will not be deleted, only marked as inactive as we need it for accounting purposes
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Active);

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
