using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public abstract class TextMessagingAccountRequest :
        LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
