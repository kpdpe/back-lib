using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class MessageTemplate
    {
        public enum Name
        {
            NA = 0,
            ThankyouDonate = 1,
            WelcomeSignUpOrganization = 2,
            WelcomeSignUpIndividual = 3,
            QRCodePoster = 4,
            CampaignDashboard = 5,
            CardExpiration = 6,
            QRCodeMessagePoster = 7,
            ThankyouDonateTip = 8,
            PaymentConfirmation = 9,
            ThankyouTaxReceipt = 10,
            ThankyouTaxReceiptTip = 11,
            UpdateCampaignStatus = 12,
            Sponsor = 13,
            DownloadSponsorPoster = 14,
            ThankyouTicketReceipt = 15,
            ThankyouTicketReceiptTip = 16,
            ThankyouShoppingReceipt = 17,
            ThankyouShoppingReceiptTip = 18,
            ThankyouTaxReceiptCoverFees = 19,
            InviteStaffMember = 20,
            Ticket = 21,
            AuctionPaymentRequest = 22,
            ThankyouRaffleReceipt = 23,
            ThankyouRaffleReceiptTip = 24,
            ThankyouAuctionReceipt = 25,
            ThankyouAuctionReceiptTip = 26,
            CRMEmailTemplate = 27,
            RaffleWinner = 28,
            OrganizationDisputeCreated = 29,
            DonorDisputeCreated = 30,
            OrganizationDisputeClosed = 31,
            DonorDisputeClosed = 32,
            ContactUs = 33,
            ThankyouPledge = 34,
            PledgeDue = 35,
            NotificationEmailTemplate = 36,
            CRMFlyerTemplate = 37,
            NotifyNSF = 38,
            RecurringGivingSignup = 39,
            GivingSignup = 40,
            ForgotUsername = 41,
            ReceiptTemplate = 42,
            ThankyouClassReceiptTip = 43,
            ThankyouClassReceipt = 44,
            Class = 45,
            InviteCommunityMemberSignup = 46,
            InviteCommunityMemberAccept = 47,
            InviteCommunityMemberAcceptMessage = 48,
            JoinCommunityRequest = 49,
            JoinCommunityRequestMessage = 50,
            InviteTeamMemberAcceptMessage = 51,
            InviteTeamMemberSignup = 52,
            TeamMemberAcceptMessage = 55,
            TeamCaptainAcceptMessage = 56,
            NewCaptainMessage = 57,
            InviteTeamCaptainMessage = 58,
            TeamCaptainAcceptConfirmation = 59,
            NotifyPaymentNSF = 60,
            DissolveTeamMessage = 61,
            PickupRequest = 62,
            NotifyPickupContact = 63,
            NotifyServiceUnconfirmPickup = 64,
            NotifyUnconfirmPickup = 65,
            ThankyouDonateAch = 66,
            ThankyouDonateAchProcessed = 67,
            OrganizationDisputeAccepted = 68,
            OrganizationDisputeContested = 69,
            DonorDisputeAccepted = 70,
            NoPaymentSource = 71,
            NoPaymentSourceReachout = 72,
            ThankyouDonateRecurring = 73
        }

        public static Name StringToName(string nameString)
        {
            Name name = Name.NA;

            switch (nameString)
            {
                case "na": name = Name.NA; break;
                case "thankyou-donate.html": name = Name.ThankyouDonate; break;
                case "thankyou-tax-receipt.html": name = Name.ThankyouTaxReceipt; break;
                case "welcome-signup-organization.html": name = Name.WelcomeSignUpOrganization; break;
                case "welcome-signup-individual.html": name = Name.WelcomeSignUpIndividual; break;
                case "qrcode-poster.html": name = Name.QRCodePoster; break;
                case "qrcode-message-poster.html": name = Name.QRCodeMessagePoster; break;
                case "campaign-dashboard.html": name = Name.CampaignDashboard; break;
                case "card-expiration.html": name = Name.CardExpiration; break;
                case "thankyou-donate-tip.html": name = Name.ThankyouDonateTip; break;
                case "thankyou-tax-receipt-tip.html": name = Name.ThankyouTaxReceiptTip; break;
                case "thankyou-tax-receipt-cover-fees.html": name = Name.ThankyouTaxReceiptCoverFees; break;
                case "payment-confirmation.html": name = Name.PaymentConfirmation; break;
                case "update-campaign-status.html": name = Name.UpdateCampaignStatus; break;
                case "download-sponsor-poster.html": name = Name.DownloadSponsorPoster; break;
                case "thankyou-shopping-receipt-tip.html": name = Name.ThankyouShoppingReceiptTip; break;
                case "thankyou-shopping-receipt.html": name = Name.ThankyouShoppingReceipt; break;
                case "thankyou-class-receipt-tip.html": name = Name.ThankyouClassReceiptTip; break;
                case "thankyou-class-receipt.html": name = Name.ThankyouClassReceipt; break;
                case "thankyou-ticket-receipt-tip.html": name = Name.ThankyouTicketReceiptTip; break;
                case "thankyou-ticket-receipt.html": name = Name.ThankyouTicketReceipt; break;
                case "thankyou-raffle-receipt-tip.html": name = Name.ThankyouRaffleReceiptTip; break;
                case "thankyou-raffle-receipt.html": name = Name.ThankyouRaffleReceipt; break;
                case "thankyou-auction-receipt-tip.html": name = Name.ThankyouAuctionReceiptTip; break;
                case "thankyou-auction-receipt.html": name = Name.ThankyouAuctionReceipt; break;
                case "invite-staff-member.html": name = Name.InviteStaffMember; break;
                case "ticket.html": name = Name.Ticket; break;
                case "admission.html": name = Name.Class; break;
                case "auction-payment-request.html": name = Name.AuctionPaymentRequest; break;
                case "crm-email-template.html": name = Name.CRMEmailTemplate; break;
                case "raffle-winner.html": name = Name.RaffleWinner; break;
                case "organization-dispute-created.html": name = Name.OrganizationDisputeCreated; break;
                case "donor-dispute-created.html": name = Name.DonorDisputeCreated; break;
                case "organization-dispute-closed.html": name = Name.OrganizationDisputeClosed; break;
                case "donor-dispute-closed.html": name = Name.DonorDisputeClosed; break;
                case "contact-us.html": name = Name.ContactUs; break;
                case "thankyou-pledge.html": name = Name.ThankyouPledge; break;
                case "pledge-due.html": name = Name.PledgeDue; break;
                case "notification-email-template.html": name = Name.NotificationEmailTemplate; break;
                case "crm-flyer-template.html": name = Name.CRMFlyerTemplate; break;
                case "notify-nsf.html": name = Name.NotifyNSF; break;
                case "recurring-giving-signup.html": name = Name.RecurringGivingSignup; break;
                case "giving-signup.html": name = Name.GivingSignup; break;
                case "forgot-username.html": name = Name.ForgotUsername; break;
                case "receipt-template.html": name = Name.ReceiptTemplate; break;
                case "invite-community-member-signup": name = Name.InviteCommunityMemberSignup; break;
                case "invite-team-member-signup": name = Name.InviteTeamMemberSignup; break;
                case "invite-community-member-accept": name = Name.InviteCommunityMemberAccept; break;
                case "invite-community-member-accept-message": name = Name.InviteCommunityMemberAcceptMessage; break;
                case "invite-team-member-accept-message": name = Name.InviteTeamMemberAcceptMessage; break;
                case "join-community-request": name = Name.JoinCommunityRequest; break;
                case "join-community-request-message": name = Name.JoinCommunityRequestMessage; break;
                case "team-member-accept-message": name = Name.TeamMemberAcceptMessage; break;
                case "team-captain-accept-message": name = Name.TeamCaptainAcceptMessage; break;
                case "new-captain-message": name = Name.NewCaptainMessage; break;
                case "invite-team-captain-message": name = Name.InviteTeamCaptainMessage; break;
                case "team-captain-accept-confirmation": name = Name.TeamCaptainAcceptConfirmation; break;
                case "notify-payment-nsf": name = Name.NotifyPaymentNSF; break;
                case "dissolve-team-message": name = Name.DissolveTeamMessage; break;
                case "pickup-request": name = Name.PickupRequest; break;
                case "notify-pickup-contact": name = Name.NotifyPickupContact; break;
                case "notify-service-unconfirm-pickup": name = Name.NotifyServiceUnconfirmPickup; break;
                case "notify-unconfirm-pickup": name = Name.NotifyUnconfirmPickup; break;
                case "thankyou-donate-ach": name = Name.ThankyouDonateAch; break;
                case "thankyou-donate-ach-processed": name = Name.ThankyouDonateAchProcessed; break;
                case "organization-dispute-accepted.html": name = Name.OrganizationDisputeAccepted; break;
                case "organization-dispute-contested.html": name = Name.OrganizationDisputeContested; break;
                case "donor-dispute-accepted.html": name = Name.DonorDisputeAccepted; break;
                case "no-payment-source": name = Name.NoPaymentSource; break;
                case "no-payment-source-reachout": name = Name.NoPaymentSourceReachout; break;
                case "thankyou-donate-recurring": name = Name.ThankyouDonateRecurring; break;
                default: name = Name.NA; break;
            }

            return name;
        }

        public static string NameToString(Name name)
        {
            string nameString = "na";

            switch (name)
            {
                case Name.NA: nameString = "na"; break;
                case Name.ThankyouDonate: nameString = "thankyou-donate.html"; break;
                case Name.ThankyouTaxReceipt: nameString = "thankyou-tax-receipt.html"; break;
                case Name.ThankyouTaxReceiptTip: nameString = "thankyou-tax-receipt-tip.html"; break;
                case Name.ThankyouTaxReceiptCoverFees: nameString = "thankyou-tax-receipt-cover-fees.html"; break;
                case Name.WelcomeSignUpOrganization: nameString = "welcome-signup-organization.html"; break;
                case Name.WelcomeSignUpIndividual: nameString = "welcome-signup-organization.html"; break;
                case Name.QRCodePoster: nameString = "qrcode-poster.html"; break;
                case Name.QRCodeMessagePoster: nameString = "qrcode-message-poster.html"; break;
                case Name.CampaignDashboard: nameString = "campaign-dashboard.html"; break;
                case Name.CardExpiration: nameString = "card-expiration.html"; break;
                case Name.ThankyouDonateTip: nameString = "thankyou-donate-tip.html"; break;
                case Name.PaymentConfirmation: nameString = "payment-confirmation.html"; break;
                case Name.UpdateCampaignStatus: nameString = "update-campaign-status.html"; break;
                case Name.DownloadSponsorPoster: nameString = "download-sponsor-poster.html"; break;
                case Name.ThankyouShoppingReceiptTip: nameString = "thankyou-shopping-receipt-tip.html"; break;
                case Name.ThankyouShoppingReceipt: nameString = "thankyou-shopping-receipt.html"; break;
                case Name.ThankyouClassReceiptTip: nameString = "thankyou-class-receipt-tip.html"; break;
                case Name.ThankyouClassReceipt: nameString = "thankyou-class-receipt.html"; break;
                case Name.ThankyouTicketReceiptTip: nameString = "thankyou-ticket-receipt-tip.html"; break;
                case Name.ThankyouTicketReceipt: nameString = "thankyou-ticket-receipt.html"; break;
                case Name.ThankyouRaffleReceiptTip: nameString = "thankyou-raffle-receipt-tip.html"; break;
                case Name.ThankyouRaffleReceipt: nameString = "thankyou-raffle-receipt.html"; break;
                case Name.ThankyouAuctionReceiptTip: nameString = "thankyou-auction-receipt-tip.html"; break;
                case Name.ThankyouAuctionReceipt: nameString = "thankyou-auction-receipt.html"; break;
                case Name.InviteStaffMember: nameString = "invite-staff-member.html"; break;
                case Name.Ticket: nameString = "ticket.html"; break;
                case Name.Class: nameString = "admission.html"; break;
                case Name.AuctionPaymentRequest: nameString = "auction-payment-request.html"; break;
                case Name.CRMEmailTemplate: nameString = "crm-email-template.html"; break;
                case Name.RaffleWinner: nameString = "raffle-winner.html"; break;
                case Name.OrganizationDisputeCreated: nameString = "organization-dispute-created.html"; break;
                case Name.DonorDisputeCreated: nameString = "donor-dispute-created.html"; break;
                case Name.OrganizationDisputeClosed: nameString = "organization-dispute-closed.html"; break;
                case Name.DonorDisputeClosed: nameString = "donor-dispute-closed.html"; break;
                case Name.ContactUs: nameString = "contact-us.html"; break;
                case Name.ThankyouPledge: nameString = "thankyou-pledge.html"; break;
                case Name.PledgeDue: nameString = "pledge-due.html"; break;
                case Name.NotificationEmailTemplate: nameString = "notification-email-template.html"; break;
                case Name.CRMFlyerTemplate: nameString = "crm-flyer-template.html"; break;
                case Name.NotifyNSF: nameString = "notify-nsf.html"; break;
                case Name.RecurringGivingSignup: nameString = "recurring-giving-signup.html"; break;
                case Name.GivingSignup: nameString = "giving-signup.html"; break;
                case Name.ForgotUsername: nameString = "forgot-username.html"; break;
                case Name.ReceiptTemplate: nameString = "receipt-template.html"; break;
                case Name.InviteCommunityMemberSignup: nameString = "invite-community-member-signup"; break;
                case Name.InviteTeamMemberSignup: nameString = "invite-team-member-signup"; break;
                case Name.InviteCommunityMemberAccept: nameString = "invite-community-member-accept"; break;
                case Name.InviteCommunityMemberAcceptMessage: nameString = "invite-community-member-accept-message"; break;
                case Name.InviteTeamMemberAcceptMessage: nameString = "invite-team-member-accept-message"; break;
                case Name.JoinCommunityRequest: nameString = "join-community-request"; break;
                case Name.JoinCommunityRequestMessage: nameString = "join-community-request-message"; break;
                case Name.TeamMemberAcceptMessage: nameString = "team-member-accept-message"; break;
                case Name.TeamCaptainAcceptMessage: nameString = "team-captain-accept-message"; break;
                case Name.NewCaptainMessage: nameString = "new-captain-message"; break;
                case Name.InviteTeamCaptainMessage: nameString = "invite-team-captain-message"; break;
                case Name.TeamCaptainAcceptConfirmation: nameString = "team-captain-accept-confirmation"; break;
                case Name.NotifyPaymentNSF: nameString = "notify-payment-nsf"; break;
                case Name.DissolveTeamMessage: nameString = "dissolve-team-message"; break;
                case Name.PickupRequest: nameString = "pickup-request"; break;
                case Name.NotifyPickupContact: nameString = "notify-pickup-contact"; break;
                case Name.NotifyServiceUnconfirmPickup: nameString = "notify-service-unconfirm-pickup"; break;
                case Name.NotifyUnconfirmPickup: nameString = "notify-unconfirm-pickup"; break;
                case Name.ThankyouDonateAch: nameString = "thankyou-donate-ach"; break;
                case Name.ThankyouDonateAchProcessed: nameString = "thankyou-donate-ach-processed"; break;
                case Name.OrganizationDisputeAccepted: nameString = "organization-dispute-accepted.html"; break;
                case Name.OrganizationDisputeContested: nameString = "organization-dispute-contested.html"; break;
                case Name.DonorDisputeAccepted: nameString = "donor-dispute-accepted.html"; break;
                case Name.NoPaymentSource: nameString = "no-payment-source"; break;
                case Name.NoPaymentSourceReachout: nameString = "no-payment-source-reachout"; break;
                case Name.ThankyouDonateRecurring: nameString = "thankyou-donate-recurring"; break;

                default: break;
            }

            return nameString;
        }
    }
}
