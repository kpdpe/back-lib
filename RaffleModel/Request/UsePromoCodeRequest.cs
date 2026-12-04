using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Raffle.Model
{
    public class UsePromoCodeRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
