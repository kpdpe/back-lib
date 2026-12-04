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
    public class CreateStaffRequest : LambdaRequest
    {
        [JsonProperty("operator_id")]
        public string OperatorID { get; set; } = "";
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("staff_privilege")]
        public StaffPrivilege Privilege { get; set; } = new StaffPrivilege();
    }
}
