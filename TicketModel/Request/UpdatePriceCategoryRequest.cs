using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Ticket.Model
{
    public class UpdatePriceCategoryRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price_category_id")]
        public string PriceCategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price_category")]
        public TicketPriceCategory PriceCategory { get; set; } = null;
    }
}
