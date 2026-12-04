using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Update = Amazon.DynamoDBv2.Model.Update;

namespace ScanPay.SponsorshipPackage.Model
{
    public interface ISponsorshipPurchaseStore
    {
        Task<SponsorshipPurchaseDb> ReadAsync(string orderID);
        Task<bool> ReserveAsync(SponsorshipPurchaseDb purchase, SponsorshipPackageDb package, EventDb eventRecord);
        Task SaveOutcomeAsync(SponsorshipPurchaseDb purchase);
        Task CompleteAsync(SponsorshipPurchaseDb purchase, TransactionAmountDb transaction);
    }

    /// <summary>Domain persistence. No processor calls or payment credentials belong here.</summary>
    public sealed class SponsorshipPurchaseStore : ISponsorshipPurchaseStore
    {
        private readonly IAmazonDynamoDB db;
        public List<SponsorshipReservationLine> Reservations { get; set; }
        public SponsorshipPurchaseStore(IAmazonDynamoDB db) => this.db = db;
        private static AttributeValue S(string value) => new AttributeValue { S = value };
        private static AttributeValue N(decimal value) => new AttributeValue { N = value.ToString(CultureInfo.InvariantCulture) };
        private static Dictionary<string, AttributeValue> Key(string orderID) => new() { ["OrderID"] = S(orderID) };
        private static Dictionary<string, AttributeValue> Attributes(object value) =>
            Document.FromJson(JsonConvert.SerializeObject(value, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore })).ToAttributeMap();

        public async Task UpdatePackageAsync(SponsorshipPackageDb snapshot, SponsorshipPackageDb changes)
        {
            var attributes = Attributes(changes);
            var names = new Dictionary<string, string>();
            var values = new Dictionary<string, AttributeValue> {
                [":remaining"] = N(snapshot.QuantityRemaining), [":capacity"] = N(snapshot.QuantityAvailable),
                [":organization"] = S(snapshot.AccountID), [":event"] = S(snapshot.EventID) };
            var sets = new List<string>();
            foreach (string name in new[] { "Price", "SponsorshipPackageType", "QuantityAvailable", "QuantityRemaining",
                "Available", "RequireAdditionalInfo", "CollectOrganizationName", "CollectContactInfo", "CollectLogo",
                "Name", "Label", "Icon", "Description", "IncludedAdmissions", "IncludedRaffleBundlesJson", "Benefits", "DisplayOrder" })
            {
                if (!attributes.TryGetValue(name, out var value)) continue;
                string index = sets.Count.ToString(CultureInfo.InvariantCulture);
                names["#f" + index] = name; values[":v" + index] = value;
                sets.Add("#f" + index + " = :v" + index);
            }
            try
            {
                await db.UpdateItemAsync(new UpdateItemRequest {
                    TableName = "SponsorshipPackage", Key = new() { ["SponsorshipPackageID"] = S(snapshot.SponsorshipPackageID) },
                    ConditionExpression = "QuantityRemaining = :remaining AND QuantityAvailable = :capacity AND AccountID = :organization AND EventID = :event",
                    UpdateExpression = "SET " + string.Join(", ", sets),
                    ExpressionAttributeNames = names, ExpressionAttributeValues = values });
            }
            catch (ConditionalCheckFailedException)
            {
                throw ScanPay.Utility.Model.ResponseStatusException.ResponseStatusFactory.Conflict("Package inventory changed. Refresh and retry the edit.");
            }
        }

        public async Task<SponsorshipPurchaseDb> ReadAsync(string orderID)
        {
            var response = await db.GetItemAsync(new GetItemRequest
            {
                TableName = "SponsorshipPurchase", Key = Key(orderID), ConsistentRead = true
            });
            return response.Item == null || response.Item.Count == 0 ? null :
                JsonConvert.DeserializeObject<SponsorshipPurchaseDb>(Document.FromAttributeMap(response.Item).ToJson());
        }

        public async Task<bool> ReserveAsync(SponsorshipPurchaseDb purchase, SponsorshipPackageDb package, EventDb eventRecord)
        {
            try
            {
                await db.TransactWriteItemsAsync(Reservations?.Count > 1
                    ? BuildMultiReservation(purchase, Reservations) : BuildReservation(purchase, package, eventRecord));
                return true;
            }
            catch (TransactionCanceledException ex) when
                (ex.CancellationReasons?.Exists(reason => reason.Code == "ConditionalCheckFailed") == true)
            {
                return false;
            }
        }

