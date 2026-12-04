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
    public class GetSignedupClassInfoRequest : LambdaRequest
    {
        // format: {SignedupOrderItemID}_{NumberOf}
        [JsonProperty("signedup_admissionid")]
        public string SignedupAdmissionID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
