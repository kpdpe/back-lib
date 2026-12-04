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
    public class UpdateSignedupClassInfoRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // format: {TicketOrderItemID}_{NumberOf}
        [JsonProperty("signedup_admissionid")]
        public string SignedupAdmissionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_status")]
        public string ClassStatus { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
