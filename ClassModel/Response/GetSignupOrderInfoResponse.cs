using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Class.Model
{
    public class GetSignupOrderInfoResponse : LambdaResponse
    {
        [JsonProperty("owner")]
        public string Owner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("small_logo_path")]
        public string SmallLogoPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intake_rules")]
        public IntakeRules IntakeRules { get; set; } = null;

        [JsonProperty("order")]
        public SignupOrder Order { get; set; } = null;

        [JsonProperty("signup_items")]
        public List<SignedupClassItem> Items { get; set; } = new List<SignedupClassItem>();

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_shipping_address")]
        public bool RequireShippingAddress { get; set; } = false;
    }
}
