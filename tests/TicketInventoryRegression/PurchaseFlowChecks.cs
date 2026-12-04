using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Store.Model;
using ScanPay.Class.Model;

public static class PurchaseFlowChecks
{
    public static async Task RunAsync()
    {
        int checks = 0;
        void Check(bool value, string message) { if (!value) throw new Exception(message); checks++; }
        Check(StoreInventoryQuantity.Remaining(8, null) == 8 && StoreInventoryQuantity.Remaining(8, new()) == 8, "Null or empty variants preserve plain stock");
        Check(StoreInventoryQuantity.Remaining(8, new() { new() { NumberOnHand = 1 }, new() { NumberOnHand = 2 } }) == 3, "Variant counts override stale positive total");
        Check(StoreInventoryQuantity.Remaining(8, new() { new() { NumberOnHand = 0 } }) == 0, "Sold-out variants override stale positive total with zero");
        var item = new StoreFrontItemDb { StoreFrontItemID = "item", AccountID = "org", ManageInventory = true, NumberOnHand = 2 };
        DbCRUD<StoreFrontItemDb>.Rows["item"] = item;
        var line = new StoreFrontOrderItem { StoreFrontItemID = "item", Quantity = 1 };
        var lines = new List<StoreFrontOrderItem> { line };
        string key = MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORE_ITEMS_FORMAT_KEY, "org");
        async Task Buy(string order)
        {
            DbCRUD<StoreFrontOrderDb>.Rows[order] = new() { StatusState = "created" };
            MemcachedStore.Cache[key] = item.NumberOnHand;
            await new ProcessOrder(order, lines, null).DoItAsync();
        }
        await Buy("plain");
        Check(item.NumberOnHand == 1 && !MemcachedStore.Cache.ContainsKey(key), "Plain store purchase deducts one and invalidates cache");
        MemcachedStore.Cache[key] = 2;
        await new ProcessOrder("plain", lines, null).DoItAsync();
        Check(item.NumberOnHand == 1 && !MemcachedStore.Cache.ContainsKey(key), "Paid store retry does not deduct again and clears cache");
        item.InventoryFieldItems = new();
        await Buy("empty-matrix");
        Check(item.NumberOnHand == 0 && !MemcachedStore.Cache.ContainsKey(key), "Empty variant matrix follows plain inventory path and reaches zero");
        item.ManageInventory = false;
        item.NumberOnHand = 2;
        await Buy("unmanaged");
        Check(item.NumberOnHand == 2, "Unmanaged inventory is not decremented");
        item.ManageInventory = true;
        line.AttributeFields = new() { new() { Key = "Size", Value = "Small" } };
        item.InventoryFieldItems = new()
        {
            new() { NumberOnHand = 2, Fields = line.AttributeFields },
            new() { NumberOnHand = 3, Fields = new() { new() { Key = "Size", Value = "Large" } } }
        };
        await Buy("variant");
        Check(item.InventoryFieldItems[0].NumberOnHand == 1 && item.InventoryFieldItems[1].NumberOnHand == 3,
            "Variant purchase decrements only matching variant");
        Check(item.NumberOnHand == 4 && !MemcachedStore.Cache.ContainsKey(key), "Variant total is persisted and cache invalidated");
        await new ProcessOrder("variant", lines, null).DoItAsync();
        Check(item.NumberOnHand == 4, "Variant paid retry does not deduct twice");

        line.PrintOnDemand = new() { Variants = new() { ["printful"] = "123" } };
        long beforePod = item.NumberOnHand;
        long beforePodVariant = item.InventoryFieldItems[0].NumberOnHand;
        await Buy("pod-snapshot");
        Check(item.NumberOnHand == beforePod && item.InventoryFieldItems[0].NumberOnHand == beforePodVariant,
            "POD checkout snapshot bypasses local inventory even after catalog changes");
        line.PrintOnDemand = null;

        var session = new ActiveClassDb { ClassID = "class", AvailableCapacity = 2, MaxCapacity = 2 };
        DbCRUD<ActiveClassDb>.Rows["session"] = session;
        DbCRUD<SignupOrderDb>.Rows["signup"] = new() { StatusState = "created" };
        var signupLines = new List<SignupOrderItem> { new() { ActiveClassID = "session", Quantity = 1 } };
        string classKey = MemcachedStore.GetCacheKey(MemcachedStore.ACTIVE_CLASSES_FORMAT_KEY, "class");
        MemcachedStore.Cache[MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_INFO_RESPONSE_FORMAT_KEY, "signup")] = 1;
        MemcachedStore.Cache[classKey] = 2;
        await new ProcessSignupOrder("signup", signupLines, null).DoItAsync();
        Check(!MemcachedStore.Cache.ContainsKey(MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_INFO_RESPONSE_FORMAT_KEY, "signup")), "Paid class clears stale order status before receipt generation");
        Check(session.AvailableCapacity == 1 && session.MaxCapacity == 2, "Class purchase reduces available capacity only");
        Check(!MemcachedStore.Cache.ContainsKey(classKey), "Class purchase clears cache");
        MemcachedStore.Cache[MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_INFO_RESPONSE_FORMAT_KEY, "signup")] = 1;
        MemcachedStore.Cache[classKey] = 2;
        await new ProcessSignupOrder("signup", signupLines, null).DoItAsync();
        Check(session.AvailableCapacity == 1 && !MemcachedStore.Cache.ContainsKey(classKey), "Class paid retry does not consume seats and repairs cache");
        DbCRUD<SignupOrderDb>.Rows["signup2"] = new() { StatusState = "created" };
        await new ProcessSignupOrder("signup2", signupLines, null).DoItAsync();
        Check(session.AvailableCapacity == 0, "Second class purchase exhausts available seats");
        Console.WriteLine($"{checks} store/class purchase flow checks passed; no external services called.");
    }
}
