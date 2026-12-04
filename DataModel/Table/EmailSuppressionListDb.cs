using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("EmailSuppressionList")]
    public class EmailSuppressionListDb
    {
        // make sure email is stored in lowercase

        [PrimaryKey]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;

        public string Source { get; set; } = EmailSuppressionType.TypeToString(EmailSuppressionType.Type.SES);

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
