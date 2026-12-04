using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("Pickup")]
    public class PickupDb
    {
        [PrimaryKey]
        public string PickupID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // transportation service id
        public string TransportationServiceID { get; set; } = DefaultValue.EMPTY_STRING;

        // active class id
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // class name 
        public string ClassName { get; set; } = DefaultValue.EMPTY_STRING;

        // class time
        public DateTime? ClassTime { get; set; } = null;

        // contact information
        public ContactInformation? ContactInfo { get; set; } = null;

        // pickup information
        public PickupInformation? PickupInfo { get; set; } = null;

        // pickup quantity`
        public long PickupQuantity { get; set; } = 1;

        // notes
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // status state 
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        // environment
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
