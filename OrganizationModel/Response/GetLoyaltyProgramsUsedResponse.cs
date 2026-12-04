using Newtonsoft.Json;
using ScanPay.GiftCard.Model;
using ScanPay.Loyalty.Model;
using ScanPay.Rewards.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class GetLoyaltyProgramsUsedResponse
    {
        [JsonProperty("rewards_entry")]
        public RewardsJournalEntry RewardsUsed { get; set; } = new RewardsJournalEntry();

        [JsonProperty("loyalty_entry")]
        public LoyaltyJournalEntry LoyaltyUsed { get; set; } = new LoyaltyJournalEntry();

        [JsonProperty("giftcard_entry")]
        public GiftCardJournalEntry GiftCardUsed { get; set; } = new GiftCardJournalEntry();
    }
}
