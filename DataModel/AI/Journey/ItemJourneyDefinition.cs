namespace ScanPay.DataModel.Model
{
    public class ItemJourneyDefinition
    {
        public string JourneyType { get; set; } = string.Empty;

        public string ParentJourneyType { get; set; } = string.Empty;

        public string ItemParameterName { get; set; } = string.Empty;

        public string ItemLabel { get; set; } = string.Empty;

        public string ParentLabel { get; set; } = string.Empty;

        public string DraftStage { get; set; } = string.Empty;

        public string PublishStage { get; set; } = string.Empty;

        public static ItemJourneyDefinition ForJourneyType(
            string journeyType)
        {
            return journeyType switch
            {
                global::ScanPay.DataModel.Model.JourneyType.CreateAuctionItem =>
                    new ItemJourneyDefinition
                    {
                        JourneyType = global::ScanPay.DataModel.Model.JourneyType.CreateAuctionItem,
                        ParentJourneyType = global::ScanPay.DataModel.Model.JourneyType.CreateAuction,
                        ItemParameterName = JourneyParameter.AuctionItems,
                        ItemLabel = "auction item",
                        ParentLabel = "auction",
                        DraftStage = JourneyStage.AuctionItemDraftReview,
                        PublishStage = JourneyStage.PublishAuctionItem
                    },

                global::ScanPay.DataModel.Model.JourneyType.CreateRafflePrize =>
                    new ItemJourneyDefinition
                    {
                        JourneyType = global::ScanPay.DataModel.Model.JourneyType.CreateRafflePrize,
                        ParentJourneyType = global::ScanPay.DataModel.Model.JourneyType.CreateRaffle,
                        ItemParameterName = JourneyParameter.RafflePrizes,
                        ItemLabel = "raffle prize",
                        ParentLabel = "raffle",
                        DraftStage = JourneyStage.RafflePrizeDraftReview,
                        PublishStage = JourneyStage.PublishRafflePrize
                    },

                global::ScanPay.DataModel.Model.JourneyType.CreateStoreProduct =>
                    new ItemJourneyDefinition
                    {
                        JourneyType = global::ScanPay.DataModel.Model.JourneyType.CreateStoreProduct,
                        ParentJourneyType = global::ScanPay.DataModel.Model.JourneyType.CreateStore,
                        ItemParameterName = JourneyParameter.ProductOptions,
                        ItemLabel = "store product",
                        ParentLabel = "store",
                        DraftStage = JourneyStage.StoreProductDraftReview,
                        PublishStage = JourneyStage.PublishStoreProduct
                    },

                _ =>
                    new ItemJourneyDefinition
                    {
                        JourneyType = journeyType
                    }
            };
        }
    }
}