        public static TransactWriteItemsRequest BuildReservation(
            SponsorshipPurchaseDb purchase, SponsorshipPackageDb package, EventDb eventRecord)
        {
            // Compare the snapshot fields as well as stock. A concurrent package edit
            // cannot change the price, admissions, or ownership between quote and reserve.
            var request = new TransactWriteItemsRequest
            {
                TransactItems = new List<TransactWriteItem>
                {
                    new() { Put = new Put {
                        TableName = "SponsorshipPurchase", Item = Attributes(purchase),
                        ConditionExpression = "attribute_not_exists(OrderID)" } },
                    new() { Update = new Update {
                        TableName = "SponsorshipPackage",
                        Key = new() { ["SponsorshipPackageID"] = S(purchase.SponsorshipPackageID) },
                        UpdateExpression = "SET QuantityRemaining = QuantityRemaining - :quantity",
                        ConditionExpression = "Available = :available AND AccountID = :organization AND EventID = :event AND Price = :price AND IncludedAdmissions = :admissions AND QuantityAvailable = :capacity AND QuantityRemaining >= :quantity",
                        ExpressionAttributeValues = new() {
                            [":available"] = new AttributeValue { BOOL = true },
                            [":organization"] = S(purchase.OrganizationID), [":event"] = S(purchase.EventID),
                            [":price"] = N(purchase.UnitPrice), [":admissions"] = N(package.IncludedAdmissions),
                            [":capacity"] = N(package.QuantityAvailable), [":quantity"] = N(purchase.Quantity)
                        } } },
                    new() { ConditionCheck = new ConditionCheck {
                        TableName = "Event", Key = new() { ["EventID"] = S(purchase.EventID) },
                        ConditionExpression = "AccountID = :organization AND StatusState = :state AND (attribute_not_exists(EventEndDateTime) OR attribute_type(EventEndDateTime, :nullType) OR EventEndDateTime = :unsetEndDate OR EventEndDateTime > :now)",
                        ExpressionAttributeValues = new() {
                            [":organization"] = S(purchase.OrganizationID), [":state"] = S(eventRecord.StatusState),
                            [":nullType"] = S("NULL"), [":now"] = S(DateTime.UtcNow.ToString("o")),
                            [":unsetEndDate"] = S(DateTime.MinValue.ToString("o"))
                        } } }
                }
            };
            var reservation = request.TransactItems[1].Update;
            reservation.ConditionExpression += SponsorshipRaffleBenefits.Read(package.IncludedRaffleBundlesJson).Count == 0
                ? " AND (IncludedRaffleBundlesJson = :raffle OR attribute_not_exists(IncludedRaffleBundlesJson))"
                : " AND IncludedRaffleBundlesJson = :raffle";
            reservation.ExpressionAttributeValues[":raffle"] = S(package.IncludedRaffleBundlesJson ?? "[]");
            if (!string.IsNullOrWhiteSpace(purchase.ProviderOrderID))
            {
                // One approved provider order cannot fund multiple sponsorship orders,
                // including concurrent requests with different client UUIDs.
                request.TransactItems.Add(new TransactWriteItem { Put = new Put {
                    TableName = "SponsorshipPurchase",
                    Item = new() { ["OrderID"] = S("paypal:" + purchase.ProviderOrderID), ["PurchaseOrderID"] = S(purchase.OrderID) },
                    ConditionExpression = "attribute_not_exists(OrderID)" } });
            }
            return request;
        }

        public async Task SaveOutcomeAsync(SponsorshipPurchaseDb purchase)
        {
            // Only the request that reserved the order can store its initial outcome.
            await db.UpdateItemAsync(new UpdateItemRequest
            {
                TableName = "SponsorshipPurchase", Key = Key(purchase.OrderID),
                ConditionExpression = "RequestHash = :hash AND PaymentState = :processing",
                UpdateExpression = "SET PaymentState = :state, ResultJson = :result, PaymentJson = :payment, CompletionKey = :completion, LastUpdate = :updated",
                ExpressionAttributeValues = new() {
                    [":hash"] = S(purchase.RequestHash), [":processing"] = S("processing"),
                    [":state"] = S(purchase.PaymentState), [":result"] = S(purchase.ResultJson),
                    [":completion"] = S($"{purchase.AppName}#{purchase.Runway}#" + (purchase.PaymentState == "paid" ? "pending" : "reconciliation")),
                    [":payment"] = S(purchase.PaymentJson), [":updated"] = S(DateTime.UtcNow.ToString("o"))
                }
            });
        }

