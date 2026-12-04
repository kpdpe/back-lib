using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class FundingDetails
    {
        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_message")]
        public string StatusMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Settlement_id")]
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Settlement_date")]
        public DateTime SettlementDate { get; set; } = DefaultValue.MinValue();

        [JsonProperty("fund_transfer_id")]
        public string FundTransferID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("x_reference_id")]
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("x_reference_data")]
        string xReferenceData { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("funding_type")]
        public string FundingType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        [JsonProperty("reason")]
        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
