using System;
using ServiceStack.Aws.DynamoDb;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using static ScanPay.Utility.Model.ResponseStatusException;
using Amazon.Lambda.Core;

namespace ScanPay.DataModel.Model
{
    public static class DynamoTableRegistry
    {
        public static void RegisterAll(IPocoDynamo db, ILambdaContext context)
        {
            if (db == null) 
                throw ResponseStatusFactory.BadRequest($"PocoDynamo is invalid.");

            DataOperation.RegisterServiceStack(context);

            db.RegisterTable<AccountDb>();
            db.RegisterTable<ActiveClassDb>();
            db.RegisterTable<ActiveClassDb>();
            db.RegisterTable<AuctionItemBidDb>();
            db.RegisterTable<AuctionItemDb>();
            db.RegisterTable<CallToActionDb>();
            db.RegisterTable<CampaignDb>();
            db.RegisterTable<CategoryDb>();
            db.RegisterTable<ChatSessionDb>();
            db.RegisterTable<ClassDb>();
            db.RegisterTable<CommunityArtifactDb>();
            db.RegisterTable<CommunityDb>();
            db.RegisterTable<CommunityMemberDb>();
            db.RegisterTable<ContactUsDb>();
            db.RegisterTable<ConversationDb>();
            db.RegisterTable<ConversationEventDb>();
            db.RegisterTable<CriticalErrorDb>();
            db.RegisterTable<CriticalErrorOccurrenceDb>();
            db.RegisterTable<CRMActivityDb>();
            db.RegisterTable<CRMEmailAddressDb>();
            db.RegisterTable<CRMEmailDeliveryDb>();
            db.RegisterTable<CRMEmailTemplateDb>();
            db.RegisterTable<CRMSentEmailDb>();
            db.RegisterTable<CustomerDb>();
            db.RegisterTable<DataFieldDb>();
            db.RegisterTable<DesignatedBankTransactionDb>();
            db.RegisterTable<DocumentDb>();
            db.RegisterTable<DonorContactDb>();
            db.RegisterTable<DonorContactDocumentDb>();
            db.RegisterTable<DonorContactGroupDb>();
            db.RegisterTable<DonorContactNoteDb>();
            db.RegisterTable<DonorGroupContactDb>();
            db.RegisterTable<DonorPledgeDb>();
            db.RegisterTable<EmailSuppressionListDb>();
            db.RegisterTable<EventDb>();
            db.RegisterTable<ImageDb>();
            db.RegisterTable<IndividualDb>();
            db.RegisterTable<IntakeSettingsDb>();
            db.RegisterTable<JournalDb>();
            db.RegisterTable<LocationDb>();
            db.RegisterTable<MyContactDb>();
            db.RegisterTable<MyMessageDb>();
            db.RegisterTable<MySettingsDb>();
            db.RegisterTable<MySettingsDb>();
            db.RegisterTable<NumberToIDDb>();
            db.RegisterTable<OfferingDb>();
            db.RegisterTable<OrganizationCategoryDb>();
            db.RegisterTable<OrganizationDb>();
            db.RegisterTable<OrganizationStaffDb>();
            db.RegisterTable<PaymentTransactionDb>();
            db.RegisterTable<PickupDb>();
            db.RegisterTable<PledgePaymentDb>();
            db.RegisterTable<ProcessorInfoDb>();
            db.RegisterTable<PromoCodeDb>();
            db.RegisterTable<PromoCodeBenefitDb>();
            db.RegisterTable<QRCodeDb>();
            db.RegisterTable<QRCodeTypeDb>();
            db.RegisterTable<RaffleDrawingDb>();
            db.RegisterTable<RafflePrizeDb>();
            db.RegisterTable<RaffleTicketDb>();
            db.RegisterTable<RaffleTicketOrderDb>();
            db.RegisterTable<ReferralAttributionDb>();
            db.RegisterTable<ReferralBalanceDb>();
            db.RegisterTable<ReferralCodeDb>();
            db.RegisterTable<ReferralCommissionDb>();
            db.RegisterTable<ReferralProgramDb>();
            db.RegisterTable<ReferralRedemptionDb>();
            db.RegisterTable<RewardsDb>();
            db.RegisterTable<RewardsPointDb>();
            db.RegisterTable<RewardsPointJournalDb>();
            db.RegisterTable<RewardsProgramDb>();
            db.RegisterTable<ScheduleNotificationDb>();
            db.RegisterTable<SchedulePaymentDb>();
            db.RegisterTable<SchedulePaymentTransactionDb>();
            db.RegisterTable<SettlementDb>();
            db.RegisterTable<SignInDb>();
            db.RegisterTable<SignupOrderDb>();
            db.RegisterTable<SignupOrderItemDb>();
            db.RegisterTable<SpotlightItemDb>();
            db.RegisterTable<SQLCommandDb>();
            db.RegisterTable<StoreFrontDb>();
            db.RegisterTable<StoreFrontItemAttributeDb>();
            db.RegisterTable<StoreFrontItemDb>();
            db.RegisterTable<StoreFrontItemsDb>();
            db.RegisterTable<StoreFrontOrderDb>();
            db.RegisterTable<StoreFrontOrderItemDb>();
            db.RegisterTable<SubscriptionActivityDb>();
            db.RegisterTable<SubscriptionAddOnItemDb>();
            db.RegisterTable<SubscriptionDb>();
            db.RegisterTable<TaxReceiptDb>();
            db.RegisterTable<TeamDb>();
            db.RegisterTable<TeamMemberDb>();
            db.RegisterTable<TicketAttributeDb>();
            db.RegisterTable<TicketOrderDb>();
            db.RegisterTable<TicketOrderItemDb>();
            db.RegisterTable<TicketPriceCategoryDb>();
            db.RegisterTable<TicketTypeDb>();
            db.RegisterTable<TinyUrlDb>();
            db.RegisterTable<TrackingCodeDb>();
            db.RegisterTable<TransactionAmountDb>();
            db.RegisterTable<TransportationServiceDb>();
            db.RegisterTable<UpdateDb>();
            db.RegisterTable<VideoLinkDb>();
            db.RegisterTable<VideoLinkDb>();
            db.RegisterTable<WalletPaymentSourceDb>();
            db.RegisterTable<WebhookEventDb>();
            db.RegisterTable<AIRecommendationDb>();
        }
    }
}
