using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class JourneyClientCapabilities
    {
        [JsonProperty("journey_forms")]
        public bool JourneyForms { get; set; }

        [JsonProperty("ui_schema_version")]
        public string UISchemaVersion { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
