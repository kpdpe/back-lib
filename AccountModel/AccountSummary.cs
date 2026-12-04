using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Wallet.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Account.Model
{
    public class AccountSummary
    {
        [JsonProperty("last_sign_in")]
        public DateTime LastSignIn { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("messages")]
        public List<Message> Messages { get; set; } = new List<Message>();

        [JsonProperty("fund_requests")]
        public List<FundRequest> FundRequests { get; set; } = new List<FundRequest>();

        [JsonProperty("receipt_requests")]
        public List<DataModel.Model.ReceiptRequest> ReceiptRequests { get; set; } = new List<DataModel.Model.ReceiptRequest>();

        [JsonProperty("my_wallet")]
        public MyWallet MyWallet { get; set; } = new MyWallet();

#if false
        [JsonProperty("my_rewards_points")]
        public List<MyRewardsPoints> MyRewardsPoints { get; set; } = new List<MyRewardsPoints>();

        [JsonProperty("my_loyalty_offers")]
        public List<MyLoyaltyOffer> MyLoyaltyOffers { get; set; } = new List<MyLoyaltyOffer>();

        [JsonProperty("my_giftcards")]
        public List<MyGiftCard> MyGiftCards { get; set; } = new List<MyGiftCard>();

        [JsonProperty("my_reloadable_cards")]
        public List<MyReloadableCard> MyReloadableCards { get; set; } = new List<MyReloadableCard>();

        [JsonProperty("my_crypto_wallet")]
        public MyCryptoWallet MyCryptoWallet { get; set; } = new MyCryptoWallet();
#endif
    }
}
