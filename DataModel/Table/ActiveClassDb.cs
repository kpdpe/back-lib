using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ActiveClass")]
    public class ActiveClassDb
    {
        [PrimaryKey]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // since there could be people signing up for future class with the same class id, class id can not be the key
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // class id will be used to fetch all open classes in the future
        public DateTime? DateTime { get; set; } = null;

        // set max = available to start
        // class id will be used to fetch all open classes in the future
        public long AvailableCapacity { get; set; } = 0;

        // max capacity
        public long MaxCapacity { get; set; } = 0;

        // create date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // this is the time for notifying admin/staff when there is/are unconfirmed pickup request(s).... inherited from class
        public long TransportationNotificationOffset { get; set; } = 0;

        // status_state
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // account id of the owner of the class
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
