// Narrow in-memory service doubles for executing the real ProcessTicketOrder flow.
// This test project links the production source and does not contact AWS or Memcached.
using System.Linq.Expressions;

namespace Amazon.Lambda.Core { public interface ILambdaContext { } }
namespace ScanPay.DataModel.Model
{
    public class TicketOrder { }
    public class SponsorshipCheckout { public string CartChannel { get; set; } }
    public class TicketOrderDb
    {
        public SponsorshipCheckout SponsorshipCheckout { get; set; }
        public string StatusState { get; set; }
        public string OrderNumber { get; set; }
        public string Email { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime LastUpdate { get; set; }
    }
    public class TicketTypeDb
    {
        public string AccountID { get; set; }
        public long NumberOnHand { get; set; }
        public long MaxCapacity { get; set; }
        public DateTime LastUpdate { get; set; }
    }
    public class TicketOrderItem
    {
        public string TicketTypeID { get; set; }
        public string EventID { get; set; }
        public long Quantity { get; set; }
        public decimal Price { get; set; }
    }
    public class EventDb { public string CampaignID { get; set; } }
    public class CampaignDb { public string CampaignName { get; set; } }
    public class OfferingDb { }
}
namespace ScanPay.Ticket.Model
{
    public class CampaignTicketOrderInfo
    {
        public string CampaignID { get; set; }
        public string CampaignName { get; set; }
        public string CampaignType { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ScanPay.DataModel.Model.TicketOrderItem> Items { get; set; }
    }
    public static class CombinedTicketInventory { public static Task ApplyAsync(ScanPay.DataModel.Model.TicketOrderDb order, List<ScanPay.DataModel.Model.TicketOrderItem> items, Amazon.Lambda.Core.ILambdaContext context) => throw new Exception("Sponsorship is outside this regression fixture"); }
    public static class TicketOperation
    {
        public static Task<string> GenerateOrderNumberAsync(string id, Amazon.Lambda.Core.ILambdaContext context) => Task.FromResult("EV-" + id);
    }
}
namespace ScanPay.Utility.Model
{
    public static class DbCRUD<T> where T : class
    {
        public static readonly Dictionary<string, T> Rows = new();
        public static bool FailUpdate;
        public static T Read(string id, Amazon.Lambda.Core.ILambdaContext context) => Rows.GetValueOrDefault(id);
        public static Task<T> ReadConsistentAsync(string id, Amazon.Lambda.Core.ILambdaContext context) => ReadAsync(id, context);
        public static Task<T> ReadAsync(string id, Amazon.Lambda.Core.ILambdaContext context) => Task.FromResult(Read(id, context));
        public static Task UpdateAsync(object id, Amazon.Lambda.Core.ILambdaContext context, Expression<Func<T>> put)
        {
            if (FailUpdate) throw new InvalidOperationException("Database unavailable");
            // Apply only explicitly assigned fields, matching DbCRUD's partial update contract.
            var values = put.Compile()();
            foreach (var binding in ((MemberInitExpression)put.Body).Bindings)
            {
                var property = typeof(T).GetProperty(binding.Member.Name);
                property.SetValue(Rows[(string)id], property.GetValue(values));
            }
            return Task.CompletedTask;
        }
    }
    public static class MemcachedStore
    {
        public const string ORGANIZATION_STORE_ITEMS_FORMAT_KEY = "store-items-{0}";
        public const string CLASS_ORDER_INFO_RESPONSE_FORMAT_KEY = "class-order-{0}";
        public const string ACTIVE_CLASSES_FORMAT_KEY = "active-classes-{0}";
        public const string ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY = "organization-event-ticket-types-{0}";
        public static readonly Dictionary<string, long> Cache = new();
        public static readonly List<long> DeletedAtStock = new();
        public static string GetCacheKey(string format, string id) => string.Format(format, id);
        public static bool Delete(string key, Amazon.Lambda.Core.ILambdaContext context)
        {
            DeletedAtStock.Add(DbCRUD<ScanPay.DataModel.Model.TicketTypeDb>.Rows["early"].NumberOnHand);
            return Cache.Remove(key);
        }
    }
    public static class FormatValue
    {
        public static bool NotNull(object value) => value != null;
        public static bool NotEmptyValue(string value) => !string.IsNullOrWhiteSpace(value);
    }
    public static class DefaultValue { public static DateTime UtcNow() => DateTime.UtcNow; }
    public static class StatusStateType
    {
        public enum Type { Created, Paid }
        public static Type StringToStatus(string value) => value == "paid" ? Type.Paid : Type.Created;
        public static string StatusToString(Type value) => value.ToString().ToLowerInvariant();
    }
    public static class QRCodeTypes
    {
        public enum Type { Campaign, Offering }
        public static string TypeToString(Type value, Amazon.Lambda.Core.ILambdaContext context) => value.ToString();
    }
}
