using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TransactionType
    {
        public enum Type
        {
            NA=-1,
            All=0,
            Receipt=1,
            Donate=2,
            Offering=3,
            Bill=4,
            CannabisCard=5,
            Send=6,
            Request=7,
            TransferIn=8,
            TransferOut=9,
            CashIn=10,
            CashOut=11,
            OnlineRetail=12,
            GiftCard=13,
            ReloadableCard=14,
            LoadReloadableCard=15,
            FundSettlement=16,
            Chargeback=17,
            RewardsCard=18,
            CashCard=19,
            RewardsPoints=20,
            Discount=21,
            Campaign=22,
            SendCrypto=23,
            ReceiveCrypto=24,
            Deposit=25,
            Withdraw=26,
            DebitCardDeposit=27,
            DebitCardWithdraw=28,
            ACHDeposit=29,
            ACHWithdraw=30,
            SendCash=31,
            BuyCrypto=32,
            SellCrypto=33,
            Cart = 34,
            Store = 35, 
            Ticket = 36,
            ExternalContribution = 37,
            Subscription = 38,
            SubscriptionAdjustment = 39,
            Raffle = 40,
            Auction = 41,
            Pledge = 42,
            Dispute = 43,
            NSF = 44,
            ReferralFee = 45,
            ReferralDiscount = 46,
            PromoDiscount = 47,
            Payout = 48,
            Event = 49,
            Class = 50,
            AchReturn = 51,
            Withhold = 52, 
            Topup = 53, 
            WriteOff = 54,
            ReceivableDue = 55,
            SubscriptionAddOn = 56,
            Refund = 57,
            ReferralCommission = 58,
            Political = 59,
            SponsorshipPackage = 60,
        }

        public static Type StringToType(string type)
        {
            Type transactionType = Type.NA;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "all": transactionType = Type.All; break;
                case "receipt": transactionType = Type.Receipt; break;
                case "donate": transactionType = Type.Donate; break;
                case "offering": transactionType = Type.Offering; break;
                case "bill": transactionType = Type.Bill; break;
                case "cannabis_card": transactionType = Type.CannabisCard; break;
                case "send": transactionType = Type.Send; break;
                case "request": transactionType = Type.Request; break;
                case "transfer_in": transactionType = Type.TransferIn; break;
                case "transfer_out": transactionType = Type.TransferOut; break;
                case "cash_in": transactionType = Type.CashIn; break;
                case "cash_out": transactionType = Type.CashOut; break;
                case "online_retail": transactionType = Type.OnlineRetail; break;
                case "gift_card": transactionType = Type.GiftCard; break;
                case "reloadable_card": transactionType = Type.ReloadableCard; break;
                case "load_card": transactionType = Type.LoadReloadableCard; break;
                case "fund_settlement": transactionType = Type.FundSettlement; break;
                case "chargeback": transactionType = Type.Chargeback; break;
                case "rewards_card": transactionType = Type.RewardsCard; break;
                case "cash_card": transactionType = Type.CashCard; break;
                case "rewards_points": transactionType = Type.RewardsPoints; break;
                case "discount": transactionType = Type.Discount; break;
                case "campaign": transactionType = Type.Campaign; break;
                case "send_crypto": transactionType = Type.SendCrypto; break;
                case "receive_crypto": transactionType = Type.ReceiveCrypto; break;
                case "deposit": transactionType = Type.Deposit; break;
                case "withdraw": transactionType = Type.Withdraw; break;
                case "debit_card_deposit": transactionType = Type.DebitCardDeposit; break;
                case "debit_card_withdraw": transactionType = Type.DebitCardWithdraw; break;
                case "ach_deposit": transactionType = Type.ACHDeposit; break;
                case "ach_withdraw": transactionType = Type.ACHWithdraw; break;
                case "send_cash": transactionType = Type.SendCash; break;
                case "buy_crypto": transactionType = Type.BuyCrypto; break;
                case "sell_crypto": transactionType = Type.SellCrypto; break;
                case "cart": transactionType = Type.Cart; break;
                case "store": transactionType = Type.Store; break;
                case "ticket": transactionType = Type.Ticket; break;
                case "event": transactionType = Type.Event; break;
                case "raffle": transactionType = Type.Raffle; break;
                case "auction": transactionType = Type.Auction; break;
                case "external_contribution": transactionType = Type.ExternalContribution; break;
                case "subscription": transactionType = Type.Subscription; break;
                case "subscription_adjustment": transactionType = Type.SubscriptionAdjustment; break;
                case "pledge": transactionType = Type.Pledge; break;
                case "dispute": transactionType = Type.Dispute; break;
                case "nsf": transactionType = Type.NSF; break;
                case "referral_fee": transactionType = Type.ReferralFee; break;
                case "referral_credit": transactionType = Type.ReferralFee; break;
                case "referral_discount": transactionType = Type.ReferralDiscount; break;
                case "promo_discount": transactionType = Type.PromoDiscount; break;
                case "payout": transactionType = Type.Payout; break;
                case "class": transactionType = Type.Class; break;
                case "ach_return": transactionType = Type.AchReturn; break;
                case "withhold": transactionType = Type.Withhold; break;
                case "top_up": transactionType = Type.Topup; break;
                case "write_off": transactionType = Type.WriteOff; break;
                case "receivable_due": transactionType = Type.ReceivableDue; break;
                case "subscription_addon": transactionType = Type.SubscriptionAddOn; break;
                case "refund": transactionType = Type.Refund; break;
                case "referral_commission": transactionType = Type.ReferralCommission; break;
                case "political": transactionType = Type.Political; break;
                case "sponsorship_package": transactionType = Type.SponsorshipPackage; break;
                default: transactionType = Type.NA; break;
            }

            return transactionType;
        }

        public static string TypeToString(TransactionType.Type transactionType)
        {
            string typeString = "na";

            switch (transactionType)
            {
                case Type.All: typeString = "all"; break;
                case Type.Receipt: typeString = "receipt"; break;
                case Type.Donate: typeString = "donate"; break;
                case Type.Offering: typeString = "offering"; break;
                case Type.Bill: typeString = "bill"; break;
                case Type.CannabisCard: typeString = "cannabis_card"; break;
                case Type.Send: typeString = "send"; break;
                case Type.Request: typeString = "request"; break;
                case Type.TransferIn: typeString = "transfer_in"; break;
                case Type.TransferOut: typeString = "transfer_out"; break;
                case Type.CashIn: typeString = "cash_in"; break;
                case Type.CashOut: typeString = "cash_out"; break;
                case Type.OnlineRetail: typeString = "online_retail"; break;
                case Type.GiftCard: typeString = "gift_card"; break;
                case Type.ReloadableCard: typeString = "reloadable_card"; break;
                case Type.LoadReloadableCard: typeString = "load_card"; break;
                case Type.FundSettlement: typeString = "fund_settlement"; break;
                case Type.Chargeback: typeString = "chargeback"; break;
                case Type.RewardsCard: typeString = "rewards_card"; break;
                case Type.CashCard: typeString = "cash_card"; break;
                case Type.RewardsPoints: typeString = "rewards_points"; break;
                case Type.Discount: typeString = "discount"; break;
                case Type.Campaign: typeString = "campaign"; break;
                case Type.SendCrypto: typeString = "send_crypto"; break;
                case Type.ReceiveCrypto: typeString = "receive_crypto"; break;
                case Type.Deposit: typeString = "deposit"; break;
                case Type.Withdraw: typeString = "withdraw"; break;
                case Type.DebitCardDeposit: typeString = "debit_card_deposit"; break;
                case Type.DebitCardWithdraw:typeString = "debit_card_withdraw"; break;
                case Type.ACHDeposit: typeString = "ach_deposit"; break;
                case Type.ACHWithdraw: typeString= "ach_withdraw"; break;
                case Type.SendCash: typeString = "send_cash"; break;
                case Type.BuyCrypto: typeString = "buy_crypto";  break;
                case Type.SellCrypto: typeString = "sell_crypto"; break;
                case Type.Cart: typeString = "cart"; break;
                case Type.Store: typeString = "store"; break;
                case Type.Ticket: typeString = "ticket"; break;
                case Type.Raffle: typeString = "raffle"; break;
                case Type.Auction: typeString = "auction"; break;
                case Type.ExternalContribution: typeString = "external_contribution"; break;
                case Type.Subscription: typeString = "subscription"; break;
                case Type.SubscriptionAdjustment: typeString = "subscription_adjustment"; break;
                case Type.Pledge: typeString = "pledge"; break;
                case Type.Dispute: typeString = "dispute"; break;
                case Type.NSF: typeString = "nsf"; break;
                case Type.ReferralFee: typeString = "referral_fee"; break;
                case Type.ReferralDiscount: typeString = "referral_discount"; break;
                case Type.PromoDiscount: typeString = "promo_discount"; break;
                case Type.Payout: typeString = "payout"; break;
                case Type.Event: typeString = "event"; break;
                case Type.Class: typeString = "class"; break;
                case Type.AchReturn: typeString = "ach_return"; break;
                case Type.Withhold: typeString = "withhold"; break;
                case Type.Topup: typeString = "top_up"; break;
                case Type.WriteOff: typeString = "write_off"; break;
                case Type.ReceivableDue: typeString = "receivable_due"; break;
                case Type.SubscriptionAddOn: typeString = "subscription_addon"; break;
                case Type.Refund: typeString = "refund"; break;
                case Type.ReferralCommission: typeString = "referral_commission"; break;
                case Type.Political: typeString = "political"; break;
                case Type.SponsorshipPackage: typeString = "sponsorship_package"; break;

                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(TransactionType.Type transactionType)
        {
            string typeString = "NA";

            switch (transactionType)
            {
                case Type.All: typeString = "All"; break;
                case Type.Receipt: typeString = "Receipt"; break;
                case Type.Donate: typeString = "Donate"; break;
                case Type.Offering: typeString = "Offering"; break;
                case Type.Bill: typeString = "Bill"; break;
                case Type.CannabisCard: typeString = "Cannabis Card"; break;
                case Type.Send: typeString = "Send"; break;
                case Type.Request: typeString = "Request"; break;
                case Type.TransferIn: typeString = "Transfer In"; break;
                case Type.TransferOut: typeString = "Transfer Out"; break;
                case Type.CashIn: typeString = "Cash In"; break;
                case Type.CashOut: typeString = "Cash Out"; break;
                case Type.OnlineRetail: typeString = "Online Retail"; break;
                case Type.GiftCard: typeString = "Gift Card"; break;
                case Type.ReloadableCard: typeString = "Reloadable Card"; break;
                case Type.LoadReloadableCard: typeString = "Load Card"; break;
                case Type.FundSettlement: typeString = "Fund Settlement"; break;
                case Type.Chargeback: typeString = "Chargeback"; break;
                case Type.RewardsCard: typeString = "Rewards Card"; break;
                case Type.CashCard: typeString = "Cash Card"; break;
                case Type.RewardsPoints: typeString = "Rewards Points"; break;
                case Type.Discount: typeString = "Discount"; break;
                case Type.Campaign: typeString = "Campaign"; break;
                case Type.SendCrypto: typeString = "Send"; break;
                case Type.ReceiveCrypto: typeString = "Receive"; break;
                case Type.Deposit: typeString = "Deposit"; break;
                case Type.Withdraw: typeString = "Receive"; break;
                case Type.DebitCardDeposit: typeString = "Debit Card Deposit"; break;
                case Type.DebitCardWithdraw: typeString = "Debit Card Withdraw"; break;
                case Type.ACHDeposit: typeString = "ACH Deposit"; break;
                case Type.ACHWithdraw: typeString = "ACH Withdraw"; break;
                case Type.SendCash: typeString = "Send Cash"; break;
                case Type.BuyCrypto: typeString = "Buy Crypto"; break;
                case Type.SellCrypto: typeString = "Sell Crypto"; break;
                case Type.Cart: typeString = "Cart"; break;
                case Type.Store: typeString = "Store"; break;
                case Type.Ticket: typeString = "Ticket"; break;
                case Type.SponsorshipPackage: typeString = "Sponsorship Package"; break;
                case Type.Raffle: typeString = "Raffle"; break;
                case Type.Auction: typeString = "Auction"; break;
                case Type.ExternalContribution: typeString = "External Controbution"; break;
                case Type.Subscription: typeString = "Subscription"; break;
                case Type.SubscriptionAdjustment: typeString = "Subscription Adjustment"; break;
                case Type.Pledge: typeString = "Pledge"; break;
                case Type.Dispute: typeString = "Dispute"; break;
                case Type.NSF: typeString = "nsf"; break;
                case Type.ReferralFee: typeString = "Referral Credit"; break;
                case Type.ReferralDiscount: typeString = "Referral Discount"; break;
                case Type.PromoDiscount: typeString = "Promo Discount"; break;
                case Type.Payout: typeString = "Payout"; break;
                case Type.Class: typeString = "Class"; break;

                default: typeString = "NA"; break;
            }

            return typeString;
        }

        public static List<string> AvailableTypes()
        {
            return new List<string>()
            {
                { "Receipt" },
                { "Donate" },
                { "Offering" },
                { "Bill" },
                { "Cannabis Card" },
                { "Send" },
                { "Request" },
                { "Transfer In" },
                { "Transfer Out" },
                { "Cash In" },
                { "Cash Out" },
                { "Online Retail" },
                { "Gift Card" },
                { "Reloadable Card" },
                { "Load Reloadable Card" },
                { "Fund Settlement" },
                { "Chargeback" },
                { "Rewards Card" },
                { "Cash Card" },
                { "Rewards Points" },
                { "Discount" },
                { "Deposit" },
                { "Withdraw" },
                { "Event Fund" }
            };
        }
    }
}
