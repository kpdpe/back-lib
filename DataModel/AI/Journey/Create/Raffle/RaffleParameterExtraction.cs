using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RaffleParameterExtraction
    {
        [JsonProperty("raffle_prize")]
        public string RafflePrize { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("raffle_prize_value")]
        public decimal? RafflePrizeValue { get; set; }

        [JsonProperty("raffle_prizes")]
        public List<RafflePrizeDraft> RafflePrizes { get; set; } = new();

        [JsonProperty("goal_amount")]
        public decimal? GoalAmount { get; set; }

        [JsonProperty("drawing_date")]
        public string DrawingDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_price")]
        public decimal? TicketPrice { get; set; }

        [JsonProperty("ticket_package")]
        public string TicketPackage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new();

        [JsonProperty("raffle_audience")]
        public List<string> RaffleAudience { get; set; } = new();
    }
}
