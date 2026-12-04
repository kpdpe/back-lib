using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class RecommendationImageResolution
    {
        public bool IsReady { get; set; } = false;

        public bool IsFailed { get; set; } = false;

        public bool TimedOut { get; set; } = false;

        public bool WasRequested { get; set; } = false;

        public string RecommendationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImageStatus { get; set; } = DefaultValue.EMPTY_STRING;

        public string Error { get; set; } = DefaultValue.EMPTY_STRING;

        public AIRecommendedImage? Image { get; set; } = null;
    }
}
