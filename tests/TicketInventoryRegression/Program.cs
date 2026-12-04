using ScanPay.DataModel.Model;
using ScanPay.Ticket.Model;
using ScanPay.Utility.Model;

int checks = 0;
void Check(bool condition, string description)
{
    if (!condition) throw new Exception(description);
    checks++;
}
var ticket = new TicketTypeDb { AccountID = "org", NumberOnHand = 2, MaxCapacity = 2 };
DbCRUD<TicketTypeDb>.Rows["early"] = ticket;
var order = new TicketOrderDb { Email = "buyer@example.test", TotalAmount = 150, StatusState = "created" };
DbCRUD<TicketOrderDb>.Rows["order"] = order;
var items = new List<TicketOrderItem> { new() { TicketTypeID = "early", Quantity = 1, Price = 150 } };
string key = MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY, "org");
MemcachedStore.Cache[key] = 2;
MemcachedStore.Cache["unrelated-org"] = 7;

await new ProcessTicketOrder("order", items, null).DoItAsync();
Check(ticket.NumberOnHand == 1, "Buying one of two tickets leaves one in the database");
Check(ticket.MaxCapacity == 2, "Configured capacity remains two");
Check(!MemcachedStore.Cache.ContainsKey(key), "Purchase invalidates the stale organization ticket cache");
Check(MemcachedStore.Cache["unrelated-org"] == 7, "Other organizations' cache entries are preserved");
Check(order.StatusState == "paid", "Order is marked paid");
Check(MemcachedStore.DeletedAtStock.Single() == 1, "Invalidation occurs after the inventory write");

MemcachedStore.Cache[key] = 2;
await new ProcessTicketOrder("order", items, null).DoItAsync();
Check(ticket.NumberOnHand == 1, "Paid retry does not deduct inventory again");
Check(!MemcachedStore.Cache.ContainsKey(key), "Paid retry repairs a stale cache");

DbCRUD<TicketOrderDb>.Rows["second"] = new() { StatusState = "created" };
MemcachedStore.Cache[key] = 1;
await new ProcessTicketOrder("second", items, null).DoItAsync();
Check(ticket.NumberOnHand == 0 && ticket.MaxCapacity == 2, "Second purchase exhausts stock while retaining configured capacity");
Check(!MemcachedStore.Cache.ContainsKey(key), "Final-ticket purchase invalidates cached remaining stock");

MemcachedStore.Cache[key] = 1;
await new ProcessTicketOrder("second", items, null).DoItAsync();
Check(ticket.NumberOnHand == 0 && !MemcachedStore.Cache.ContainsKey(key), "Sold-out paid retry invalidates cache without a deduction");

ticket.NumberOnHand = 2;
DbCRUD<TicketOrderDb>.Rows["failed"] = new() { StatusState = "created" };
DbCRUD<TicketTypeDb>.FailUpdate = true;
MemcachedStore.Cache[key] = 2;
try
{
    await new ProcessTicketOrder("failed", items, null).DoItAsync();
    throw new Exception("Expected database failure");
}
catch (InvalidOperationException)
{
    Check(ticket.NumberOnHand == 2 && DbCRUD<TicketOrderDb>.Rows["failed"].StatusState == "created", "Failed inventory write does not mark the order paid");
}
Console.WriteLine($"{checks} ticket inventory regression checks passed; no external services called.");

await PurchaseFlowChecks.RunAsync();
