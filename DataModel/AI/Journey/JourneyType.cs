namespace ScanPay.DataModel.Model
{
    public static class JourneyType
    {
        public const string HelpMeRaiseMoney =
            "help_me_raise_money";

        public const string CreateCampaign =
            "create_campaign";

        public const string CreateEvent =
            "create_event";

        public const string CreateRaffle =
            "create_raffle";

        public const string CreateRafflePrize =
            "create_raffle_prize";

        public const string CreateAuction =
            "create_auction";

        public const string CreateAuctionItem =
            "create_auction_item";

        public const string ThankDonors =
            "thank_donors";

        public const string Reporting =
            "reporting";

        public const string PlatformGuidance =
            "platform_guidance";

        public const string CreateWorkshop =
            "create_workshop";

        public const string CreateStore =
            "create_store";

        public const string CreateStoreProduct =
            "create_store_product";

        public const string CampaignChannel 
            = "campaign_channel";
        
        public const string CampaignOutreach 
            = "campaign_outreach";

        public const string EventChannel
            = "event_channel";

        public const string EventOutreach
            = "event_outreach";

        public const string RaffleChannel
            = "raffle_channel";

        public const string RaffleOutreach
            = "raffle_outreach";

        public const string AuctionChannel
            = "auction_channel";

        public const string AuctionOutreach
            = "auction_outreach";

        public const string WorkshopChannel
            = "workshop_channel";

        public const string WorkshopOutreach
            = "workshop_outreach";

        public const string StoreChannel
            = "store_channel";

        public const string StoreOutreach
            = "store_outreach";

        public const string ChannelOutreach =
            "channel_outreach";

        public static bool IsChannelJourney(string journeyType)
        {
            return (journeyType == CampaignChannel) ||
                (journeyType == EventChannel) ||
                (journeyType == RaffleChannel) ||
                (journeyType == AuctionChannel) ||
                (journeyType == WorkshopChannel) ||
                (journeyType == StoreChannel);
        }

        public static bool IsOutreachJourney(string journeyType)
        {
            return (journeyType == CampaignOutreach) ||
                (journeyType == EventOutreach) ||
                (journeyType == RaffleOutreach) ||
                (journeyType == AuctionOutreach) ||
                (journeyType == WorkshopOutreach) ||
                (journeyType == StoreOutreach);
        }

        public static bool IsItemJourney(string journeyType)
        {
            return (journeyType == CreateAuctionItem) ||
                (journeyType == CreateRafflePrize) ||
                (journeyType == CreateStoreProduct);
        }
    }
}
