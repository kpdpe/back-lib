using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Wallet.Model
{
    public class GetWalletContent
    {
        [JsonProperty("get_cash")]
        public bool GetCash { get; set; } = false;

        [JsonProperty("get_charge_cards")]
        public bool GetChargeCards { get; set; } = true;

        [JsonProperty("get_bank_accounts")]
        public bool GetBankAccounts { get; set; } = true;

        [JsonProperty("get_stable_coins")]
        public bool GetStablecoins { get; set; } = true;

        [JsonProperty("get_venmos")]
        public bool GetVenmos { get; set; } = true;

        [JsonProperty("get_paypals")]
        public bool GetPayPals { get; set; } = true;

        [JsonProperty("get_paypal_commerce_venmos")]
        public bool GetPayPalCommerceVenmos { get; set; } = true;

        [JsonProperty("get_paypal_commerce_paypals")]
        public bool GetPayPalCommercePayPals { get; set; } = true;
    }
}
