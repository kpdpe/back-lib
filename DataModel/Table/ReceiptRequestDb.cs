using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ReceiptRequest")]
    public class ReceiptRequestDb
    {
        [PrimaryKey]
        public string ReceiptRequestID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TableName { get; set; } = DefaultValue.EMPTY_STRING;

        public string ReceiptID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
