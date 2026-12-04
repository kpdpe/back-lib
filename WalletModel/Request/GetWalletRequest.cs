using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Wallet.Model
{
    public class GetWalletRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("get_wallet_content")]
        public GetWalletContent WalletContent { get; set; } = new GetWalletContent() 
            { GetChargeCards=true, GetBankAccounts=true, GetStablecoins=true, GetPayPals=true, GetVenmos=true, GetPayPalCommercePayPals=true, GetPayPalCommerceVenmos=true };
    }
}