        public async Task<bool> SaveReconciledOutcomeAsync(SponsorshipPurchaseDb purchase)
        {
            try
            {
                await db.UpdateItemAsync(new UpdateItemRequest {
                    TableName = "SponsorshipPurchase", Key = Key(purchase.OrderID),
                    ConditionExpression = "RequestHash = :hash AND (PaymentState = :processing OR PaymentState = :unknown)",
                    UpdateExpression = "SET PaymentState = :state, ResultJson = :result, PaymentJson = :payment, CompletionKey = :key, LastUpdate = :updated",
                    ExpressionAttributeValues = new() {
                        [":hash"] = S(purchase.RequestHash), [":processing"] = S("processing"), [":unknown"] = S("requires_reconciliation"),
                        [":state"] = S(purchase.PaymentState), [":result"] = S(purchase.ResultJson), [":payment"] = S(purchase.PaymentJson),
                        [":key"] = S($"{purchase.AppName}#{purchase.Runway}#" + (purchase.PaymentState == "paid" ? "pending" : "reconciliation")), [":updated"] = S(DateTime.UtcNow.ToString("o")) }
                });
                return true;
            }
            catch (ConditionalCheckFailedException) { return false; }
        }

        // Conditional writes preserve drawn/winning tickets on completion retries.
        // The separate ID namespace also prevents collisions with a paid raffle cart.
        public static List<RaffleTicketDb> IncludedRaffleTickets(SponsorshipPurchaseDb purchase)
        {
            var benefits = SponsorshipRaffleBenefits.Scale(SponsorshipRaffleBenefits.Read(purchase.IncludedRaffleBundlesJson), 1);
            var sponsor = JsonConvert.DeserializeObject<EventSponsor>(purchase.SponsorJson ?? "null");
            var contact = JsonConvert.SerializeObject(new ContactInfo {
                AccountID = purchase.PayerAccountID, Email = purchase.Email,
                FirstName = sponsor?.ContactName ?? ""
            });
            var tickets = new List<RaffleTicketDb>();
            for (int lineIndex = 0; lineIndex < benefits.Count; lineIndex++)
            {
                var benefit = benefits[lineIndex];
                for (long entry = 0; entry < benefit.IncludedEntries; entry++)
                {
                    string id = RaffleTicketBundle.EntryID(purchase.OrderID + ":sponsorship", lineIndex, entry);
                    tickets.Add(new RaffleTicketDb {
                        RaffleTicketID = id, TicketNumber = "RFT-" + id,
                        EventID = purchase.EventID, PrizeID = benefit.PrizeID, OrderID = purchase.OrderID,
                        Price = 0, StatusState = ScanPay.Utility.Model.StatusStateType.StatusToString(ScanPay.Utility.Model.StatusStateType.Type.Paid),
                        ContactInfo = contact, PurchaseDate = purchase.CreateDate, LastUpdate = purchase.CreateDate,
                        Runway = purchase.Runway, Notes = "Included sponsorship bundle: " + benefit.BundleName
                    });
                }
            }
            return tickets;
        }

        private async Task IssueIncludedRaffleTicketsAsync(SponsorshipPurchaseDb purchase)
        {
            foreach (var batch in IncludedRaffleTickets(purchase).Chunk(20))
                await Task.WhenAll(batch.Select(ticket => IssueIncludedRaffleTicketAsync(purchase, ticket)));
        }

