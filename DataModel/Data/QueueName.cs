using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class QueueName
    {
        public enum Name
        {
            NA=-1,
            BuyGiftCard=0,
            BuyReloadableCard=1,
            Donate=2,
            EnrollLoyalty=3,
            EnrollRewards=4,
            Gave=5,
            Message=6,
            PaidBill=7,
            PaidOnlineRetail=8,
            PaidReceipt=9,
            PushNotification=10,
            SendEmail=11,
            TableRequest=12,
            TextMessage=13,
            UpdateReceipt=14,
            UploadReceiptImage=15,
            UploadReceiptText=16,
            UpdateCacheData=17,
            Processing=18,
            ProcessAccount=19,
            ProcessPayment=20,
            ProcessNotification = 21,
            ProcessCRM = 22,
            ProcessChat = 23,
            ProcessAIRecommendation=24,
            ProcessAIRecommendationImage=25,
            ProcessHtmltoPdf = 26
        }

        public static Name StringToName(string queueString)
        {
            Name name = Name.NA;

            string lowerCase = queueString.ToLower().Trim();
            switch (lowerCase)
            {
                case "NA": name = Name.NA; break;
                case "BuyGiftCardHandling": name = Name.BuyGiftCard; break;
                case "BuyReloadableCardHandling": name = Name.BuyReloadableCard; break;
                case "DonateHandling": name = Name.Donate; break;
                case "EnrollLoyaltyHandling": name = Name.EnrollLoyalty; break;
                case "EnrollRewardsHandling": name = Name.EnrollRewards; break;
                case "GaveHandling": name = Name.Gave; break;
                case "MessageHandling": name = Name.Message; break;
                case "PaidBillHandling": name = Name.PaidBill; break;
                case "PaidOnlineRetailHandling": name = Name.PaidOnlineRetail; break;
                case "PaidReceiptHandling": name = Name.PaidReceipt; break;
                case "PushNotificationHandling": name = Name.PushNotification; break;
                case "SendEmailHandling": name = Name.SendEmail; break;
                case "TableRequestHandling": name = Name.TableRequest; break;
                case "TextMessageHandling": name = Name.TextMessage; break;
                case "UpdateReceiptHandling": name = Name.UpdateReceipt; break;
                case "UploadReceiptImageHandling": name = Name.UploadReceiptImage; break;
                case "UploadReceiptTextHandling": name = Name.UploadReceiptText; break;
                case "UpdateCacheDataHandling": name = Name.UpdateCacheData; break;
                case "Processing": name = Name.Processing; break;
                case "ProcessAccount": name = Name.ProcessAccount; break;
                case "ProcessPayment": name = Name.ProcessPayment; break;
                case "ProcessNotification": name = Name.ProcessNotification; break;
                case "ProcessCRM": name = Name.ProcessCRM; break;
                case "ProcessChat.fifo": name = Name.ProcessChat; break;
                case "ProcessAIRecommendation.fifo": name = Name.ProcessAIRecommendation; break;
                case "ProcessAIRecommendationImage.fifo": name = Name.ProcessAIRecommendationImage; break;
                case "ProcessHtmltoPdf": name = Name.ProcessHtmltoPdf; break;
                default: name = Name.NA; break;
            }

            return name;
        }

        public static string NameToString(Name name)
        {
            string nameString = "NA";

            switch (name)
            {
                case Name.NA: nameString = "NA"; break;
                case Name.BuyGiftCard: nameString = "BuyGiftCardHandling"; break;
                case Name.BuyReloadableCard: nameString = "BuyReloadableCardHandling"; break;
                case Name.Donate: nameString = "DonateHandling"; break;
                case Name.EnrollLoyalty: nameString = "EnrollLoyaltyHandling"; break;
                case Name.EnrollRewards: nameString = "EnrollRewardsHandling"; break;
                case Name.Gave: nameString = "GaveHandling"; break;
                case Name.Message: nameString = "MessageHandling"; break;
                case Name.PaidBill: nameString = "PaidBillHandling"; break;
                case Name.PaidOnlineRetail: nameString = "PaidOnlineRetailHandling"; break;
                case Name.PaidReceipt: nameString = "PaidReceiptHandling"; break;
                case Name.PushNotification: nameString = "PushNotificationHandling"; break;
                case Name.SendEmail: nameString = "SendEmailHandling"; break;
                case Name.TableRequest: nameString = "TableRequestHandling"; break;
                case Name.TextMessage: nameString = "TextMessageHandling"; break;
                case Name.UpdateReceipt: nameString = "UpdateReceiptHandling"; break;
                case Name.UploadReceiptImage: nameString = "UploadReceiptImageHandling"; break;
                case Name.UploadReceiptText: nameString = "UploadReceiptTextHandling"; break;
                case Name.Processing: nameString = "Processing"; break;
                case Name.ProcessAccount: nameString = "ProcessAccount"; break;
                case Name.ProcessPayment: nameString = "ProcessPayment"; break;
                case Name.ProcessNotification: nameString = "ProcessNotification"; break;
                case Name.ProcessCRM: nameString = "ProcessCRM"; break;
                case Name.ProcessChat: nameString = "ProcessChat.fifo"; break;
                case Name.ProcessAIRecommendation: nameString = "ProcessAIRecommendation.fifo"; break;
                case Name.ProcessAIRecommendationImage: nameString = "ProcessAIRecommendationImage.fifo"; break;
                case Name.ProcessHtmltoPdf: nameString = "ProcessHtmltoPdf"; break;
                default: name = Name.NA; break;
            }

            return nameString;
        }
    }
}
