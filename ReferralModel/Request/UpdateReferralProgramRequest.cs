using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Referral.Model
{
    public class UpdateReferralProgramRequest : LambdaRequest
    {
        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("program_name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description 
        [JsonProperty("program_description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // program code attributes
        [JsonProperty("program_attributes")]
        public ProgramAttributes CodeAttributes { get; set; } = null;

        // time box for the program - start
        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        // time box for the program - end
        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; } = null;
    }
}
