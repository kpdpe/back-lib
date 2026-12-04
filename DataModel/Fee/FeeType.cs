using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class FeeType
    {
        public enum Type
        {
            NA=-1,
            BasicMembership=0,
            PlusMembership=1,
            PremiumMembership=2,
            PremiumPlusMembership=3,
            MemberCashDeposit=4,
            RetailerCashDeposit=5,
            DebitCardDeposit = 6,
            DebitCardWithdraw = 26,
            ACHDeposit = 7,
            ACHWithdraw = 11,
            CryptoDeposit = 8,
            MemberCashWithdraw=9,
            RetailerCashWithdraw=10,
            CryptoWithdraw=12,
            InstantDeposit=13,
            InstantWithdraw=14,
            InstantACHDeposit=15,
            InstantP2PTransfer=16,
            SendCrypto=17,
            RequestCrypto=18,
            ReceiveCrypto=19,
            SendMemberCash=20,
            RequestMemberCash=21,
            ReceiveMemberCash=22,
            LateFee=23,
            SendNonMemberCash=24,
            RequestNonMemberCash=25,
            SendCash = 27,
            BuyCrypto=28,
            SellCrypto=29,
            ChargeCardDeposit = 30,
            ChargeCardWithdraw = 31,
            BankFee = 32
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "basic": type = Type.BasicMembership; break;
                case "plus": type = Type.PlusMembership; break;
                case "premium": type = Type.PremiumMembership; break;
                case "premium_plus": type = Type.PremiumPlusMembership; break;
                case "member_cash_deposit": type = Type.MemberCashDeposit; break;
                case "retailer_cash_deposit": type = Type.RetailerCashDeposit; break;
                case "debit_card_deposit": type = Type.DebitCardDeposit; break;
                case "debit_card_withdraw": type = Type.DebitCardWithdraw; break;
                case "ach_deposit": type = Type.ACHDeposit; break;
                case "crypto_deposit": type = Type.CryptoDeposit; break;
                case "member_cash_withdraw": type = Type.MemberCashWithdraw; break;
                case "retailer_cash_withdraw": type = Type.RetailerCashWithdraw; break;
                case "ach_withdraw": type = Type.ACHWithdraw; break;
                case "crypto_withdraw": type = Type.CryptoWithdraw; break;
                case "instant_deposit": type = Type.InstantDeposit; break;
                case "instant_withdraw": type = Type.InstantWithdraw; break;
                case "instant_ach_deposit": type = Type.InstantACHDeposit; break;
                case "instant_p2p_transfer": type = Type.InstantP2PTransfer; break;
                case "send_crypto": type = Type.SendCrypto; break;
                case "send_cash": type = Type.SendCash; break;
                case "request_crypto": type = Type.RequestCrypto; break;
                case "receive_crypto": type = Type.ReceiveCrypto; break;
                case "send_member_cash": type = Type.SendMemberCash; break;
                case "request_member_cash": type = Type.RequestMemberCash; break;
                case "receive_member_cash": type = Type.ReceiveMemberCash; break;
                case "late_fee": type = Type.LateFee; break;
                case "send_non-member_cash": type = Type.SendNonMemberCash; break;
                case "request_non-member_cash": type = Type.RequestNonMemberCash; break;
                case "buy_crypto": type = Type.BuyCrypto; break;
                case "sell_crypto": type = Type.SellCrypto; break;
                case "charge_card_deposit": type = Type.ChargeCardDeposit; break;
                case "charge_card_withdraw": type = Type.ChargeCardWithdraw; break;
                case "bank_fee": type = Type.BankFee; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(FeeType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.BasicMembership: typeString = "basic"; break;
                case Type.PlusMembership: typeString = "plus"; break;
                case Type.PremiumMembership: typeString = "premium"; break;
                case Type.PremiumPlusMembership: typeString = "premium_plus"; break;
                case Type.MemberCashDeposit: typeString = "member_cash_deposit"; break;
                case Type.RetailerCashDeposit: typeString = "retailer_cash_deposit"; break;
                case Type.DebitCardDeposit: typeString = "debit_card_deposit"; break;
                case Type.DebitCardWithdraw: typeString = "debit_card_withdraw"; break;
                case Type.ACHDeposit: typeString = "ach_deposit"; break;
                case Type.CryptoDeposit: typeString = "crypto_deposit"; break;
                case Type.MemberCashWithdraw: typeString = "member_cash_withdraw"; break;
                case Type.RetailerCashWithdraw: typeString = "retailer_cash_withdraw"; break;
                case Type.ACHWithdraw: typeString = "ach_withdraw"; break;
                case Type.CryptoWithdraw: typeString = "crypto_withdraw"; break;
                case Type.InstantDeposit: typeString = "instant_deposit"; break;
                case Type.InstantWithdraw: typeString = "instant_withdraw"; break;
                case Type.InstantACHDeposit: typeString = "instant_ach_deposit"; break;
                case Type.InstantP2PTransfer: typeString = "instant_p2p_transfer"; break;
                case Type.SendCrypto: typeString = "send_crypto"; break;
                case Type.SendCash: typeString = "send_cash"; break;
                case Type.RequestCrypto: typeString = "request_crypto"; break;
                case Type.ReceiveCrypto: typeString = "receive_crypto"; break;
                case Type.SendMemberCash: typeString = "send_member_cash"; break;
                case Type.RequestMemberCash: typeString = "request_member_cash"; break;
                case Type.ReceiveMemberCash: typeString = "receive_member_cash"; break;
                case Type.LateFee: typeString = "late_fee"; break;
                case Type.SendNonMemberCash: typeString = "send_non-member_cash"; break;
                case Type.RequestNonMemberCash: typeString = "request_non-member_cash"; break;
                case Type.BuyCrypto: typeString = "buy_crypto"; break;
                case Type.SellCrypto: typeString = "sell_crypto"; break;
                case Type.ChargeCardDeposit: typeString = "charge_card_deposit"; break;
                case Type.ChargeCardWithdraw: typeString = "charge_card_withdraw"; break;
                case Type.BankFee: typeString = "bank_fee"; break;
                default: type = Type.NA; break;
            }

            return typeString;
        }
    }
}
