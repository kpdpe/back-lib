using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.DataModel.Model;

namespace ScanPay.Account.Model
{
    public class CreateAccountBaseRequest: LambdaRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("password")]
        public string Password { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DataModel.Model.AccountType.TypeToString(DataModel.Model.AccountType.Type.User);

        [JsonProperty("subscription")]
        public string Subscription { get; set; } = SubscriptionType.TypeToString(DataModel.Model.SubscriptionType.Type.Free);

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("currency_code")]
        public string CurrenyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class CreateAccountRequest: CreateAccountBaseRequest
    {
        [JsonProperty("dial_code")]
        public string DialCode { get; set; } = "+1";

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("partner")]
        public string Partner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("silent_mode")]
        public bool SilentMode { get; set; } = false;

        [JsonProperty("referral_program_code")]
        public string ReferralProgramCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
