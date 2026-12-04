using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Account.Model
{
    public class CreateIndividualRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DataModel.Model.AccountType.TypeToString(DataModel.Model.AccountType.Type.Individual);

        [JsonProperty("referral_program_code")]
        public string ReferralProgramCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
