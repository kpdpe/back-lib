using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Layouts
    {
        [JsonProperty("page")]
        public List<string> PageLayouts { get; set; } = new List<string>();

        [JsonProperty("content")]
        public List<string> ContentLayouts { get; set; } = new List<string>();

        [JsonProperty("footer")]
        public List<string> FooterLayouts { get; set; } = new List<string>();

        [JsonProperty("contact")]
        public List<string> ContactLayouts { get; set; } = new List<string>();
    }
}
