using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class BillDetails
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_number")]
        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_date")]
        public DateTime FromDate { get; set; } = DefaultValue.MinValue();

        [JsonProperty("to_date")]
        public DateTime ToDate { get; set; } = DefaultValue.MinValue();

        [JsonProperty("due_date")]
        public DateTime DueDate { get; set; } = DefaultValue.MinValue();

        [JsonProperty("amount_due")]
        public decimal AmountDue { get; set; } = 0;

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);
    }
}
