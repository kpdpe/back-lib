using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class OfferingPaymentRequest : LambdaRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("offering_id")]
        public string OfferingID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_info")]
        public PaymentInfo PaymentInfo { get; set; } = null;
    }
}