        private async Task IssueIncludedRaffleTicketAsync(SponsorshipPurchaseDb purchase, RaffleTicketDb ticket)
        {
                try
                {
                    await db.TransactWriteItemsAsync(new TransactWriteItemsRequest {
                        TransactItems = new List<TransactWriteItem> {
                            new() { ConditionCheck = new ConditionCheck {
                                TableName = "SponsorshipPurchase", Key = Key(string.IsNullOrEmpty(purchase.ParentOrderID) ? purchase.OrderID : purchase.ParentOrderID),
                                ConditionExpression = "PaymentState = :paid AND RequestHash = :hash",
                                ExpressionAttributeValues = new() { [":paid"] = S("paid"), [":hash"] = S(purchase.RequestHash) }
                            } },
                            new() { Put = new Put {
                                TableName = "RaffleTicket", Item = Attributes(ticket),
                                ConditionExpression = "attribute_not_exists(RaffleTicketID)"
                            } }
                        }
                    });
                }
                catch (TransactionCanceledException ex) when
                    (ex.CancellationReasons?.Count == 2 && ex.CancellationReasons[0].Code == "None" && ex.CancellationReasons[1].Code == "ConditionalCheckFailed")
                {
                    // Only an already-issued entry from this exact purchase is a successful replay.
                    var existing = await db.GetItemAsync(new GetItemRequest {
                        TableName = "RaffleTicket", Key = new() { ["RaffleTicketID"] = S(ticket.RaffleTicketID) }, ConsistentRead = true
                    });
                    if (existing.Item == null || !existing.Item.TryGetValue("OrderID", out var order) || order.S != purchase.OrderID ||
                        !existing.Item.TryGetValue("PrizeID", out var prize) || prize.S != ticket.PrizeID ||
                        !existing.Item.TryGetValue("EventID", out var parent) || parent.S != purchase.EventID)
                        throw;
                }
        }

        public async Task CompleteAsync(SponsorshipPurchaseDb purchase, TransactionAmountDb transaction)
        {
            if (MultiPackageCheckout.Purchases(purchase).Count > 1)
            {
                await CompleteManyAsync(purchase, transaction);
                return;
            }
            await IssueIncludedRaffleTicketsAsync(purchase);
            var sponsor = JsonConvert.DeserializeObject<EventSponsor>(purchase.SponsorJson ?? "null");
            if (sponsor != null) sponsor.Status = "paid";
            var entitlement = new SponsorshipAdmissionEntitlementDb
            {
                OrderID = purchase.OrderID, TransactionID = purchase.TransactionID,
                OrganizationID = purchase.OrganizationID, EventID = purchase.EventID,
                SponsorshipPackageID = purchase.SponsorshipPackageID, Email = purchase.Email,
                IncludedAdmissions = purchase.IncludedAdmissions, AdmissionsClaimed = 0
            };
            try
            {
                await db.TransactWriteItemsAsync(new TransactWriteItemsRequest
                {
                    TransactItems = new List<TransactWriteItem> {
                        new() { Update = new Update {
                            TableName = "SponsorshipPurchase", Key = Key(purchase.OrderID),
                            ConditionExpression = "PaymentState = :paid AND FulfillmentState = :pending",
                            UpdateExpression = "SET FulfillmentState = :complete, LastUpdate = :updated, SponsorJson = :sponsor",
                            ExpressionAttributeValues = new() { [":paid"] = S("paid"), [":pending"] = S("pending"),
                                [":complete"] = S("complete"), [":updated"] = S(DateTime.UtcNow.ToString("o")),
                                [":sponsor"] = S(JsonConvert.SerializeObject(sponsor)) }
                        } },
                        new() { Put = new Put { TableName = "SponsorshipAdmissionEntitlement", Item = Attributes(entitlement),
                            ConditionExpression = "attribute_not_exists(OrderID)" } },
                        new() { Put = new Put { TableName = "TransactionAmount", Item = Attributes(transaction),
                            ConditionExpression = "attribute_not_exists(TransactionID)" } }
                    }
                });
            }
            catch (TransactionCanceledException)
            {
                var existing = await ReadAsync(purchase.OrderID);
                if (existing?.PaymentState != "paid" || existing.FulfillmentState != "complete") throw;
                // Replays never reset AdmissionsClaimed or issue a second entitlement.
            }
        }

