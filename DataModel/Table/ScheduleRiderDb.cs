using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ScheduleRider")]
    public class ScheduleRiderDb
    {
        [PrimaryKey]
        public string ScheduleRiderID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PickupScheduleID { get; set; } = DefaultValue.EMPTY_STRING;

        public ContactInformation ContactInfo { get; set; } = null;

        public PickupInformation PickupInfo { get; set; } = null;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
