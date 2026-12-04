using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BankActivity
    {
        // date of the transaction
        [JsonProperty("post_date")]
        public DateTime PostDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tranaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transfer_type")]
        public string TransferType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("year")]
        public string Year { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("year_month")]
        public string YearMonth { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
