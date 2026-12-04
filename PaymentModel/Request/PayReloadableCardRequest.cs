using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class PayReloadableCardRequest : PaymentInfo
    {
        [JsonProperty("reloadable_card_id")]
        public string ReloadableCardID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
