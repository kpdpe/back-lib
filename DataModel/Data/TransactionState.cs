using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TransactionState
    {
        public enum State
        {
            NA=-1,
            ExchangeCrypto=0,
            SendCrypto=1,
            ReceiveCrypto=2,
            ExchangeFiatCurrency=3,
            DepositFiatCurrency=4,
            WithdrawFiatCurrency=5
        }

        public static State StringToState(string stateString)
        {

            State state = State.NA;

            string lowerCase = FormatValue.Replace(stateString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": state = State.NA; break;
                case "exchange_crypto": state = State.ExchangeCrypto; break;
                case "send_crypto": state = State.SendCrypto; break;
                case "receive_crypto": state = State.ReceiveCrypto; break;
                case "exchange_fiatcurrency": state = State.ExchangeFiatCurrency; break;
                case "deposit_fiatcurrency": state = State.DepositFiatCurrency; break;
                case "withdraw_fiatcurrency": state = State.WithdrawFiatCurrency; break;
                default: state = State.NA; break;
            }

            return state;
        }

        public static string StateToString(State state)
        {
            string stateString = "na";

            switch (state)
            {
                case State.NA: stateString = "na"; break;
                case State.ExchangeCrypto: stateString = "exchange_crypto"; break;
                case State.SendCrypto: stateString = "send_crypto"; break;
                case State.ReceiveCrypto: stateString = "receive_crypto"; break;
                case State.ExchangeFiatCurrency: stateString = "exchange_fiatcurrency"; break;
                case State.DepositFiatCurrency: stateString = "deposit_fiatcurrency"; break;
                case State.WithdrawFiatCurrency: stateString = "withdraw_fiatcurrency"; break;
                default: stateString = "na"; break;
            }

            return stateString;
        }
    }
}
