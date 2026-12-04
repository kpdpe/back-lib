using Newtonsoft.Json.Linq;
using ScanPay.CRM.Model;
var checks = 0;
void Check(bool ok, string message) { if (!ok) throw new Exception(message); checks++; }
foreach (var field in new[] { "first_name", "last_name", "title" })
{
    foreach (var blank in new[] { "", "  " })
    {
        var fields = SenderAddressUpdate.ClearedFields(new JObject { [field] = blank });
        Check(SenderAddressUpdate.Resolve(field, blank, "Original", fields) == "", "Explicit blank clears " + field);
        Check(fields.Count == 1, "Only the supplied optional field clears");
    }
    foreach (var input in new[] { new JObject(), new JObject { [field] = JValue.CreateNull() } })
        Check(SenderAddressUpdate.Resolve(field, null, "Original", SenderAddressUpdate.ClearedFields(input)) == "Original", "Omitted/null fields are preserved");
    Check(SenderAddressUpdate.Resolve(field, "Changed", "Original", null) == "Changed", "Nonblank update works");
    Check(SenderAddressUpdate.Resolve(field, "", "Original", null) == "Original", "Legacy overload keeps empty-field behavior");
}
Check(SenderAddressUpdate.ClearedFields(JObject.Parse("{\"email_address\":\"\",\"status_state\":\"\"}")).Count == 0, "Email and verification status cannot be cleared");
Check(SenderAddressUpdate.ClearedFields(null).Count == 0, "Missing email_info has no clearing side effect");
Console.WriteLine($"Passed {checks} sender compatibility checks.");
