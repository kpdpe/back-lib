using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("TaxReceipt")]
    public class TaxReceiptDb
    {
        [PrimaryKey] // transaction id  as it's unique 
        public string TaxReceiptID { get; set; } = DefaultValue.EMPTY_STRING;

        // order id -- store event
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        // transaction type -- donation, store, event, etc.  
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        // payer account_id if logged in
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // payee account_id if logged in
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // payer email
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // receipt date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // url to the PDF
        public string PDFUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;


    }
}
