using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Question
    {
        [JsonProperty("parameter_name")]
        public string ParameterName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("statement")]
        public string Statement { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("required")]
        public bool Required { get; set; }

        [JsonProperty("predefined_values")]
        public List<string> PredefinedValues { get; set; } = new();

        [JsonProperty("depends_on")]
        public string DependsOn { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
