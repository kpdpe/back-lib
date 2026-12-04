using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ProcessorInfo")]
    public class ProcessorInfoDb
    {
        [PrimaryKey]
        public string ProcessorInfoID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // Keep for backward compatibility / reporting only
        public string PaymentSourceType { get; set; } =
            PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        // Optional logged-in account
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // Stripe customer id (cus_xxx)
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        // Internal payer identity id
        public string PlatformCustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        // Normalized email
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // Canonical identity key: stripe|prod|account|abc or stripe|prod|guest_email|joe@example.com
        public string LookupKeyID { get; set; } = DefaultValue.EMPTY_STRING;

        public string HolderName { get; set; } = DefaultValue.EMPTY_STRING;

        // account | guest_email
        public string IdentityType { get; set; } = DefaultValue.EMPTY_STRING;

        // Single-runway value only
        public string SetupIntentClientSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
