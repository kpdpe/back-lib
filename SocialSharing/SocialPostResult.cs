using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.SocialSharing.Model
{
    public class SocialPostResult
    {
        public string PlatformType { get; set; } = "";

        public bool Success { get; set; }

        public string Status { get; set; } = "";

        public string Message { get; set; } = "";

        public string ExternalPostID { get; set; } = "";

        public string PostUrl { get; set; } = "";

        public DateTime? PublishedDate { get; set; }

        public string ErrorCode { get; set; } = "";

        public string ErrorMessage { get; set; } = "";
    }
}
