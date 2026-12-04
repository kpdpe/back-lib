using System;
using System.Collections.Generic;
using System.Text;

using Amazon.DynamoDBv2;
using ScanPay.Utility.Model;
using ServiceStack;
using ServiceStack.Aws.DynamoDb;
using ServiceStack.DataAnnotations;


namespace ScanPay.DataModel.Model
{
    [Alias("MySettings")]
    public class MySettingsDb
    {
        [PrimaryKey]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Security { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notification { get; set; } = DefaultValue.EMPTY_STRING;

        public string Payment { get; set; } = DefaultValue.EMPTY_STRING;

        public string Privacy { get; set; } = DefaultValue.EMPTY_STRING;

        public string Friends { get; set; } = DefaultValue.EMPTY_STRING;

        public string AcceptPayment { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
