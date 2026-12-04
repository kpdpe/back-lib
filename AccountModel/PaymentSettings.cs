using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class PaymentSettings
    {
        public PaymentSettings()
        {
        }

        public static PaymentSettings Create()
        {
            return new PaymentSettings()
            {
                PreferMethod = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard)
            };
        }

        [JsonProperty("prefer_method")]
        public string PreferMethod { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
