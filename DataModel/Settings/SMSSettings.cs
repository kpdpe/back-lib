using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SMSSettings
    {
        [JsonProperty("text-messaging-pool")]
        public string TextMessagingPoolID { get; set; } = string.Empty;

        [JsonProperty("platform-pool")]
        public string PlatformPoolID { get; set; } = string.Empty;
    }
}
