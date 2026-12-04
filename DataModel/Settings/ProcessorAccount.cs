using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ProcessorAccount
    {
        [JsonProperty("prod_processor_account_id")]
        public string ProdProcessorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dev_processor_account_id")]
        public string DevProcessorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prod_processor_custodial_account_id")]
        public string ProdProcessorCustodialAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dev_processor_custodial_account_id")]
        public string DevProcessorCustodialAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
