using System;

namespace ScanPay.Class.Model
{
    internal static class ClassAdmissionOwner
    {
        internal static string Resolve(string payerAccountID, string payeeAccountID)
        {
            if (!string.IsNullOrWhiteSpace(payerAccountID)) return payerAccountID.Trim();
            if (!string.IsNullOrWhiteSpace(payeeAccountID)) return payeeAccountID.Trim();
            throw new InvalidOperationException("Class admission requires a payer or organization account owner.");
        }
    }
}
