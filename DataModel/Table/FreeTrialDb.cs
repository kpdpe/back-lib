using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("FreeTrial")]
    public class FreeTrialDb
    {
        // free_trial_id = account_id
        [PrimaryKey]
        public string FreeTrialID { get; set; } = DefaultValue.EMPTY_STRING;

        // date created 
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // date last updated
        public long NumberOfDays { get; set; } = 0;

        // start trial date
        public DateTime StartDate { get; set; } = DefaultValue.UtcNow();

        // end trial date
        public DateTime EndDate { get; set; } = DefaultValue.UtcNow();

        // upgraded date
        public DateTime? UpgradeDate { get; set; } = null;

        // upgrade during trial 
        public bool Upgraded { get; set; } = false;

        // upgrade to a paid subscription
        public string UpgradeToSubscription { get; set; } = DefaultValue.EMPTY_STRING;

        // runway
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Open);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
