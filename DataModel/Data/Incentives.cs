using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Incentives
    {
        [JsonProperty("credit_amount")]
        public decimal CreditAmount { get; set; } = 0;
    }
}
