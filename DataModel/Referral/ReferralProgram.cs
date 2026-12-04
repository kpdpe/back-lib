using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class ReferralProgram
    {
        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        [JsonProperty("program_code")]
        public string ProgramCode { get; set; } = DefaultValue.EMPTY_STRING;

        // name/code 
        [JsonProperty("program_name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description 
        [JsonProperty("program_description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // program code attributes
        [JsonProperty("program_attributes")]
        public ProgramAttributes? CodeAttributes { get; set; } = null;

        // date created
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // date updated
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // time box for the program - start
        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        // time box for the program - end
        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; } = null;
    }
}
