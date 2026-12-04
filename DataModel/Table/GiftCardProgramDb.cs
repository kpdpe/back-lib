using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("GiftCardProgram")]
    public class GiftCardProgramDb
    {
        [PrimaryKey]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Price { get; set; } = 0;

        public decimal Value { get; set; } = 0;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}