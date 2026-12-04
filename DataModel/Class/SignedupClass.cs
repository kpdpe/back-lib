using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SignedupClass
    {
        [JsonProperty("signup_id")]
        public string SignupID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_name")]
        public string ClassName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_start_datetime")]
        public DateTime? ClassStartDateTime { get; set; } = null;

        [JsonProperty("class_end_datetime")]
        public DateTime? ClassEndDateTime { get; set; } = null;

        [JsonProperty("active_class_id")]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pdf_url")]
        public string PDFUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("signup_status")]
        public string SignupStatus { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Paid);

        [JsonProperty("number_of")]
        public long NumberOf { get; set; } = 1;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;

    }
}
