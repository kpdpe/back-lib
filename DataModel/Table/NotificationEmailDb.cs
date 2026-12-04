using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("NotificationEmail")]
    public class NotificationEmailDb
    {
        // {name-runway}
        [PrimaryKey]
        public string NotificationEmailID { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last updated timestamp
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // content of the email
        public string EmailContent { get; set; } = DefaultValue.EMPTY_STRING;

        // content type 
        public string Type { get; set; } = MessageType.TypeToString(MessageType.Type.Html);

        // which runway
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        // which app
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        public string CustomContent { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
