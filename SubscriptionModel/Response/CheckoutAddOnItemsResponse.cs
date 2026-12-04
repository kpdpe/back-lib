using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Subscription.Model
{
    public class PaidAddOnItem : LambdaResponse
    {
        [JsonProperty("menu_item_id")]
        public string MenuItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("addon_item_id")]
        public string AddOnItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("itam_name")]
        public string ItemName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;
    }


    public class CheckoutAddOnItemsResponse: LambdaResponse
    {
        [JsonProperty("onetime_charge_items")]
        public List<PaidAddOnItem> OnetimeChargeItems { get; set; } = new List<PaidAddOnItem>();

        [JsonProperty("schedule_charge_items")]
        public List<PaidAddOnItem> ScheduleChargeItems { get; set; } = new List<PaidAddOnItem>();
    }
}
