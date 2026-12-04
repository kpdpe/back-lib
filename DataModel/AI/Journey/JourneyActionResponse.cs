using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class JourneyActionResponse
    {
        public string Status { get; set; } = "success";

        public string? Message { get; set; }

        public JourneyUIResponse? UI { get; set; }

        public bool RequiresUserInput { get; set; }

        public string? JourneyType { get; set; }

        public string? JourneyInstanceID { get; set; }

        public string? Stage { get; set; }
    }
}
