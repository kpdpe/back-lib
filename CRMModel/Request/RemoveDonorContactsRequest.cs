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
    public class RemoveDonorContactsRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // list of contacts to remove
        [JsonProperty("contact_ids")]
        public List<string> ContactIDs { get; set; } = new List<string>();

        // delete all - if set to true, no need to set contact_ids
        [JsonProperty("remove_all")]
        public bool RemoveAll{ get; set; } = false;
    }
}
