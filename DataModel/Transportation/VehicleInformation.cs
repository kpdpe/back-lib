using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class VehicleInformation
    {
        [JsonProperty("capacity")]
        public long Capacity { get; set; } = 0;
    }
}
