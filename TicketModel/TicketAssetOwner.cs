using System;

namespace ScanPay.Ticket.Model
{
    internal static class TicketAssetOwner
    {
        internal static string Resolve(string payerAccountID, string payeeAccountID)
        {
            if (!string.IsNullOrWhiteSpace(payerAccountID)) return payerAccountID.Trim();
            if (!string.IsNullOrWhiteSpace(payeeAccountID)) return payeeAccountID.Trim();
            throw new InvalidOperationException("Ticket assets require a payer or organization account owner.");
        }
    }
}
