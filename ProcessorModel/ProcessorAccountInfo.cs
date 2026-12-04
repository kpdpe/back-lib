using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class ProcessorAccountInfo
    {
        [JsonProperty("company_info")]
        public CompanyInfo CompanyInfo { get; set; } = null;

        [JsonProperty("individual_info")]
        public IndividualInfo IndividualInfo { get; set; } = null;

        [JsonProperty("onboarded")]
        public bool Onboarded { get; set; } = false;

        [JsonProperty("business_type")]
        public string BusinessType { get; set; } = DefaultValue.EMPTY_STRING;
        
        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("currency_code")]
        public string CurrenyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);
    }
}
