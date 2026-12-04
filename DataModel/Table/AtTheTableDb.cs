using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("AtTheTable")]
    public class AtTheTableDb
    {
        [PrimaryKey]
        public string AtTheTableID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TableName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public int Seatings { get; set; } = 1;

        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeS3Path { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
