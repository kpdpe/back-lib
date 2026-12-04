using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("POS")]
    public class POSDb
    {
        [PrimaryKey]
        public string POSID { get; set; } = DefaultValue.EMPTY_STRING;

        public string POSName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Version { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Attributes { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
