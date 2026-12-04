using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Admission
    {
        [JsonProperty("active_class_id")]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class")]
        public string Class { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_name")]
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location")]
        public Address? Location { get; set; } = null;

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_start_datetime")]
        public DateTime? ClassStartDateTime { get; set; } = null;

        [JsonProperty("class_end_datetime")]
        public DateTime? ClassEndDateTime { get; set; } = null;

        [JsonProperty("last_updated")]
        public DateTime? LastUpdated { get; set; } = null;

        [JsonProperty("signup_date")]
        public DateTime? SignupDate { get; set; } = null;

        [JsonProperty("updated_by")]
        public string UpdatedByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("number_of")]
        public long NumberOf { get; set; } = 1;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;

        [JsonProperty("signup_status")]
        public string SignupStatus { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Published);

        [JsonProperty("signedup_url")]
        public string SignedupUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_number")]
        public string ClassNumber { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
