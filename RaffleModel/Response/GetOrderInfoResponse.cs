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
    public class GetOrderInfoResponse : LambdaResponse
    {
        [JsonProperty("owner")]
        public string Owner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_email")]
        public string OwnerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("small_logo_path")]
        public string SmallLogoPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intake_rules")]
        public IntakeRules IntakeRules { get; set; } = null;

        [JsonProperty("order")]
        public RaffleTicketOrder Order { get; set; } = null;
    }
}
