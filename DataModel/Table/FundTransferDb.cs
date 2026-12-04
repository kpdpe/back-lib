using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("FundTransfer")]
    public class FundTransferDb
    {
        [PrimaryKey]
        public string FundTransferID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string SourceReferenceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceReferenceAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceReferenceFilePath { get; set; } = DefaultValue.EMPTY_STRING;

        public string TransferType { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Amount { get; set; } = 0;

        public string SourceReferenceCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        public string SourceReferenceCountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(CountryCode.Type.US);

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountCountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(CountryCode.Type.US);

        public string AccountCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime ActivateDate { get; set; } = DefaultValue.UtcNow();

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string QRCodeS3Path { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
