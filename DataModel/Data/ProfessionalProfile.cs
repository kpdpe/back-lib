using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ProfessionalProfile
    {
        [JsonProperty("company")]
        public string Company{ get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("company_url")]
        public string CompanyUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("job_level")]
        public string JobLevel { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("department")]
        public string Department { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("linkedin_url")]
        public string LinkedInUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("employees_category")]
        public string EmployeesCategory { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("employee_count")]
        public long EmployeeCount { get; set; } = 0;

        [JsonProperty("revenue_category")]
        public string RevenueCategory { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("revenue")]
        public decimal Revenue { get; set; } = 0;

        [JsonProperty("sic_code")]
        public string SICCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("naics_code")]
        public string NAICSCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Industry")]
        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
