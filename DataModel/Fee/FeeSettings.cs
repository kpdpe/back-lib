using Newtonsoft.Json;
using System.Collections;

namespace ScanPay.DataModel.Model
{
    public class FeeSettings
    {
        protected FeeSettings()
        { 
        }

        public FeeSettings(string accountType)
        {
            if ((AccountType.StringToType(accountType) == AccountType.Type.Organization) || 
                (AccountType.StringToType(accountType) == AccountType.Type.Company))
            {
                // organization -- default fee structures here.
#if false
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.Ach), new FeeStructure() { PerTransactionPercent = 5.0M, PerTransactionAmount = .25M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.DebitCard), new FeeStructure() { PerTransactionPercent = 5.0M, PerTransactionAmount = .25M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard), new FeeStructure() { PerTransactionPercent = 5.0M, PerTransactionAmount = .25M });
                FeeStructures.Add($"{PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard)}-{CardBrand.BrandToString(CardBrand.Brand.Amex)}", new FeeStructure() { PerTransactionPercent = 6.0M, PerTransactionAmount = .25M });
                FeeStructures.Add(BusinessType.TypeToString(BusinessType.Type.NonprofitStore), new FeeStructure() { PerTransactionPercent = 5.0M, PerTransactionAmount = .25M });
                FeeStructures.Add(BusinessType.TypeToString(BusinessType.Type.EventTicket), new FeeStructure() { PerTransactionPercent = 5.0M, PerTransactionAmount = .25M });
#endif
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.Ach), new FeeStructure() { PerTransactionPercent = 0.8M, PerTransactionAmount = .30M, PerTransactionMarkupPercent = 2M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.DebitCard), new FeeStructure() { PerTransactionPercent = 2.2M, PerTransactionAmount = .30M, PerTransactionMarkupPercent = 2M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard), new FeeStructure() { PerTransactionPercent = 2.2M, PerTransactionAmount = .30M, PerTransactionMarkupPercent = 2M });
                FeeStructures.Add($"{PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard)}-{CardBrand.BrandToString(CardBrand.Brand.Amex)}", new FeeStructure() { PerTransactionPercent = 3.2M, PerTransactionAmount = .30M, PerTransactionMarkupPercent = 2M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.CannabisCard), new FeeStructure());
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.Cash), new FeeStructure());
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.Crypto), new FeeStructure());
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.GiftCard), new FeeStructure());
            }
            else
            {
                // individual -- default fee structures here.
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.Ach), new FeeStructure() { PerTransactionPercent = 5.0M, PerTransactionAmount = .25M, PerTransactionMarkupPercent = 1.0M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.DebitCard), new FeeStructure(){ PerTransactionPercent = 5.0M, PerTransactionAmount = .25M, PerTransactionMarkupPercent = 1.0M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard), new FeeStructure() { PerTransactionPercent = 5.0M, PerTransactionAmount = .25M, PerTransactionMarkupPercent = 1.0M });
                FeeStructures.Add($"{PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard)}-{CardBrand.BrandToString(CardBrand.Brand.Amex)}", new FeeStructure() { PerTransactionPercent = 6.0M, PerTransactionAmount = .25M, PerTransactionMarkupPercent = 1.0M });
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.Cash), new FeeStructure());
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.Crypto), new FeeStructure());
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.GiftCard), new FeeStructure());
                FeeStructures.Add(PaymentMethods.MethodToString(PaymentMethods.Method.CannabisCard), new FeeStructure());
                FeeStructures.Add(SubscriptionType.TypeToString(SubscriptionType.Type.Free), new FeeStructure());
            }
        }

#if false
        [JsonProperty("fee_payer")]
        public string FeePayer { get; set; } = FeePayerType.TypeToString(FeePayerType.Type.Organization);
#endif

        [JsonProperty("fee_structures")]
        public Hashtable FeeStructures { get; set; } = new Hashtable();
    }
}
