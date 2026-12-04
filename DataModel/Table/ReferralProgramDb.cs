using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("ReferralProgram")]
    public class ReferralProgramDb
    {
        [PrimaryKey]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        // owner account of the referral program 
        public string AccountID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        // unique code for the program, used in referral links, immutable after creation
        public string ProgramCode { get; set; } = DefaultValue.EMPTY_STRING;

        // name for the program - human friendly, not unique, can be updated
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description 
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // program code attributes
        public ProgramAttributes? CodeAttributes { get; set; } = null;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // date updated
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // time box for the program - start
        public DateTime? StartDate { get; set; } = null;

        // time box for the program - end
        public DateTime? EndDate { get; set; } = null;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // Fallback payout policy
        public string DefaultPayoutPolicyCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Active);
    }
}
