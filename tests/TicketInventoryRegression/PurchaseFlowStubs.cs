using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
namespace Newtonsoft.Json { public static class JsonConvert { public static string SerializeObject(object value) => ""; } }
namespace ScanPay.Notification.Model { }
namespace ScanPay.Account.Model
{
    public static class AccountOperation { public static Task CreateMessageAsync(string from, string to, string title, string body, ILambdaContext context) => throw new Exception("Unexpected notification"); }
}
namespace ScanPay.Utility.Model { public static class AppConfigSettings { public const string MASTER_ACCOUNT_ID = "master"; } }
namespace ScanPay.DataModel.Model
{
    public class NamedAddress { }
    public class StoreFrontOrder { }
    public class StoreFrontOrderDb : TicketOrderDb { public NamedAddress Address { get; set; } public string StoreFrontOrderNumber { get; set; } }
    public class PrintOnDemandProduct { public Dictionary<string, string> Variants { get; set; } = new(); }
    public class StoreFrontOrderItem { public PrintOnDemandProduct PrintOnDemand { get; set; } public string StoreFrontItemID { get; set; } public string StoreFrontID { get; set; } public long Quantity { get; set; } public decimal Price { get; set; } public List<KeyValue> AttributeFields { get; set; } }
    public class StoreFrontItemDb { public string StoreFrontItemID { get; set; } public string AccountID { get; set; } public string StoreFrontID { get; set; } public string Name { get; set; } public bool ManageInventory { get; set; } public long NumberOnHand { get; set; } public DateTime LastUpdate { get; set; } public List<StoreInventoryFieldItem> InventoryFieldItems { get; set; } }
    public class StoreFrontDb { public string AccountID { get; set; } public string CampaignID { get; set; } public string Name { get; set; } }
    public class KeyValue { public string Key { get; set; } public string Value { get; set; } }
    public class StoreInventoryFieldItem { public long NumberOnHand { get; set; } public long Threshold { get; set; } public List<KeyValue> Fields { get; set; } }
    public class SignupOrder { }
    public class SignupOrderDb : TicketOrderDb { }
    public class SignupOrderItem { public string ActiveClassID { get; set; } public string ClassID { get; set; } public long Quantity { get; set; } public decimal Price { get; set; } }
    public class ActiveClassDb { public string ClassID { get; set; } public long AvailableCapacity { get; set; } public long MaxCapacity { get; set; } public DateTime LastUpdate { get; set; } }
    public class ClassDb { public string CampaignID { get; set; } }
}
namespace ScanPay.Store.Model
{
    public class CampaignOrderInfo { public string StoreName { get; set; } public string CampaignID { get; set; } public string CampaignName { get; set; } public string CampaignType { get; set; } public decimal TotalAmount { get; set; } public List<StoreFrontOrderItem> Items { get; set; } }
    public static class StoreOperation
    {
        public static bool CompareKeyValues(List<KeyValue> a, List<KeyValue> b, ILambdaContext context) => a.Count == b.Count && a.All(x => b.Any(y => x.Key == y.Key && x.Value == y.Value));
        public static Task UpdateStoreItemInventoryAsync(string owner, string id, List<StoreInventoryFieldItem> inventory, ILambdaContext context)
        {
            var row = DbCRUD<StoreFrontItemDb>.Rows[id]; row.InventoryFieldItems = inventory;
            row.NumberOnHand = StoreInventoryQuantity.Remaining(row.NumberOnHand, inventory); return Task.CompletedTask;
        }
        public static Task<string> GenerateOrderNumberAsync(string id, ILambdaContext context) => Task.FromResult("STORE-" + id);
    }
}
namespace ScanPay.Class.Model
{
    public class CampaignClassSignupOrderInfo { public string CampaignID { get; set; } public string CampaignName { get; set; } public string CampaignType { get; set; } public decimal TotalAmount { get; set; } public List<SignupOrderItem> Items { get; set; } }
    public static class ClassOperation { public static Task<string> GenerateOrderNumberAsync(string id, ILambdaContext context) => Task.FromResult("CLASS-" + id); }
}
