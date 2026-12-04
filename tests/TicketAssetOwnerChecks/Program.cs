using System;
using ScanPay.Ticket.Model;
foreach (var guest in new[] { null, "", " ", "\t" })
    if (TicketAssetOwner.Resolve(guest, " org-id ") != "org-id") throw new Exception("Guest owner must be organization");
if (TicketAssetOwner.Resolve(" payer-id ", "org-id") != "payer-id") throw new Exception("Preserve signed-in owner");
try { TicketAssetOwner.Resolve(" ", null); throw new Exception("Missing owner accepted"); }
catch (InvalidOperationException) { }
Console.WriteLine("PASS: guest, signed-in, whitespace, and missing-owner cases");
