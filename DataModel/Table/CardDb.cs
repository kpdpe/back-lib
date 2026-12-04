using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("Card")]
    public class CardDb
    {
        [PrimaryKey]
        public string CardID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string LastFourDigits { get; set; } = DefaultValue.EMPTY_STRING;

        public string RedactedCardNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public int ExpirationMonth { get; set; } = 0;

        public int ExpirationYear { get; set; } = 0;

        public string CardType { get; set; } = DefaultValue.EMPTY_STRING;

        public string CardBrand { get; set; } = DefaultValue.EMPTY_STRING;

        // deprecating 
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Pending);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string NickName { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
