using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Account.Model
{
    public class GetAccountResponse : LambdaResponse
    {
        [JsonProperty("account_summary")]
        public AccountSummary AccountSummary { get; set; } = new AccountSummary();

        [JsonProperty("chat_token")]
        public string ChatToken { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
