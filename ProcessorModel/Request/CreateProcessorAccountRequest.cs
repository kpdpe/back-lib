using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class CreateProcessorAccountRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_name")]
        public string BusinessName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_ein")]
        public string BusinessEIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_industry")]
        public string BusinessIndustry { get; set; } = "8398";

        [JsonProperty("business_type")]
        public string BusinessType { get; set; } = BusinessCategory.CategoryToString(BusinessCategory.Category.NonProfit);

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_four_ssn")]
        public string LastFourSSN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = "+19495226692";

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; } = "https://gogiveanywhere.com";

        [JsonProperty("address")]
        public Address Address { get; set; } = new Address();

        [JsonProperty("dob")]
        public string DOB { get; set; } = DefaultValue.EMPTY_STRING;

        //!TODO: need to get IP of the requestor and pass it along.
        [JsonProperty("ip_address")]
        public string IpAddress { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("currency_code")]
        public string CurrenyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);
    }
}
