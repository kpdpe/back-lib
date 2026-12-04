using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Organization.Model
{
    public class RemoveStaffRequest : LambdaRequest
    {
        [JsonProperty("operator_id")]
        public string OperatorID { get; set; } = "";

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("staff_id")]
        public string StaffID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
