using Newtonsoft.Json;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    // A field-only update must not reset the channel's other settings.
    public class DataFieldChange
    {
        [JsonProperty("action")]
        public string Action { get; set; } = "";
        [JsonProperty("datafield")]
        public DataField? Field { get; set; }
        [JsonProperty("datafields")]
        public List<DataField>? Fields { get; set; }
        [JsonProperty("datafield_id")]
        public string FieldID { get; set; } = "";
    }
}
