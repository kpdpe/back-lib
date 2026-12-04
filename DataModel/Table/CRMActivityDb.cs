using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CRMActivity")]
    public class CRMActivityDb
    {
        [PrimaryKey]
        public string CRMActivityID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public CRMAction? CRMAction { get; set; } = null;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
