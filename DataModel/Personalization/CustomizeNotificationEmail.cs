using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CustomizeNotificationEmail
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_content")]
        public string EmailContent { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("customize")]
        public bool Customize { get; set; } = true;
    }
}
