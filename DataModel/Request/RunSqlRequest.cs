using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RunSqlRequest
    {
        [JsonProperty("command_id")]
        public string CommandID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_values")]
        public Hashtable TokenValues = new Hashtable();
    }
}
