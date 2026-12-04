using Amazon.DynamoDBv2.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    [Alias("AppConfig")]
    public class AppConfigDb
    {
        [PrimaryKey]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [RangeKey]
        public string Environment { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AppSettings { get; set; } = DefaultValue.EMPTY_STRING;

        public Dictionary<string, string> EnvironmentVariables { get; set; } = new Dictionary<string, string>();
    }
}
