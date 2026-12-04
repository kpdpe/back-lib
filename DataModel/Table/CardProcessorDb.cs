using Amazon.DynamoDBv2.Model;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("CardProcessor")]
    public class CardProcessorDb
    {
        // ProcessorID = AccountID
        [PrimaryKey]
        public string ProcessorID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorName { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorCustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string CardHolderEmail { get; set; } = DefaultValue.EMPTY_STRING;

        public string CardHolderName { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
