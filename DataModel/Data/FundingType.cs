using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class FundingType
    {
        public enum Type
        {
            NA=-1,
            SendFund=0,
            RequestFund=1,
            MemberCashDeposit=2,
            RetailerCashDeposit=3,
            ChargeCardDeposit=4,
            ACHDeposit=5,
            CryptoDeposit=6,
            MemberCashWithdraw=7,
            RetailerCashWithdraw=8,
            ACHWithdraw=9,
            CryptoWithdraw=10,
            InstantDeposit=11,
            InstantWithdraw=12,
            InstantACHDeposit=13,
            InstantP2PTransfer=14
        }

        public Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "send_fund": type = Type.SendFund; break;
                case "request_fund": type = Type.RequestFund; break;
                case "member_cash_deposit": type = Type.MemberCashDeposit; break;
                case "retailer_cash_deposit": type = Type.RetailerCashDeposit; break;
                case "charge_card_deposit": type = Type.ChargeCardDeposit; break;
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
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(FundingType.Type fundingType)
        {
            string typeString = "na";

            switch (fundingType)
            {
                case Type.SendFund: typeString = "send_fund"; break;
                case Type.RequestFund: typeString = "request_fund"; break;
                case Type.MemberCashDeposit: typeString = "member_cash_deposit"; break;
                case Type.RetailerCashDeposit: typeString = "retailer_cash_deposit"; break;
                case Type.ChargeCardDeposit: typeString = "charge_card_deposit"; break;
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
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(FundingType.Type fundingType)
        {
            string typeString = "NA";

            switch (fundingType)
            {
                case Type.SendFund: typeString = "Send Fund"; break;
                case Type.RequestFund: typeString = "Request Fund"; break;
                case Type.MemberCashDeposit: typeString = "Member Cash Deposit"; break;
                case Type.RetailerCashDeposit: typeString = "Retailer Cash Deposit"; break;
                case Type.ChargeCardDeposit: typeString = "Charge Card Deposit"; break;
                case Type.ACHDeposit: typeString = "ACH Deposit"; break;
                case Type.CryptoDeposit: typeString = "Crypto Deposit"; break;
                case Type.MemberCashWithdraw: typeString = "Member Cash Withdraw"; break;
                case Type.RetailerCashWithdraw: typeString = "Retailer Cash Withdraw"; break;
                case Type.ACHWithdraw: typeString = "ACH Withdraw"; break;
                case Type.CryptoWithdraw: typeString = "Crypto Withdraw"; break;
                case Type.InstantDeposit: typeString = "Instant Deposit"; break;
                case Type.InstantWithdraw: typeString = "Instant Withdraw"; break;
                case Type.InstantACHDeposit: typeString = "Instant ACH Deposit"; break;
                case Type.InstantP2PTransfer: typeString = "Instant P2P Transfer"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
