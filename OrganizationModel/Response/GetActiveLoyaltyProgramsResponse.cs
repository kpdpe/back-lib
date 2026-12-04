using Newtonsoft.Json;
using ScanPay.GiftCard.Model;
using ScanPay.Loyalty.Model;
using ScanPay.Rewards.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class GetActiveLoyaltyProgramsResponse
    {
        [JsonProperty("my_rewards")]
        public MyRewardsPoints MyMerchantRewards { get; set; } = new MyRewardsPoints();

        [JsonProperty("my_giftcards")]
        public List<MyGiftCard> MyMerchantGiftCards { get; set; } = new List<MyGiftCard>();

        [JsonProperty("my_loyalty_offers")]
        public List<MyLoyaltyOffer> MyMerchantDiscounts { get; set; } = new List<MyLoyaltyOffer>();
    }
}
