using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;
using ScanPay.DataModel.Model;

namespace ScanPay.DataModel.Model
{
    [Alias("Journal")]
    public class JournalDb
    {
        [PrimaryKey]
        public string JournalID { get; set; } = DefaultValue.EMPTY_STRING;

        // journal entry creation time
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // unique id of the user -- customer or merchant/organization
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // unique id of the user -- customer or merchant/organization
        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        // unique id of the user -- customer or merchant/organization
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string Zip { get; set; } = DefaultValue.EMPTY_STRING;

        // user or merchant/organization
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

        // fee tip amount of the transaction
        public decimal ApplicationFeeAmount { get; set; } = 0;

        public decimal MarkupAmount { get; set; } = 0;

        // monthly transactions for the account
        public string Month { get; set; } = DefaultValue.EMPTY_STRING;

        // qrcode info - name 
        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        // qrcode info - id 
        public string SourceReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        // qrcode info - type 
        public string SourceReferenceType { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the reference source
        public string SourceReferenceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // user or merchant/organization
        public string SourceReferenceAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        // source account name
        public string SourceReferenceAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        // unique id of the wallet with the fund provided 
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        // unique id for the transaction
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // payment, send, request, deposit, withdraw
        public string Transaction { get; set; } = DefaultValue.EMPTY_STRING;

        // credit, debit
        public string EntryType { get; set; } = DefaultValue.EMPTY_STRING;

        // receipt = path to receipt
        public string SourceReferencePath { get; set; } = DefaultValue.EMPTY_STRING;

        // external reference ID
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        // fund: cash, card, bank, giftcard
        public string FundType { get; set; } = DefaultValue.EMPTY_STRING;

        // fund: cash, card, bank, giftcard
        public string FundTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // notes for the transaction
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // amount paid for the transaction
        public decimal PayAmount { get; set; } = 0;

        // total payment amount = total amount + tip
        public decimal TotalPayAmount { get; set; } = 0;

        // total amount of the transaction
        public decimal TotalAmount { get; set; } = 0;

        // tip amount for restaurant/service transactions
        public decimal TipAmount { get; set; } = 0;

        // tax amount for the transaction 
        public decimal TaxAmount { get; set; } = 0;

        // shipping amount for the transaction 
        public decimal ShippingAmount { get; set; } = 0;

        // fee amount of the transaction
        public decimal FeeAmount { get; set; } = 0;

        // fee tip amount of the transaction
        public decimal FeeTipAmount { get; set; } = 0;

        // Subtotal amount of the transaction
        public decimal SubtotalAmount { get; set; } = 0;

        // rewards program ID 
        public string RewardsID { get; set; } = DefaultValue.EMPTY_STRING;

        // rewards point used 
        public long RewardsPointsUsed { get; set; } = 0;

        // dollar value for the rewards points
        public decimal RewardsPointsUsedAmount { get; set; } = 0;

        public string RewardsProgram { get; set; } = DefaultValue.EMPTY_STRING;

        // loyalty offer 
        public string LoyaltyID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LoyaltyDiscountCode { get; set; } = DefaultValue.EMPTY_STRING;

        // dollar value for the loyalty offer
        public decimal LoyaltyOfferAppliedAmount { get; set; } = 0;

        // GiftCard 
        public string GiftCardID { get; set; } = DefaultValue.EMPTY_STRING;

        // dollar value for the giftcard used
        public decimal GiftCardUsedAmount { get; set; } = 0;

        // status of the transaction  
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        // status of the transaction processing  
        public string TransactionStatus { get; set; } = DefaultValue.EMPTY_STRING;

        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        // private = see self transactions, friends = friends can see your transactions, public = everyone can see your transactions
        public string PrivacyLevel { get; set; } = DefaultValue.EMPTY_STRING;

        // ID of fee journal = TransactionID
        public string FeeType { get; set; } = Model.FeeType.TypeToString(Model.FeeType.Type.NA);

        // ID of settlement journalID
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        // Date of settlement
        public DateTime SettlementDate { get; set; } = DefaultValue.UtcNow();

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string SponsorUsername { get; set; } = DefaultValue.EMPTY_STRING;

        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        public string CardCharged { get; set; } = DefaultValue.EMPTY_STRING;

        public string BankAccountCharged { get; set; } = DefaultValue.EMPTY_STRING;

        public string CryptoCharged { get; set; } = DefaultValue.EMPTY_STRING;

        public string VenmoCharged { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayPalCharged { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public ApplicationFee? ApplicationFee { get; set; } = null;

        public bool PayerCoverAmount { get; set; } = false;
    }
}
