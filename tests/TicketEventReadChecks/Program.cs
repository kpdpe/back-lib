using ScanPay.DataModel.Model;
using ScanPay.Ticket.Model;
using TicketEvent = ScanPay.DataModel.Model.Event;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; }
Check(TicketOperation.NormalizeTicketEvents(null).Count == 0, "Missing list is safe");
Check(TicketOperation.NormalizeTicketEvents(new List<TicketEvent> { null }).Count == 0, "Missing cache entries are excluded");
var end = new DateTime(2026, 10, 10, 12, 0, 0, DateTimeKind.Utc);
foreach (var frequency in new string[] { null, "", " ", "onetime", "annually" })
{
    var item = new TicketEvent { EventID = "saved", EventEndDateTime = end, RecurringSettings = new RecurringSettings { Frequency = frequency } };
    var result = TicketOperation.NormalizeTicketEvents(new List<TicketEvent> { null, item });
    Check(result.Count == 1 && result[0] == item && item.EventEndDateTime == end, "Preserve end date for missing/non-recurring frequency: " + frequency);
}
var noSettings = new TicketEvent { EventID = "no-settings", RecurringSettings = null, EventEndDateTime = end };
Check(TicketOperation.NormalizeTicketEvents(new List<TicketEvent> { noSettings })[0].EventEndDateTime == end, "Missing settings preserves end date");
foreach (var frequency in new[] { "daily", "weekly", "monthly", " WEEKLY " })
{
    var item = new TicketEvent { EventID = frequency, RecurringSettings = new RecurringSettings { Frequency = frequency }, EventEndDateTime = end };
    Check(TicketOperation.NormalizeTicketEvents(new List<TicketEvent> { item })[0].EventEndDateTime == null, "Preserve recurrence behavior: " + frequency);
}
Console.WriteLine(checks + " ticket-event read checks passed; no AWS data accessed.");
