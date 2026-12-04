using Amazon.Runtime.Internal.Transform;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("EventFund")]
    public class EventFundDb
    {
        [PrimaryKey]
        public string EventFundID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string EventFundName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime StartDate { get; set; } = DefaultValue.MinValue();

        public DateTime EndDate { get; set; } = DefaultValue.MinValue();

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string S3Path { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal GoalAmount { get; set; } = 0;

        public string ReceivedAmount { get; set; } = "{\"development\":0.0,\"dev\":0.0,\"prod\":0.0,\"sandbox\":0.0}";

        public string GiftCount { get; set; } = "{\"development\":0,\"dev\":0,\"prod\":0,\"sandbox\":0}";
    }
}
