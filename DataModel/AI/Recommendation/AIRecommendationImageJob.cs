using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AIRecommendationImageJob
    {
        [JsonProperty("job_id")]
        public string JobID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("attempt")]
        public int Attempt { get; set; } = 1;

        [JsonProperty("recommendation_id")]
        public string RecommendationID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("channel")]
        public string Channel
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("cause_statement")]
        public string CauseStatement { get; set; } = DefaultValue.EMPTY_STRING;


        [JsonProperty("images")]
        public List<AIRecommendedImage> Images
        {
            get;
            set;
        } =
            new List<AIRecommendedImage>();
    }
}
