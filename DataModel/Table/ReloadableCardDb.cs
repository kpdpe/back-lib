using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ReloadableCard")]
    public class ReloadableCardDb
    {
        [PrimaryKey]
        public string ReloadableCardID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string CurrencyCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
