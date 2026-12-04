using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SpotlightInfo
    {
        [JsonProperty("headlines")]
        public List<SpotlightItem> Headlines = new List<SpotlightItem>();

        [JsonProperty("causes")]
        public List<SpotlightItem> Causes = new List<SpotlightItem>();

        [JsonProperty("organizations")]
        public List<SpotlightItem> Organizations = new List<SpotlightItem>();
    }
}
