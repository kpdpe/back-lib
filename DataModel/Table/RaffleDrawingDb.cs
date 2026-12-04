using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("RaffleDrawing")]
    public class RaffleDrawingDb
    {
        [PrimaryKey]
        public string RaffleDrawingID { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime DrawingDateTime { get; set; } = DefaultValue.UtcNow();

        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        public string EventName { get; set; } = DefaultValue.EMPTY_STRING;

        public string RaffleTicketID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TicketNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string RafflePrizeID { get; set; } = DefaultValue.EMPTY_STRING;
        
        public string PrizeName { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Unclaim);

        public ContactInfo? WinnerContactInfo { get; set; } = null;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
