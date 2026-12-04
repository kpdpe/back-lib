using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TransportationServiceInfo
    {
        [JsonProperty("transportation_services")]
        public List<TransportationService>? TransportationServices { get; set; } = null;

        [JsonProperty("require_data_fields")]
        public List<DataField>? DataFields { get; set; } = null;
    }
}
