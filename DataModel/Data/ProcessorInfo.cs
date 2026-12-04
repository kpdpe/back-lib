using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ProcessorInfo
    {
        [JsonProperty("processor_info_id")]
        public string ProcessorInfoID { get; set; } = DefaultValue.EMPTY_STRING;

        // processor - stripe, braintree,..., etc
        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        // runway
        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // time of creation
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // lastupdate
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // default to charge card
        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        // account id -INDEX
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // customer id
        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        // email 
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("lookup_key_id")]
        public string LookupKeyID { get; set; } = DefaultValue.EMPTY_STRING;

        // holder name
        [JsonProperty("holder_name")]
        public string HolderName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("identity_type")]
        public string IdentityType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("setup_intent_client_secret")]
        public string SetupIntentClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("platform_customer_id")]
        public string PlatformCustomerID { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
