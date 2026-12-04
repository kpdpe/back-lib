using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Receipt")]
    public class ReceiptDb
    {
        [PrimaryKey]
        public string ReceiptID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime PaidDate { get; set; } = DefaultValue.UtcNow();

        public string Info { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImageFile { get; set; } = DefaultValue.EMPTY_STRING;

        public string DataFile { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentType { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState{ get; set; } = DefaultValue.EMPTY_STRING;

        public string TableName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Details { get; set; } = DefaultValue.EMPTY_STRING;

        public string S3Path { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeS3Path { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
