using System;
using ScanPay.Class.Model;
foreach (var guest in new[] { null, "", " ", "\t" })
    if (ClassAdmissionOwner.Resolve(guest, " org-id ") != "org-id") throw new Exception("Guest owner must be organization");
if (ClassAdmissionOwner.Resolve(" payer-id ", "org-id") != "payer-id") throw new Exception("Preserve signed-in owner");
try { ClassAdmissionOwner.Resolve(" ", null); throw new Exception("Missing owner accepted"); }
catch (InvalidOperationException) { }
Console.WriteLine("PASS: guest, signed-in, whitespace, and missing-owner cases");
