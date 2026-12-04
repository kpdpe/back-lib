using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class UpdateEmailAddressRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address_id")]
        public string AddressID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("signature")]
        public string Signature { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_info")]
        public CRMEmailAddress EmailInfo { get; set; } = null;
    }
}
