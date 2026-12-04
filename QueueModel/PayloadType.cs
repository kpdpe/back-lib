using ScanPay.Utility.Model;

namespace ScanPay.Queue.Model
{
    public class PayloadType
    {
        public enum Type
        {
            NA = -1,
            CreateAccount = 0,
            CreateOrganization = 1,
            BuyGiftCard = 2,
            BuyReloadableCard = 3,
            DeployBuild = 4,
            EmailMessage = 8,
            EnrollLoyalty = 9,
            EnrollRewards = 10,
            Message = 11,
            Paid = 12,
            PushNotification = 13,
            TableRequest = 14,
            TextMessage = 15,
            UpdateCache = 16,
            UpdateReceipt = 17,
            UpdateReceiptImage = 18,
            UploadReceiptText = 19,
            DeleteAccount = 20,
            CompleteOneTimePay = 21,
            CompletePayment = 22,
            ImportOrganization = 23,
            SchedulePay = 24,
            CreateIndividual = 25,
            CreateSponsorPoster = 26,
            UpdateEmail = 27,
            ProcessSubscription = 28,
            ProcessUpdateSubscription = 29,
            ImportDonorContact = 30,
            CompleteCreateOrganization = 31,
            ProcessGroupEmails = 32,
            ProcessTriggerEvent = 33,
            ProcessSubscriptionActivity = 34,
            ProcessSegmentedGroupCount = 35,
            CreatePoster = 36,
            CreateSchedulePayment = 37,
            RefreshPoster = 38,
            ProcessBraintreePayout = 39,
            ProcessChat = 40,
            ProcessAIRecommendation = 41,
            ProcessAIRecommendationImage = 42,
            ProcessHtmlToPdf = 43,
            ProcessTextMessages = 44,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;


            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {

                case "na": type = Type.NA; break;
                case "create_account": type = Type.CreateAccount; break;
                case "create_organization": type = Type.CreateOrganization; break;
                case "buy_gift_card": type = Type.BuyGiftCard; break;
                case "buy_reloadable_card": type = Type.BuyReloadableCard; break;
                case "deploy_build": type = Type.DeployBuild; break;
                case "email_message": type = Type.EmailMessage; break;
                case "enroll_loyalty": type = Type.EnrollLoyalty; break;
                case "enroll_rewards": type = Type.EnrollRewards; break;
                case "message": type = Type.Message; break;
                case "paid": type = Type.Paid; break;
                case "push_notification": type = Type.PushNotification; break;
                case "table_request": type = Type.TableRequest; break;
                case "text_message": type = Type.TextMessage; break;
                case "update_cache": type = Type.UpdateCache; break;
                case "update_receipt": type = Type.UpdateReceipt; break;
                case "update_receipt_image": type = Type.UpdateReceiptImage; break;
                case "upload_receipt_text": type = Type.UploadReceiptText; break;
                case "delete_account": type = Type.DeleteAccount; break;
                case "complete_one_time_pay": type = Type.CompleteOneTimePay; break;
                case "complete_payment": type = Type.CompletePayment; break;
                case "import_organization": type = Type.ImportOrganization; break;
                case "schedule_pay": type = Type.SchedulePay; break;
                case "create_individual": type = Type.CreateIndividual; break;
                case "create_sponsor_poster": type = Type.CreateSponsorPoster; break;
                case "create_poster": type = Type.CreatePoster; break;
                case "refresh_poster": type = Type.RefreshPoster; break;
                case "update_email": type = Type.UpdateEmail; break;
                case "process_subscription": type = Type.ProcessSubscription; break;
                case "process_update_subscription": type = Type.ProcessUpdateSubscription; break;
                case "import_donor_contact": type = Type.ImportDonorContact; break;
                case "complete_create_organization": type = Type.CompleteCreateOrganization; break;
                case "process_group_emails": type = Type.ProcessGroupEmails; break;
                case "process_trigger_event": type = Type.ProcessTriggerEvent; break;
                case "process_subscription_activity": type = Type.ProcessSubscriptionActivity; break;
                case "process_segmented_group_count": type = Type.ProcessSegmentedGroupCount; break;
                case "create_schedule_payment": type = Type.CreateSchedulePayment; break;
                case "process_braintree_payout": type = Type.ProcessBraintreePayout; break;
                case "process_chat": type = Type.ProcessChat; break;
                case "process_ai_recommendation": type = Type.ProcessAIRecommendation; break;
                case "process_ai_recommendation_image": type = Type.ProcessAIRecommendationImage; break;
                case "process_text_messages": type = Type.ProcessTextMessages; break;
                case "process_html_to_pdf": type = Type.ProcessHtmlToPdf; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.CreateAccount: typeString = "create_account"; break;
                case Type.CreateOrganization: typeString = "create_organization"; break;
                case Type.BuyGiftCard: typeString = "buy_gift_card"; break;
                case Type.BuyReloadableCard: typeString = "buy_reloadable_card"; break;
                case Type.DeployBuild: typeString = "deploy_build"; break;
                case Type.EmailMessage: typeString = "email_message"; break;
                case Type.EnrollLoyalty: typeString = "enroll_loyalty"; break;
                case Type.EnrollRewards: typeString = "enroll_rewards"; break;
                case Type.Message: typeString = "message"; break;
                case Type.Paid: typeString = "paid"; break;
                case Type.PushNotification: typeString = "push_notification"; break;
                case Type.TableRequest: typeString = "table_request"; break;
                case Type.TextMessage: typeString = "text_message"; break;
                case Type.UpdateCache: typeString = "update_cache"; break;
                case Type.UpdateReceipt: typeString = "update_receipt"; break;
                case Type.UpdateReceiptImage: typeString = "update_receipt_image"; break;
                case Type.UploadReceiptText: typeString = "upload_receipt_text"; break;
                case Type.DeleteAccount: typeString = "delete_account"; break;
                case Type.CompleteOneTimePay: typeString = "complete_one_time_pay"; break;
                case Type.CompletePayment: typeString = "complete_payment"; break;
                case Type.ImportOrganization: typeString = "import_organization"; break;
                case Type.SchedulePay: typeString = "schedule_pay"; break;
                case Type.CreateIndividual: typeString = "create_individual"; break;
                case Type.CreateSponsorPoster: typeString = "create_sponsor_poster"; break;
                case Type.CreatePoster: typeString = "create_poster"; break;
                case Type.RefreshPoster: typeString = "refresh_poster"; break;
                case Type.UpdateEmail: typeString = "update_email"; break;
                case Type.ProcessSubscription: typeString = "process_subscription"; break;
                case Type.ProcessUpdateSubscription: typeString = "process_update_subscription"; break;
                case Type.ImportDonorContact: typeString = "import_donor_contact"; break;
                case Type.CompleteCreateOrganization: typeString = "complete_create_organization"; break;
                case Type.ProcessGroupEmails: typeString = "process_group_emails"; break;
                case Type.ProcessTriggerEvent: typeString = "process_trigger_event"; break;
                case Type.ProcessSubscriptionActivity: typeString = "process_subscription_activity"; break;
                case Type.ProcessSegmentedGroupCount: typeString = "process_segmented_group_count"; break;
                case Type.CreateSchedulePayment: typeString = "create_schedule_payment"; break;
                case Type.ProcessBraintreePayout: typeString = "process_braintree_payout"; break;
                case Type.ProcessChat: typeString = "process_chat"; break;
                case Type.ProcessAIRecommendation: typeString = "process_ai_recommendation"; break;
                case Type.ProcessAIRecommendationImage: typeString = "process_ai_recommendation_image"; break;
                case Type.ProcessTextMessages: typeString = "process_text_messages"; break;
                case Type.ProcessHtmlToPdf: typeString = "process_html_to_pdf"; break;

                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
