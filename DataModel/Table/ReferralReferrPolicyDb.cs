using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ReferralPayoutPolicy")]
    public class ReferralPayoutPolicyDb
    {
        [PrimaryKey]
        public string ReferrerPolicyID { get; set; }

        [Index]
        public string ReferrerAccountID { get; set; }

        [Index]
        public string PolicyCode { get; set; }

        public bool? IsActive { get; set; } = true;

        // effective window
        public long EffectiveStartEpochMs { get; set; }

        public long? EffectiveEndEpochMs { get; set; }

        public string Reason { get; set; }

        public long CreateDateEpochMs { get; set; }

        public long UpdateDateEpochMs { get; set; }
    }
}
