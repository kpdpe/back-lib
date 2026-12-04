using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.PromoCode.Model
{
    public class UpdatePromoCodeRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code_id")]
        public string PromoCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promo_code")]
        public DataModel.Model.PromoCode PromoCode { get; set; } = null;
    }
}
