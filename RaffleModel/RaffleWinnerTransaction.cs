using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Raffle.Model
{
    public static class RaffleWinnerTransaction
    {
        public static bool Eligible(RaffleTicket ticket, string eventID, string prizeID, bool prizeLevel) =>
            ticket != null && ticket.EventID == eventID &&
            ticket.StatusState == StatusStateType.StatusToString(StatusStateType.Type.Paid) &&
            (prizeLevel ? ticket.PrizeID == prizeID : string.IsNullOrWhiteSpace(ticket.PrizeID));

        public static TransactWriteItemsRequest Build(RaffleDrawingDb drawing, RafflePrizeDb prize, bool prizeLevel)
        {
            if (prize.AvailableQuantity <= 0 || prize.EventID != drawing.EventID || prize.RafflePrizeID != drawing.RafflePrizeID)
                throw new InvalidOperationException("Prize is not available for this drawing.");
            // A stable drawing ID protects against repeat wins even if legacy fulfillment
            // rewrites the ticket's status. Existing historical wins are excluded by the caller.
            drawing.RaffleDrawingID = "ticket-win-" + drawing.RaffleTicketID;
            var remaining = prize.AvailableQuantity - 1;
            var ticketValues = new Dictionary<string, AttributeValue> {
                [":event"] = new AttributeValue(drawing.EventID),
                [":paid"] = new AttributeValue(StatusStateType.StatusToString(StatusStateType.Type.Paid)),
                [":winner"] = new AttributeValue(StatusStateType.StatusToString(StatusStateType.Type.Winner)),
                [":prize"] = new AttributeValue(prizeLevel ? drawing.RafflePrizeID : "")
            };
            if (!prizeLevel) { ticketValues[":legacy"] = new AttributeValue(DefaultValue.EMPTY_STRING); ticketValues[":nullType"] = new AttributeValue("NULL"); }
            return new TransactWriteItemsRequest { ClientRequestToken = Guid.NewGuid().ToString(), TransactItems = new List<TransactWriteItem> {
                new TransactWriteItem { Update = new Amazon.DynamoDBv2.Model.Update {
                    TableName = "RaffleTicket", Key = new() { ["RaffleTicketID"] = new AttributeValue(drawing.RaffleTicketID) },
                    UpdateExpression = "SET StatusState = :winner",
                    ConditionExpression = "EventID = :event AND StatusState = :paid AND " +
                        (prizeLevel ? "PrizeID = :prize" : "(attribute_not_exists(PrizeID) OR attribute_type(PrizeID, :nullType) OR PrizeID = :prize OR PrizeID = :legacy)"),
                    ExpressionAttributeValues = ticketValues
                }},
                new TransactWriteItem { Update = new Amazon.DynamoDBv2.Model.Update {
                    TableName = "RafflePrize", Key = new() { ["RafflePrizeID"] = new AttributeValue(prize.RafflePrizeID) },
                    UpdateExpression = "SET AvailableQuantity = :remaining" + (remaining == 0 ? ", StatusState = :closed" : ""),
                    ConditionExpression = "EventID = :event AND AccountID = :owner AND AvailableQuantity = :expected",
                    ExpressionAttributeValues = PrizeValues(prize, remaining)
                }},
                new TransactWriteItem { Put = new Put {
                    TableName = "RaffleDrawing",
                    Item = Document.FromJson(JsonConvert.SerializeObject(drawing)).ToAttributeMap(),
                    ConditionExpression = "attribute_not_exists(RaffleDrawingID)"
                }}
            }};
        }
        private static Dictionary<string, AttributeValue> PrizeValues(RafflePrizeDb prize, long remaining)
        {
            var values = new Dictionary<string, AttributeValue> {
                [":event"] = new AttributeValue(prize.EventID), [":owner"] = new AttributeValue(prize.AccountID),
                [":expected"] = new AttributeValue { N = prize.AvailableQuantity.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                [":remaining"] = new AttributeValue { N = remaining.ToString(System.Globalization.CultureInfo.InvariantCulture) }
            };
            if (remaining == 0) values[":closed"] = new AttributeValue(StatusStateType.StatusToString(StatusStateType.Type.Closed));
            return values;
        }
    }
}
