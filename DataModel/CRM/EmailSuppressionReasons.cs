using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class SuppressionReasons
    {
        // Canonical IDs (machine-friendly, human-readable)
        public const string Unsubscribed = "unsubscribed";
        public const string HardBounce = "hard-bounce";
        public const string SoftBounce = "soft-bounce";
        public const string Complaint = "complaint";
        public const string InvalidAddress = "invalid-address";
        public const string SpamTrap = "spam-trap";
        public const string Manual = "manual";
        public const string RoleAccount = "role-account";
        public const string NoConsent = "no-consent";
        public const string PreviouslySuppressed = "previously-suppressed";
    }
}
