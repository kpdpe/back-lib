using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ActiveClass
    {
        [JsonProperty("active_class_id")]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // since there could be people signing up for future class with the same class id, class id can not be the key
        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // class id will be used to fetch all open classes in the future
        [JsonProperty("class_date_time")]
        public DateTime? DateTime { get; set; } = null;

        // class id will be used to fetch all open classes in the future
        [JsonProperty("available_capacity")]
        public long AvailableCapacity { get; set; } = 0;

        // max capacity
        [JsonProperty("max_capacity")]
        public long MaxCapacity { get; set; } = 0;

        // this is the time for notifying admin/staff when there is/are unconfirmed pickup request(s).... inherited from class
        // each active class will have its own notification time
        [JsonProperty("transportation_notification_offset")]
        public long TransportationNotificationOffset { get; set; } = 0;

        // status_state
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