        public static TransactWriteItemsRequest BuildMultiReservation(SponsorshipPurchaseDb root, List<SponsorshipReservationLine> lines)
        {
            if (lines == null || lines.Count < 2 || lines.Count > 10 ||
                lines.Select(line => line.Purchase.SponsorshipPackageID).Distinct().Count() != lines.Count ||
                lines.Sum(line => line.Purchase.BaseAmount) != root.BaseAmount)
                throw new InvalidOperationException("Invalid multi-package reservation.");
            var transaction = new TransactWriteItemsRequest { TransactItems = new() {
                new() { Put = new Put { TableName = "SponsorshipPurchase", Item = Attributes(root),
                    ConditionExpression = "attribute_not_exists(OrderID)" } }
            } };
            var events = new HashSet<string>();
            foreach (var line in lines)
            {
                if (line.Purchase.OrganizationID != root.OrganizationID || line.Purchase.ParentOrderID != root.OrderID)
                    throw new InvalidOperationException("Sponsorship line ownership does not match its cart.");
                var reservation = BuildReservation(line.Purchase, line.Package, line.Event);
                transaction.TransactItems.Add(reservation.TransactItems[1]);
                if (events.Add(line.Purchase.EventID)) transaction.TransactItems.Add(reservation.TransactItems[2]);
            }
            if (!string.IsNullOrWhiteSpace(root.ProviderOrderID))
                transaction.TransactItems.Add(new TransactWriteItem { Put = new Put { TableName = "SponsorshipPurchase",
                    Item = new() { ["OrderID"] = S("paypal:" + root.ProviderOrderID), ["PurchaseOrderID"] = S(root.OrderID) },
                    ConditionExpression = "attribute_not_exists(OrderID)" } });
            return transaction;
        }

        private async Task CompleteManyAsync(SponsorshipPurchaseDb root, TransactionAmountDb accounting)
        {
            var lines = MultiPackageCheckout.Purchases(root);
            foreach (var line in lines) await IssueIncludedRaffleTicketsAsync(line);
            var transaction = BuildMultiCompletion(root, lines, accounting);
            try { await db.TransactWriteItemsAsync(transaction); }
            catch (TransactionCanceledException)
            {
                var current = await ReadAsync(root.OrderID);
                if (current?.PaymentState != "paid" || current.FulfillmentState != "complete") throw;
            }
        }

        public static TransactWriteItemsRequest BuildMultiCompletion(SponsorshipPurchaseDb root,
            List<SponsorshipPurchaseDb> lines, TransactionAmountDb accounting)
        {
            if (lines.Count < 2 || lines.Count > 10 || lines.Sum(line => line.BaseAmount) != root.BaseAmount ||
                lines.Any(line => line.ParentOrderID != root.OrderID || line.OrganizationID != root.OrganizationID))
                throw new InvalidOperationException("Invalid multi-package fulfillment.");
            var transaction = new TransactWriteItemsRequest { TransactItems = new() {
                new() { Update = new Update { TableName = "SponsorshipPurchase", Key = Key(root.OrderID),
                    ConditionExpression = "PaymentState = :paid AND FulfillmentState = :pending AND RequestHash = :hash",
                    UpdateExpression = "SET FulfillmentState = :complete, LastUpdate = :updated",
                    ExpressionAttributeValues = new() { [":paid"] = S("paid"), [":pending"] = S("pending"),
                        [":complete"] = S("complete"), [":hash"] = S(root.RequestHash), [":updated"] = S(DateTime.UtcNow.ToString("o")) } } },
                new() { Put = new Put { TableName = "TransactionAmount", Item = Attributes(accounting),
                    ConditionExpression = "attribute_not_exists(TransactionID)" } }
            } };
            // Replace the aggregate accounting row with one row per purchased package.
            // The first line retains the parent transaction ID and the one set of fees.
            transaction.TransactItems.RemoveAt(1);
            int lineIndex = 0;
            foreach (var line in lines)
            {
                var lineAccounting = JsonConvert.DeserializeObject<TransactionAmountDb>(JsonConvert.SerializeObject(accounting));
                lineAccounting.TransactionID = lineIndex == 0 ? root.OrderID : line.OrderID;
                lineAccounting.TransactionNumber = lineAccounting.TransactionID;
                lineAccounting.SourceID = line.SponsorshipPackageID;
                lineAccounting.CampaignID = line.CampaignID;
                lineAccounting.CampaignTypeID = line.EventID;
                lineAccounting.Campaign = line.PackageName;
                lineAccounting.Amount = line.BaseAmount + (lineIndex == 0 ? accounting.Amount - root.BaseAmount : 0);
                var giving = string.IsNullOrWhiteSpace(accounting.GivingRecord) ? new GivingRecord() :
                    JsonConvert.DeserializeObject<GivingRecord>(accounting.GivingRecord);
                giving.Amount = line.BaseAmount;
                if (lineIndex > 0)
                {
                    giving.TipAmount = 0;
                    giving.PayerCoverAmount = 0;
                    giving.PayerCoverFees = false;
                    giving.ProcessorFeeAmount = 0;
                    giving.ApplicationFeeAmount = 0;
                    giving.DiscountedPlatformFeeAmount = 0;
                    giving.ApplicationFeeAmountSave = 0;
                    giving.MarkupAmount = 0;
                    lineAccounting.ProcessorFeeAmount = 0;
                    lineAccounting.PlatformFeeAmount = 0;
                }
                lineAccounting.GivingRecord = JsonConvert.SerializeObject(giving);
                transaction.TransactItems.Add(new TransactWriteItem { Put = new Put { TableName = "TransactionAmount",
                    Item = Attributes(lineAccounting), ConditionExpression = "attribute_not_exists(TransactionID)" } });
                var sponsor = JsonConvert.DeserializeObject<EventSponsor>(line.SponsorJson ?? "null");
                if (sponsor != null)
                {
                    sponsor.GivingRecordID = lineAccounting.TransactionID;
                    line.SponsorJson = JsonConvert.SerializeObject(sponsor);
                }
                lineIndex++;
                line.PaymentState = "paid";
                line.FulfillmentState = "complete";
                line.NotificationSent = true; // The parent owns the one purchase confirmation.
                var entitlement = new SponsorshipAdmissionEntitlementDb { OrderID = line.OrderID,
                    TransactionID = root.TransactionID, OrganizationID = line.OrganizationID, EventID = line.EventID,
                    SponsorshipPackageID = line.SponsorshipPackageID, Email = root.Email,
                    IncludedAdmissions = line.IncludedAdmissions, AdmissionsClaimed = 0 };
                transaction.TransactItems.Add(new TransactWriteItem { Put = new Put { TableName = "SponsorshipPurchase",
                    Item = Attributes(line), ConditionExpression = "attribute_not_exists(OrderID)" } });
                transaction.TransactItems.Add(new TransactWriteItem { Put = new Put { TableName = "SponsorshipAdmissionEntitlement",
                    Item = Attributes(entitlement), ConditionExpression = "attribute_not_exists(OrderID)" } });
            }
            return transaction;
        }

