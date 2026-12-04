using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class DailyTransactionsData
    {
        [JsonProperty("transaction_date")]
        public DateTime TransactionDate{ get; set; } = DateTime.MinValue;

        [JsonProperty("transactions_amount")]
        public decimal TransactionsAmount { get; set; } = 0;
    }

    public class MonthlyTransactionsData
    {
        [JsonProperty("transaction_month_year")]
        public DateTime TransactionMonthYear { get; set; } = DateTime.MinValue;

        [JsonProperty("daily_transactions")]
        public List<DailyTransactionsData> DailyTransactions { get; set; } = new List<DailyTransactionsData>();
    }
}
