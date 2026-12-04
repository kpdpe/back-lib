using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class FundSourceSetting
    {
        public FundSourceSetting(int id, string title, string group, string description, bool set)
        {
            ID = id;
            Title = title;
            Group = group;
            Description = description;
            Set = set;
        }

        [JsonProperty("id")]
        public int ID { get; set; } = 0;

        [JsonProperty("group")]
        public string Group { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("accept")]
        public bool Set { get; set; } = false;
    }

    public class FundSourceSettings
    {

        public static Predicate<FundSourceSetting> ByID(int id)
        {
            return delegate (FundSourceSetting setting)
            {
                return setting.ID == id;
            };
        }

        protected FundSourceSetting? Find(int id)
        {
            return Settings.Find(ByID(id));
        }

        public bool AcceptCash()
        {
            return Find((int)PaymentMethods.Method.Cash)?.Set ?? false;
        }


        public bool AcceptChargeCard()
        {
            return Find((int)PaymentMethods.Method.ChargeCard)?.Set ?? false;
        }

        public bool AcceptBank()
        {
            return Find((int)PaymentMethods.Method.Ach)?.Set ?? false;
        }

        public bool AcceptCryptoCurrency()
        {
            return Find((int)PaymentMethods.Method.Crypto)?.Set ?? false;
        }

        public bool AcceptDebitCard()
        {
            return Find((int)PaymentMethods.Method.DebitCard)?.Set ?? false;
        }

        public bool AcceptCannabisCard()
        {
            return Find((int)PaymentMethods.Method.CannabisCard)?.Set ?? false;
        }

        [JsonProperty("settings")]
        public List<FundSourceSetting> Settings { get; set; } = new List<FundSourceSetting>();
    }
}
