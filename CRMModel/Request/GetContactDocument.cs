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
    public class GetContactDocumentRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_id")]
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("document_id")]
        public string DocumentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
