using ScanPay.DataModel.Model;
using System.Collections.Generic;

namespace ScanPay.Account.Model
{
    public class AcceptPaymentSettings: FundSourceSettings
    {
        public AcceptPaymentSettings()
            : base()
        {
        }

        public static AcceptPaymentSettings Create()
        {
            return new AcceptPaymentSettings()
            {
                Settings = new List<FundSourceSetting>()
                {
#if false
                    new FundSourceSetting((int)PaymentMethods.Method.Cash, "Cash", "Payments", "Accept cash payment", true),
                    new FundSourceSetting((int)PaymentMethods.Method.ChargeCard, "Charge Card", "Payments", "Accept debit/credit card", true),
                    new FundSourceSetting((int)PaymentMethods.Method.Ach, "Bank Account", "Payments", "Accept bank account", false),
                    new FundSourceSetting((int)PaymentMethods.Method.CannabisCard, "Cannabis Card", "Payments", "Accept cannabis card", false),
                    new FundSourceSetting((int)PaymentMethods.Method.DebitCard, "Debit Card", "Payments", "Accept debit card", false),
                    new FundSourceSetting((int)PaymentMethods.Method.Crypto, "Crypto Currency", "Payments", "Accept crypto currency", false)
#endif
                }
            };
        }
    }
}
