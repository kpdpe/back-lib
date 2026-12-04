using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Organization.Model
{
    public class OrganizationSummary
    {
        [JsonProperty("last_sign_in")]
        public DateTime LastSignIn { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("messages")]
        public List<Message> Messages { get; set; } = new List<Message>();

#if false
       [JsonProperty("rewards")]
        public List<Rewards.Model.Rewards> RewardsPoints { get; set; } = new List<Rewards.Model.Rewards>();

        [JsonProperty("loyalties")]
        public List<Loyalty.Model.Loyalty> LoyaltyDiscounts { get; set; } = new List<Loyalty.Model.Loyalty>();

        [JsonProperty("giftcards")]
        public List<GiftCard.Model.GiftCard> GiftCards { get; set; } = new List<GiftCard.Model.GiftCard>();

        [JsonProperty("my_wallet")]
        public MyWallet MyWallet { get; set; } = new MyWallet();

        [JsonProperty("my_crypto_wallet")]
        public MyCryptoWallet MyCryptoWallet { get; set; } = new MyCryptoWallet();
#endif
        [JsonProperty("daily_overview")]
        public DailyOrganizationOverview DailyOverview { get; set; } = new DailyOrganizationOverview();
    }
}
