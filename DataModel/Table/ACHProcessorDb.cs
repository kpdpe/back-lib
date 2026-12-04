using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ACHProcessor")]
    public class ACHProcessorDb
    {
        // ProcessorID = AccountID
        [PrimaryKey]
        public string ProcessorID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProcessorName { get; set; } = ProcessorType.AchProcessorToString(ProcessorType.AchProcessor.Stripe);

        public string ProcessorCustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountHolderName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountHolderEmail { get; set; } = DefaultValue.EMPTY_STRING;

        public string RunwaySetupIntentClientSecret { get; set; } = "{\"development\":\"\",\"dev\":\"\",\"prod\":\"\",\"sandbox\":\"\"}";

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
