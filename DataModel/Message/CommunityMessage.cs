using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model.Message
{
    public class CommunityMessage
    {
        [JsonProperty("to_member_account_id")]
        public string ToMemberAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
