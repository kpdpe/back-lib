using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DonorGroupContact")]
    public class DonorGroupContactDb
    {
        [PrimaryKey]
        public string DonorGroupContactID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ContactGroupID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
