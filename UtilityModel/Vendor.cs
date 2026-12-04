using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class Vendor
    {
        public const string API_URL = "api_url";

        protected Vendor()
        {
        }

        public Vendor(string name)
        {
            Name = name;
        }

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("settings")]
        public Hashtable Settings { get; set; } = new Hashtable();
    }
}
