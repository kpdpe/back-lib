using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("SchedulePayment")]
    public class SchedulePaymentDb
    {
        public string SocialPostID { get; set; } = "";
        public string SmsMessageID { get; set; } = "";

        [PrimaryKey]
        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        // create date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // start date
        public DateTime? StartDate { get; set; } = null;

        // end date
        public DateTime? EndDate { get; set; } = null;

        // last updated
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // description for the schedule payment
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // account taking the payment
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // account taking the payment
        public string PayeeAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        // account making the payment
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // the contact id of the payer within the organization
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // id for the source of payment
        public string TargetSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // name for the source of payment
        public string TargetSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the payment source - bill, donation, pledge,...,etc. 
        public string TargetSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // schedule payment type -- in most cases same as TargetSourceType 
        public string ScheduleType { get; set; } = SchedulePaymentType.TypeToString(SchedulePaymentType.Type.Donation);

        // the processor used for the payment
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        // amount of the payment
        public decimal Amount { get; set; } = 0;

        // tip amount for the payment
        public decimal TipAmount { get; set; } = 0;

        // payer cover amount
        public decimal PayerCoverAmount { get; set; } = 0;

        // tip percent
        public decimal TipPercent { get; set; } = 0;

        // recurring frequency
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        // schedule, cancelled, suspended,...,etc. 
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        // define action status to manage the account - failed payment
        public string RequireAction { get; set; } = RequireActionType.TypeToString(RequireActionType.Type.None);

        // define action status to manage the account - failed payment
        public string RequireActionReason { get; set; } = DefaultValue.EMPTY_STRING;

        // the name of the application
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        // runway / operating environment: development, dev, or prod
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // next payment due id -- id into the SchedulePaymentTransaction table
        public string NextDuePaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        // card or bank account
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // id into the Wallet table
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // for display - card - last4 or bank - last4
        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        // url that takes payer into the intake page to pay -- at the moment, use with pledge
        public bool EmailLink { get; set; } = false;

        // prorated amount - need to discount this amount durung subscriptin payment 
        public decimal ProratedAmount { get; set; } = 0;

        public bool PayerCoverFees { get; set; } = false;


    }
}
