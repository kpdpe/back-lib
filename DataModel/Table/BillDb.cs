using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Bill")]
    public class BillDb
    {
        [PrimaryKey]
        public string BillID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime DueDate { get; set; } = DefaultValue.MinValue();

        public DateTime FromDate { get; set; } = DefaultValue.MinValue();

        public DateTime ToDate { get; set; } = DefaultValue.MinValue();

        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal AmountDue { get; set; } = 0;

        public string BillFilePath { get; set; } = DefaultValue.EMPTY_STRING;

        public string BillUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentType { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string Details { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
