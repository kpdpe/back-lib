using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("TransportationService")]
    public class TransportationServiceDb
    {
        [PrimaryKey]
        public string TransportationServiceID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // company
        public string Company { get; set; } = DefaultValue.EMPTY_STRING;

        // description
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // contact information
        public ContactInformation? ContactInfo { get; set; } = null;

        // driver information
        public List<Driver>? Drivers { get; set; } = null;

        // notes
        public string Notes { get; set; } = string.Empty;
        // status state 
        public string StatusState { get; set; } = string.Empty;

        // environment
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
