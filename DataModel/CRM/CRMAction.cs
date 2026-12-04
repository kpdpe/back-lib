using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CRMAction
    {
        [JsonProperty("crm_action_type")]
        public string CRMActionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_detail")]
        public string CRMActionDetail { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
