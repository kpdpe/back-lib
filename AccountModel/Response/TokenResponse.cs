using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Account.Model
{
    public class MFAType
    {
        public const string SMS = "SMS";
        public const string TOTP = "TOTP";
    }

    public class LoginRequiredResponse : LambdaResponse
    {
        [JsonProperty("session")]
        public string Session { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class MFARequiredResponse : LoginRequiredResponse
    {
        [JsonProperty("mfa_type")]
        public string MFAType { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class TokenResponse: LambdaResponse
    {
        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("password")]
        public string Password { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; } = 1;

        [JsonProperty("time_issue")]
        public DateTime TimeIssue { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string TypeOfAccount { get; set; } = AccountType.TypeToString(AccountType.Type.User);

        [JsonProperty("user_account_status")]
        public string StatusOfAccount { get; set; } = AccountStatus.StatusToString(AccountStatus.Status.Confirmed);

        [JsonProperty("pin_set")]
        public bool PinSet { get; set; } = false;

        [JsonProperty("status_code")]
        public int StatusCode { get; set; } = 200;

        [JsonProperty("status_message")]
        public string StatusMessage { get; set; } = "";

        [JsonProperty("privilege")]
        public StaffPrivilege Privilege { get; set; } = null;

        [JsonProperty("subscription_info")]
        public SubscriptionInfo SubscriptionInfo { get; set; } = null;

        // support staff login
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("mfa_required_response")]
        public MFARequiredResponse MFARequiredResponse { get; set; } = null;

        [JsonProperty("new_password_required_response")]
        public LoginRequiredResponse NewPasswordRequiredResponse { get; set; } = null;

        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("profile_info")]
        public string ProfileInfo { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_determination_letter")]
        public bool RequireDeterminationLetter { get; set; } = false;

    }
}
