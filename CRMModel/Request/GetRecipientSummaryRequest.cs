using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.CRM.Model
{
    public class GetRecipientSummaryRequest : LambdaRequest
    {
        [JsonProperty("account_id")] public string AccountID { get; set; } = "";
        [JsonProperty("channel")] public string Channel { get; set; } = "email";
        [JsonProperty("group_type")] public string GroupType { get; set; } = "managed";
        [JsonProperty("group_ids")] public List<string> GroupIDs { get; set; } = new List<string>();
        [JsonProperty("contact_id")] public string ContactID { get; set; } = "";
        [JsonProperty("country_code")] public string CountryCode { get; set; } = "US";
    }
}
