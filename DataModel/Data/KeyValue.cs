using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class KeyValue
    {
        [JsonProperty("key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("value")]
        public string Value { get; set; } = DefaultValue.EMPTY_STRING;

        public override bool Equals(object? obj)
        {
            if (obj is KeyValue other)
            {
                return Key == other.Key && Value == other.Value;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Key, Value);
        }

    }
}
