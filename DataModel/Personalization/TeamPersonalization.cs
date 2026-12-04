using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TeamPersonalization
    {
        [JsonProperty("call_to_action_buttons")]
        public CallToActionButtons CallToActionButtons { get; set; } = new CallToActionButtons() { GiveNow = true, PledgeFutureDonation = false, RecurringDonation = false, Sponsor = false};
    }
}
