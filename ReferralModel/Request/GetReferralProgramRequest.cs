using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class GetReferralProgramRequest : LambdaRequest
    {
        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("program_code")]
        public string ProgramCode { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
