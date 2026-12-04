using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class FooterColumn
    {
        [JsonProperty("header")]
        public string Header { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("items")]
        public List<FooterItem> Items { get; set; } = new List<FooterItem>();
    }
}
