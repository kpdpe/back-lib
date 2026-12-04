using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OrganizationStaff
    {
        [JsonProperty("organization_staff_id")]
        public string OrganizationStaffID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string Firstname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string Lastname { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("privilege")]
        public StaffPrivilege Privilege { get; set; } =  new StaffPrivilege();

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("care_of")]
        public CareOf CareOf{ get; set; } = new CareOf();
    }

    public class OrganizationStaffInfo
    {
        [JsonProperty("organization_staff_id")]
        public string OrganizationStaffID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("privilege")]
        public StaffPrivilege Privilege { get; set; } = new StaffPrivilege();

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("care_of")]
        public CareOf CareOf { get; set; } = new CareOf();

    }
}
