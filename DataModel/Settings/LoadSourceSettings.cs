using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class LoadSourceSetting: FundSourceSetting
    {
        public LoadSourceSetting(int id, string title, string group, string description, bool set)
            : base(id, title, group, description, set)
        {
            ID = id;
            Title = title;
            Group = group;
            Description = description;
            Set = set;
        }
    }

    public class LoadSourceSettings: FundSourceSettings
    {
        public static LoadSourceSettings Create()
        {
            return new LoadSourceSettings()
            {
                Settings = new List<FundSourceSetting>()
                {
                    new FundSourceSetting((int)PaymentMethods.Method.Cash, "Cash", "Load", "Load from cash", true),
                    new FundSourceSetting((int)PaymentMethods.Method.DebitCard, "Debit Card", "Load", "Load from debit card", true),
                    new FundSourceSetting((int)PaymentMethods.Method.ChargeCard, "Charge Card", "Load", "Load from charge card", true),
                    new FundSourceSetting((int)PaymentMethods.Method.Crypto, "Crypto Currency", "Load", "Load from crypto currency", true),
                    new FundSourceSetting((int)PaymentMethods.Method.Ach, "Bank Account", "Load", "Load from bank account", true)
                }
            };
        }
    }
}
