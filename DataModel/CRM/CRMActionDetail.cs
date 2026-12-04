using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CRMActionDetail
    {
        // who triggered it
        [JsonProperty("by_account_id")]
        public string ByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // time of execution
        [JsonProperty("execution_datetime")]
        public DateTime ExecutionDateTime { get; set; } = DefaultValue.UtcNow();

    }

    public class CRMImportContact: CRMActionDetail
    {
        [JsonProperty("contacts_imported")]
        public long ContactsImported { get; set; } = 0;
    }
}
