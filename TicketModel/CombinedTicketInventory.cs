using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Update = Amazon.DynamoDBv2.Model.Update;

namespace ScanPay.Ticket.Model
{
    public static class CombinedTicketInventory
    {
        public static TransactWriteItemsRequest Build(TicketOrderDb order, IList<TicketOrderItem> items, IDictionary<string, TicketTypeDb> types)
        {
            var writes = new List<TransactWriteItem>();
            foreach (var group in items.GroupBy(i => i.TicketTypeID))
            {
                var type = types[group.Key];
                long quantity = group.Aggregate(0L, (total, item) => checked(total + item.Quantity));
                if (quantity <= 0 || type.AccountID != order.PayeeAccountID || group.Any(i => i.EventID != type.EventID))
                    throw ResponseStatusFactory.Conflict("Invalid paid admission cart.");
                // Preserve the ticket channel's existing unlimited inventory convention.
                if (type.NumberOnHand <= 0 && type.MaxCapacity <= 0) continue;
                if (type.NumberOnHand < quantity) throw ResponseStatusFactory.Conflict("Insufficient admission inventory; fulfillment requires assistance.");
                writes.Add(new TransactWriteItem { Update = new Update {
                    TableName = "TicketType", Key = new() { ["TicketTypeID"] = new AttributeValue(group.Key) },
                    UpdateExpression = "SET NumberOnHand = NumberOnHand - :quantity",
                    ConditionExpression = "AccountID = :owner AND NumberOnHand >= :quantity",
                    ExpressionAttributeValues = new() { [":owner"] = new AttributeValue(order.PayeeAccountID),
                        [":quantity"] = new AttributeValue { N = quantity.ToString(CultureInfo.InvariantCulture) } }
                }});
            }
            writes.Add(new TransactWriteItem { Update = new Update {
                TableName = "TicketOrder", Key = new() { ["TicketOrderID"] = new AttributeValue(order.TicketOrderID) },
                UpdateExpression = "SET StatusState = :paid",
                ConditionExpression = "StatusState = :previous AND PayeeAccountID = :owner",
                ExpressionAttributeValues = new() { [":paid"] = new AttributeValue(StatusStateType.StatusToString(StatusStateType.Type.Paid)),
                    [":previous"] = new AttributeValue(order.StatusState), [":owner"] = new AttributeValue(order.PayeeAccountID) }
            }});
            if (writes.Count > 100) throw ResponseStatusFactory.BadRequest("Too many ticket types in this checkout.");
            return new TransactWriteItemsRequest { TransactItems = writes };
        }

        public static async Task ApplyAsync(TicketOrderDb order, IList<TicketOrderItem> items, ILambdaContext context)
        {
            if (StatusStateType.StringToStatus(order.StatusState) == StatusStateType.Type.Paid) return;
            var types = new Dictionary<string, TicketTypeDb>();
            foreach (string id in items.Select(i => i.TicketTypeID).Distinct())
                types[id] = await DbCRUD<TicketTypeDb>.ReadConsistentAsync(id, context)
                    ?? throw ResponseStatusFactory.NotFound("Paid admission ticket type was not found.");
            using var db = DbCRUD<TicketOrderDb>.DBClient(context);
            try { await db.TransactWriteItemsAsync(Build(order, items, types)); }
            catch (TransactionCanceledException)
            {
                var current = await DbCRUD<TicketOrderDb>.ReadConsistentAsync(order.TicketOrderID, context);
                if (current == null || StatusStateType.StringToStatus(current.StatusState) != StatusStateType.Type.Paid) throw;
            }
        }
    }
}
