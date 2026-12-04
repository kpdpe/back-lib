using ScanPay.Utility.Model.AWS;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class NotificationEmail
    {
        // {name-runway}
        [JsonProperty("notification_email_id")]
        public string NotificationEmailID { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last updated timestamp
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // content of the email
        [JsonProperty("email_content")]
        public string EmailContent { get; set; } = DefaultValue.EMPTY_STRING;

        // content type 
        [JsonProperty("type")]
        public string Type { get; set; } = MessageType.TypeToString(MessageType.Type.Html);

        // which runway
        [JsonProperty("runway")]
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        // which app
        [JsonProperty("app_name")]
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
