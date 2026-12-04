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
    public class UpdateDonorContactRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("donor_contact")]
        public DonorContact Contact { get; set; } = null;

        [JsonProperty("group_ids")]
        public List<string> GroupIDs { get; set; } = null;

    }
}
