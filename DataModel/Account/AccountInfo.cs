using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class AccountSecuritySettings
    {
        [JsonProperty("enable_mfa")]
        public bool EnableMFA { get; set; } = false;
    }

    public class AccountInfo
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_number")]
        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("middle_name")]
        public string MiddleName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = AccountType.TypeToString(AccountType.Type.User);

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("password")]
        public string Password { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("address")]
        public Address? Address { get; set; } = null;

        [JsonProperty("dob")]
        public DOB? DOB { get; set; } = null;

        [JsonProperty("gender")]
        public string Gender { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("security_settings")]
        public AccountSecuritySettings SecuritySettings { get; set; } = new AccountSecuritySettings();
    }
}
