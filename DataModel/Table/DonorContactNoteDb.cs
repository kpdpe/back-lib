using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DonorContactNote")]
    public class DonorContactNoteDb
    {
        [PrimaryKey]
        public string DonorContactNoteID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        public string Note { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
