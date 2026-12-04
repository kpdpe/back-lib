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
    public class UpdateContactGroupRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("group_id")]
        public string GroupID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_group")]
        public DonorContactGroup ContactGroup { get; set; } = null;

        [JsonProperty("contact_ids")]
        public List<string> ContactIDs { get; set; } = null;
    }
}
