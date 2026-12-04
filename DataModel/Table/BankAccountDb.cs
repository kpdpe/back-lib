using System;
using System.Collections.Generic;
using System.Text;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;

namespace ScanPay.DataModel.Model
{
    [Alias("Bank")]
    public class BankAccountDb
    {
        [PrimaryKey]
        public string BankID { get; set; } = DefaultValue.EMPTY_STRING;

        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string BankAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        public string BankName { get; set; } = DefaultValue.EMPTY_STRING;

        public string LastFourDigits { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccessToken { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string BankAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // deprecating
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FinancialConnectionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Currency { get; set; } = DefaultValue.EMPTY_STRING;

        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Balance { get; set; } = 0;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ready);

        // support for micr-deposit
        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        public string MicroDepositVerifyType { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string NickName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
