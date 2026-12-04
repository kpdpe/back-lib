using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Raffle.Model
{
    public class UpdateRaffleDrawingRequest : LambdaRequest
    {
        // which account
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("raffle_drawing_id")]
        public string RaffleDrawingID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("raffle_prize_id")]
        public string RafflePrizeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("raffle_drawing")]
        public RaffleDrawing RaffleDrawing { get; set; } = null;
    }
}
