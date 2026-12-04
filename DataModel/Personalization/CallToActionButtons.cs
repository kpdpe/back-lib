using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CallToActionButtons
    {
        [JsonProperty("give_now")]
        public bool GiveNow { get; set; } = true;

        [JsonProperty("recurring_donation")]
        public bool RecurringDonation { get; set; } = true;

        [JsonProperty("pledge_future_donation")]
        public bool PledgeFutureDonation { get; set; } = false;

        [JsonProperty("sponsor")]
        public bool Sponsor { get; set; } = false;
    }
}
