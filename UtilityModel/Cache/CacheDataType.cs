using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class CacheDataType
    {
        public enum Type
        {
            NA=-1,
            AccountSummary=0,
            TransactionHistory=1, 
            Contacts=2,
            Profile=3,
            Wallet=4,
            CryptoWallet=5,
            FundRequests=6,
            ReceiptRequests=7,
            Rewards=8,
            LoyaltyOffers=9,
            GiftCards=10,
            ReloadableCards=11,
            Messages=12,
            Organization=13,
            AcceptPaymentSettings=14,
            CryptoCoinPocket=15,
            CryptoCoinReceiveAddresses=16,
            CryptoCoinTransactionHistory=17,
            CryptoCoinPocketBalanceDetails=18,
            CryptoNewCoinPocket=19
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "account_summary": type = Type.AccountSummary; break;
                case "transaction_history": type = Type.TransactionHistory; break;
                case "contacts": type = Type.Contacts; break;
                case "profile": type = Type.Profile; break;
                case "wallet": type = Type.Wallet; break;
                case "crypto_wallet": type = Type.CryptoWallet; break;
                case "fund_requests": type = Type.FundRequests; break;
                case "receipt_requests": type = Type.ReceiptRequests; break;
                case "rewards": type = Type.Rewards; break;
                case "loyalty_offers": type = Type.LoyaltyOffers; break;
                case "giftcards": type = Type.GiftCards; break;
                case "reloadablecards": type = Type.ReloadableCards; break;
                case "messages": type = Type.Messages; break;
                case "organization": type = Type.Organization; break;
                case "accept_payment_settings": type = Type.AcceptPaymentSettings; break;
                case "crypto_coinpocket": type = Type.CryptoCoinPocket; break;
                case "crypto_receive_addresses": type = Type.CryptoCoinReceiveAddresses; break;
                case "crypto_transaction_history": type = Type.CryptoCoinTransactionHistory; break;
                case "crypto_coinpocket_balance": type = Type.CryptoCoinPocketBalanceDetails; break;
                case "crypto_coinpocket_add": type = Type.CryptoNewCoinPocket; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(CacheDataType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.AccountSummary: typeString = "account_summary"; break;
                case Type.TransactionHistory: typeString = "transaction_history"; break;
                case Type.Contacts: typeString = "contacts"; break;
                case Type.Profile: typeString = "profile"; break;
                case Type.Wallet: typeString = "wallet"; break;
                case Type.CryptoWallet: typeString = "crypto_wallet"; break;
                case Type.FundRequests: typeString = "fund_requests"; break;
                case Type.ReceiptRequests: typeString = "receipt_requests"; break;
                case Type.Rewards: typeString = "rewards"; break;
                case Type.LoyaltyOffers: typeString = "loyalty_offers"; break;
                case Type.GiftCards: typeString = "giftcards"; break;
                case Type.ReloadableCards: typeString = "reloadablecards"; break;
                case Type.Messages: typeString = "messages"; break;
                case Type.Organization: typeString = "organization"; break;
                case Type.AcceptPaymentSettings: typeString = "accept_payment_settings"; break;
                case Type.CryptoCoinPocket: typeString = "crypto_coinpocket"; break;
                case Type.CryptoCoinReceiveAddresses: typeString = "crypto_receive_addresses"; break;
                case Type.CryptoCoinTransactionHistory: typeString = "crypto_transaction_history"; break;
                case Type.CryptoCoinPocketBalanceDetails: typeString = "crypto_coinpocket_balance"; break;
                case Type.CryptoNewCoinPocket: typeString = "crypto_coinpocket_add"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
