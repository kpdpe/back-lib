using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CallToAction")]
    public class CallToActionDb
    {
        [PrimaryKey]
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string ActionLabel { get; set; } = DefaultValue.EMPTY_STRING;

        public string ActionUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public bool Trackable { get; set; } = false;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
