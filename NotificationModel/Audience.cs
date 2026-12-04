using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Notification.Model
{
    public class Audience
    {
        public Audience()
        {
        }

        public Audience(string to)
        {
            if (FormatValue.NotEmptyValue(to))
            {
                ToList.Add(to);
            }
        }

        public Audience(List<string> toList)
        {
            ToList = toList;
        }

        // List of accountID - if ToList is empty -> Audience is EVERYONE in the user pool
        [JsonProperty("to_list")]
        public List<string> ToList { get; set; } = new List<string>();
    }
}