        public async Task<bool> AcquireCompletionAsync(string orderID, string leaseID, long now)
        {
            try
            {
                await db.UpdateItemAsync(new UpdateItemRequest
                {
                    TableName = "SponsorshipPurchase", Key = Key(orderID),
                    ConditionExpression = "PaymentState = :paid AND (attribute_not_exists(CompletionLeaseUntil) OR CompletionLeaseUntil < :now)",
                    UpdateExpression = "SET CompletionLeaseID = :lease, CompletionLeaseUntil = :until",
                    ExpressionAttributeValues = new() { [":paid"] = S("paid"), [":now"] = N(now),
                        [":lease"] = S(leaseID), [":until"] = N(now + 900) }
                });
                return true;
            }
            catch (ConditionalCheckFailedException) { return false; }
        }

        public Task FinishCompletionAsync(SponsorshipPurchaseDb purchase, string leaseID) => db.UpdateItemAsync(new UpdateItemRequest
        {
            TableName = "SponsorshipPurchase", Key = Key(purchase.OrderID),
            ConditionExpression = "CompletionLeaseID = :lease AND FulfillmentState = :complete",
            UpdateExpression = "SET CompletionKey = :key, NotificationSent = :sent REMOVE CompletionLeaseID, CompletionLeaseUntil",
            ExpressionAttributeValues = new() { [":lease"] = S(leaseID), [":complete"] = S("complete"),
                [":key"] = S($"{purchase.AppName}#{purchase.Runway}#complete"), [":sent"] = new AttributeValue { BOOL = true } }
        });

        public Task ReleaseCompletionAsync(string orderID, string leaseID) => db.UpdateItemAsync(new UpdateItemRequest
        {
            TableName = "SponsorshipPurchase", Key = Key(orderID),
            ConditionExpression = "CompletionLeaseID = :lease",
            UpdateExpression = "REMOVE CompletionLeaseID, CompletionLeaseUntil",
            ExpressionAttributeValues = new() { [":lease"] = S(leaseID) }
        });

        public Task TouchRecoveryAsync(string orderID) => db.UpdateItemAsync(new UpdateItemRequest
        {
            TableName = "SponsorshipPurchase", Key = Key(orderID),
            ConditionExpression = "attribute_exists(OrderID)",
            UpdateExpression = "SET LastUpdate = :updated",
            ExpressionAttributeValues = new() { [":updated"] = S(DateTime.UtcNow.ToString("o")) }
        });
    }
}
