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
    [Alias("MyContact")]
    public class MyContactDb
    {
        [PrimaryKey]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImagePath { get; set; } = DefaultValue.EMPTY_STRING;

        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string ContactAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
