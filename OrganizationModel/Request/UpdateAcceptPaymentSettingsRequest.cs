using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class UpdateAcceptPaymentSettingsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("accept_payment_settings")]
        public AcceptPaymentSettings AcceptPaymentSettings { get; set; } = new AcceptPaymentSettings();
    }
}
