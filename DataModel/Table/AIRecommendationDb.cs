using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("AIRecommendation")]
    public class AIRecommendationDb
    {
        [PrimaryKey]
        public string RecommendationID { get; set; } = Guid.NewGuid().ToString("N");

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Channel { get; set; } = DefaultValue.EMPTY_STRING;

        public string PublishedResourceID { get; set; } = string.Empty;

        public string ResourceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CauseStatement { get; set; } = DefaultValue.EMPTY_STRING;

        public string RequestJson { get; set; } = DefaultValue.EMPTY_STRING;

        public string ResultJson { get; set; } = DefaultValue.EMPTY_STRING;

        public string AssetManifestJson { get; set; } = DefaultValue.EMPTY_STRING;

        public string Status { get; set; } = AIRecommendationStatus.Generated;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; }

        public string ErrorMessage { get; set; } = DefaultValue.EMPTY_STRING;

        public long CreateDateEpochMs { get; set; }

        public long LastUpdateEpochMs { get; set; }

        public long ExpireAtEpochSeconds { get; set; }

        /*
         * Optional orchestration context.
         */
        public string? JourneyInstanceID { get; set; }

        public string? ConversationID { get; set; }
    }
}
