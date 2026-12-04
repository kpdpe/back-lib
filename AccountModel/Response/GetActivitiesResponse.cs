using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class GetActivitiesResponse : LambdaResponse
    {
        [JsonProperty("activity_list")]
        public List<ShareActivity> Activities { get; set; }
    }
}
