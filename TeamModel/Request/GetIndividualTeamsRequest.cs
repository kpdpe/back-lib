using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Team.Model
{
    public class GetIndividualTeamsRequest : LambdaRequest
    {
        // Platform account ID of the individual 
        [JsonProperty("member_account_id")]
        public string MemberAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // External - email of the individual
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
