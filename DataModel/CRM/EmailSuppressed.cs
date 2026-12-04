using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EmailSuppressed
    {
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reason")]
        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source")]
        public string Source { get; set; } = EmailSuppressionType.TypeToString(EmailSuppressionType.Type.SES);

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();
    }
}
