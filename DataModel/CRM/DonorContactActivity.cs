using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonorContactActivity
    {
        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_gift_amount")]
        public decimal LastGiftAmount { get; set; } = 0;

        [JsonProperty("last_gift_date")]
        public DateTime? LastGiftDate { get; set; } = null;

    }
}
