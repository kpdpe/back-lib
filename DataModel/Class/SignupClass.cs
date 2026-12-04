using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SignupClass
    {
        // the organization id
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // the class id
        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // datetime of the class
        [JsonProperty("class_date")]
        public DateTime? Date { get; set; } = null;

        // # of attendee   
        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;

        // will attend multiple class  
        [JsonProperty("recurring")]
        public bool Recurring{ get; set; } = false;

        // 10 -> will attend 10 classes including this one
        [JsonProperty("repeat_count")]
        public int RepeatCount { get; set; } = 0;

        // special instruction
        [JsonProperty("notes")]
        public string Notes { get; set; } = "";

        // additional information
        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo{ get; set; } = new();
    }
}
