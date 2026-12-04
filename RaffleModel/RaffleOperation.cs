using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Raffle.Model
{
    public class RaffleOperation : BaseLambdaClass
    {
        public static async Task<bool> IsActiveRaffleAsync(string eventID, ILambdaContext context)
        {
            bool isActive = false;

            if (FormatValue.NotEmptyValue(eventID))
            {
                EventDb eventDb = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                if (FormatValue.NotNull(eventDb))
                {
                    isActive = ((StatusStateType.StringToStatus(eventDb.StatusState) == StatusStateType.Type.Open) ||
                                (StatusStateType.StringToStatus(eventDb.StatusState) == StatusStateType.Type.Created) ||
                                (StatusStateType.StringToStatus(eventDb.StatusState) == StatusStateType.Type.Running));
                }
            }

            return isActive;
        }

        public static async Task ThrowIfNotAllowAsync(string eventID, ILambdaContext context) 
        {
            if(FormatValue.NotEmptyValue(eventID)) 
            {
                EventDb dbRaffleEvent = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                if (FormatValue.NotNull(dbRaffleEvent)) 
                {
                    if((dbRaffleEvent.EventDateTime < DateTime.UtcNow) || (StatusStateType.StringToStatus(dbRaffleEvent.StatusState)== StatusStateType.Type.Closed))
                    {
                        throw ResponseStatusFactory.Forbidden($"This raffle event is closed.  Update or drawing is not allow.");
                    }
                }
            }
        }

        public static async Task UpdateRafflePrizeAsync(string accountID, string eventID, string rafflePrizeID, UpdateRafflePrizeRequest request, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(request))
                {
                    await ThrowIfNotAllowAsync(eventID, context);

                    // does the default store exists?
                    RafflePrizeDb dbRafflePrize = await DbCRUD<RafflePrizeDb>.ReadAsync(rafflePrizeID, context);
                    if (FormatValue.NotNull(dbRafflePrize))
                    {
                        RafflePrize prize = request.RafflePrize;
                        if (FormatValue.NotNull(prize))
                        {
                            string imageUrl = dbRafflePrize.ImageUrl;
                            if (ChannelImageSource.HasSource(prize.base64Image, prize.ImageUri))
                            {
                                imageUrl = await UploadRafflePrizeImageAsync(accountID, rafflePrizeID, prize.base64Image, context, prize.ImageUri);
                            }

                            await DbCRUD<RafflePrizeDb>.UpdateAsync(rafflePrizeID, context, put: () =>
                                new RafflePrizeDb
                                {
                                    Name = FormatValue.NotEmptyValue(prize.Name) ? prize.Name : dbRafflePrize.Name,
                                    Description = FormatValue.NotEmptyValue(prize.Description) ? prize.Description : dbRafflePrize.Description,
                                    ImageUrl = FormatValue.NotEmptyValue(imageUrl) ? imageUrl : dbRafflePrize.ImageUrl,
                                    AccountID = FormatValue.NotEmptyValue(accountID) ? accountID : dbRafflePrize.AccountID,
                                    EventID = FormatValue.NotEmptyValue(eventID) ? eventID : dbRafflePrize.EventID,
                                    Disclaimer = FormatValue.NotEmptyValue(prize.Disclaimer) ? prize.Disclaimer : dbRafflePrize.Disclaimer,
                                    PrizeValue = prize.PrizeValue > 0 ? prize.PrizeValue : dbRafflePrize.PrizeValue,
                                    Quantity = prize.Quantity > 0 ? prize.Quantity : dbRafflePrize.Quantity,
                                    AvailableQuantity = prize.Quantity > 0 ? prize.Quantity : dbRafflePrize.Quantity,
                                    SponsoredBy = FormatValue.NotEmptyValue(prize.SponsoredBy) ? prize.SponsoredBy : dbRafflePrize.SponsoredBy,
                                    VideoUrl = prize.VideoUrl,
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                            await RefreshRafflePrizesCacheAsync(eventID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("RaffleOperation::UpdateRafflePrize", ex, context);
                throw;
            }
        }

        public static async Task<string> UploadRafflePrizeImageAsync(string accountID, string rafflePrizeID, string base64Image, ILambdaContext context, string imageUri = "")
        {
            return await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.RafflePrize), rafflePrizeID, base64Image, imageUri, context);
        }

        public static async Task<bool> RafflePrizeExistsAsync(string eventID, string name, ILambdaContext context)
        {
            List<RafflePrize> prizes = await GetRafflePrizesAsync(eventID, context);
            RafflePrize prize = prizes.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(prize);
        }

        public static async Task<string> CreateRafflePrizeAsync(string accountID, string eventID, CreateRafflePrizeRequest request, ILambdaContext context)
        {
            string prizeID = "";
            try
            {
                if (FormatValue.NotNull(request))
                {
                    await ThrowIfNotAllowAsync(eventID, context);

                    RafflePrize prize = request.RafflePrize;
                    if (FormatValue.NotNull(prize))
                    {
                        if (await RafflePrizeExistsAsync(eventID, prize.Name, context))
                        {
                            throw ResponseStatusFactory.Conflict($"A prize named {prize.Name} already exist!");
                        }
                        else
                        {
                            prizeID = FormatValue.NewID();
                            RafflePrizeDb dbPrize = new RafflePrizeDb()
                            {
                                Description = prize.Description,
                                AccountID = accountID,
                                EventID = eventID,
                                Disclaimer = prize.Disclaimer,
                                SponsoredBy = prize.SponsoredBy,
                                Name = prize.Name,
                                RafflePrizeID = prizeID,
                                PrizeValue = prize.PrizeValue,
                                Quantity = prize.Quantity,
                                AvailableQuantity = prize.Quantity,
                                ImageUrl = await UploadRafflePrizeImageAsync(accountID, prizeID, prize.base64Image, context, prize.ImageUri),
                                Runway = GetAlias(context),
                                VideoUrl = prize.VideoUrl
                            };

                            await DbCRUD<RafflePrizeDb>.CreateAsync(dbPrize, context);
                            await RefreshRafflePrizesCacheAsync(eventID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("RaffleOperation::CreateRafflePrizeAsync", ex, context);
                throw;
            }

            return prizeID;
        }

        public static async Task<List<RafflePrize>> GetRafflePrizesAsync(string eventID, ILambdaContext context, bool useCache = true)
        {
            List<RafflePrize> prizes = null;
            try
            {
                if (FormatValue.NotEmptyValue(eventID))
                {
                    if (useCache)
                    {
                        prizes = MemcachedStore.Get<List<RafflePrize>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.EVENT_PRIZES_FORMAT_KEY, eventID), context);
                    }

                    if (FormatValue.IsNull(prizes))
                    {
                        prizes = new List<RafflePrize>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_EventID", new AttributeValue(eventID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "RafflePrize",
                            IndexName = "EventID-index",
                            KeyConditionExpression = "EventID = :v_EventID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<RafflePrizeDb> prizeDbs = DbCRUD<RafflePrizeDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(prizeDbs))
                        {
                            await foreach (RafflePrizeDb prizeDb in prizeDbs)
                            {
                                prizes.Add(RafflePrizeFromDb(prizeDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(prizes))
                                {
                                    if (prizes.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<RafflePrize>>(MemcachedStore.GetCacheKey(MemcachedStore.EVENT_PRIZES_FORMAT_KEY, eventID), prizes, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("RaffleOperation::GetRafflePrizes", ex, context);
                throw;
            }

            return prizes;
        }

        public static async Task<List<RafflePrize>> GetRafflePrizesByStatusAsync(string eventID, string statusState, ILambdaContext context, bool useCache = true)
        {
            List<RafflePrize> statusPrizes = null;
            try
            {
                if (FormatValue.NotEmptyValue(eventID))
                {
                    List<RafflePrize> prizes = await GetRafflePrizesAsync(eventID, context, useCache);
                    foreach (RafflePrize prize in prizes)
                    {
                        // only show open prizes
                        if (FormatValue.NotEmptyValue(statusState))
                        {
                            if (FormatValue.IsEqual(statusState, prize.StatusState))
                            {
                                prizes.Add(prize);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("RaffleOperation::GetRafflePrizesByStatus", ex, context);
                throw;
            }

            return statusPrizes;
        }

        public static async Task<RafflePrize> GetRafflePrizeAsync(string eventID, string rafflePrizeID, ILambdaContext context, bool useCache = true)
        {
            RafflePrize prize = null;

            List<RafflePrize> prizes = await GetRafflePrizesAsync(eventID, context, useCache);
            if (FormatValue.NotNull(prizes))
            {
                prize = prizes.Find(item => FormatValue.IsEqual(item.RafflePrizeID, rafflePrizeID));
            }

            return prize;
        }

        public static async Task RemoveRafflePrizeAsync(string eventID, string rafflePrizeID, ILambdaContext context)
        {
            try
            {
                await ThrowIfNotAllowAsync(eventID, context);

                EventDb dbEvent = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                if (FormatValue.NotNull(dbEvent))
                {
                    if (dbEvent.Display)
                    {
                        throw ResponseStatusFactory.Forbidden($"Raffle is open! Removing a prize from an open event is not allow.");
                    }
                }

                if (FormatValue.NotEmptyValue(rafflePrizeID))
                {
                    RafflePrizeDb dbPrize = await DbCRUD<RafflePrizeDb>.ReadAsync(rafflePrizeID, context);
                    if (FormatValue.NotNull(dbPrize))
                    {
                        await DbCRUD<RafflePrizeDb>.DeleteAsync(rafflePrizeID, context);
                        await RefreshRafflePrizesCacheAsync(eventID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("RaffleOperation::RemoveRafflePrize", ex, context);
                throw;
            }
        }

        public static async Task RefreshRafflePrizesCacheAsync(string eventID, ILambdaContext context, bool checkCacheExists=true)
        {
            // update cache
            List<RafflePrize> prizes = null;

            if (FormatValue.NotEmptyValue(eventID))
            {
                if (checkCacheExists)
                {
                    prizes = MemcachedStore.Get<List<RafflePrize>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.EVENT_PRIZES_FORMAT_KEY, eventID), context);
                }

                if (FormatValue.NotNull(prizes) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    prizes = await GetRafflePrizesAsync(eventID, context, false);

                    if (prizes.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<RafflePrize>>(MemcachedStore.GetCacheKey(MemcachedStore.EVENT_PRIZES_FORMAT_KEY, eventID), prizes, context);
                    }
                }
            }
        }

        public static RafflePrize RafflePrizeFromDb(RafflePrizeDb dbRafflePrize, ILambdaContext context)
        {
            RafflePrize prize = null;

            if (FormatValue.NotNull(dbRafflePrize))
            {
                prize = new RafflePrize()
                {
                    Description = dbRafflePrize.Description,
                    Disclaimer = dbRafflePrize.Disclaimer,
                    ImageUrl = dbRafflePrize.ImageUrl,
                    Name = dbRafflePrize.Name,
                    PrizeValue = dbRafflePrize.PrizeValue,
                    Quantity = dbRafflePrize.Quantity,
                    AvailableQuantity = dbRafflePrize.AvailableQuantity,
                    RafflePrizeID = dbRafflePrize.RafflePrizeID,
                    SponsoredBy = dbRafflePrize.SponsoredBy,
                    AccountID = dbRafflePrize.AccountID,
                    EventID = dbRafflePrize.EventID,
                    VideoUrl = dbRafflePrize.VideoUrl
                };
            }

            return prize;
        }

        protected static WriteRequest TicketToRequest(ContactInfo contactInfo, RaffleTicket ticket)
        {
            WriteRequest writeRequest = null;

            if (FormatValue.NotNull(contactInfo) && FormatValue.NotNull(ticket))
            {
                writeRequest = new WriteRequest
                {
                    PutRequest = new PutRequest
                    {
                        Item = new Dictionary<string, AttributeValue>
                        {
                            { "RaffleTicketID", new AttributeValue { S = ticket.RaffleTicketID } },
                            { "TicketNumber", new AttributeValue { S = ticket.TicketNumber } },
                            { "EventID", new AttributeValue { S = ticket.EventID } },
                            { "OrderID", new AttributeValue { S = ticket.OrderID } },
                            { "PrizeID", new AttributeValue { S = ticket.PrizeID } },
                            { "Price", new AttributeValue { N = ticket.Price.ToString() } },
                            { "StatusState", new AttributeValue { S = ticket.StatusState } },
                            { "PurchaseDate", new AttributeValue { S = ticket.PurchaseDate.ToString("yyyy-MM-ddTHH:mm:ssZ") } },
                            { "ContactInfo", new AttributeValue { S = FormatValue.NotNull(contactInfo) ? JsonConvert.SerializeObject(contactInfo) : "" } },
                        }
                    }
                };
            }

            return writeRequest;
        }

        protected static List<WriteRequest> RaffleTicketsToWriteRequests(ContactInfo contactInfo, List<RaffleTicket> tickets)
        {
            List<WriteRequest> writeRequests = new List<WriteRequest>();

            foreach (var ticket in tickets)
            {
                writeRequests.Add(TicketToRequest(contactInfo, ticket));
            }

            return writeRequests;
        }


        // call after payment is received - convert order tickets to paid tickes and add them for drawing
        protected static async Task AddPaidRaffleTicketsAsync(ContactInfo contactInfo, List<RaffleTicket> tickets, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(contactInfo) && FormatValue.NotNull(tickets))
                {
                    if (tickets.Count > 0)
                    {
                        var client = DbCRUD<RaffleTicketDb>.DBClient(context);

                        // Prepare batch items
                        var batchItems = RaffleTicketsToWriteRequests(contactInfo, tickets);

                        // DynamoDB accepts at most 25 writes per batch. Do not mark the
                        // order fulfilled while throttled entries remain unprocessed.
                        await RaffleEntryWriter.WriteAsync(batchItems,
                            request => client.BatchWriteItemAsync(request));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("RaffleOperation::AddPaidRaffleTickets", ex, context);
                throw;
            }
        }

        // create the actual tickets when order is paid
        public static async Task CreateOrderTicketsAsync(string orderID, ILambdaContext context)
        {
            RaffleTicketOrderDb dbOrder = await DbCRUD<RaffleTicketOrderDb>.ReadAsync(orderID, context);
            if (FormatValue.NotNull(dbOrder))
            {
                List<RaffleTicket> tickets = new List<RaffleTicket>();
                List<RaffleEventTicket> orderEventTickets = dbOrder.EventTickets;
                bool orderAlreadyPaid = StatusStateType.StringToStatus(dbOrder.StatusState) == StatusStateType.Type.Paid;
                bool ticketsAlreadyCreated = FormatValue.NotNull(orderEventTickets) && orderEventTickets.Count > 0;

                if (ticketsAlreadyCreated)
                {
                    foreach (RaffleEventTicket eventTicket in orderEventTickets)
                    {
                        if (FormatValue.IsNull(eventTicket.Tickets) || eventTicket.Tickets.Count < eventTicket.Quantity)
                        {
                            ticketsAlreadyCreated = false;
                            break;
                        }
                    }
                }

                if (orderAlreadyPaid && ticketsAlreadyCreated)
                {
                    Logger.LogLine($"Raffle tickets already created for paid order - OrderID={orderID}", context);
                    return;
                }

                for (int eventTicketIndex = 0; eventTicketIndex < orderEventTickets.Count; eventTicketIndex++)
                {
                    for (long i = 0; i < orderEventTickets[eventTicketIndex].Quantity; i++)
                    {
                        // Bundle retries recreate the same entries instead of issuing extra chances.
                        string ticketID = string.IsNullOrWhiteSpace(orderEventTickets[eventTicketIndex].BundleID) && dbOrder.SponsorshipCheckout == null
                            ? FormatValue.NewID() : RaffleTicketBundle.EntryID(orderID, eventTicketIndex, i);
                        RaffleTicket raffleTicket = new RaffleTicket()
                        {
                            ContactInfo = FormatValue.NotNull(dbOrder.ContactInfo) ? JsonConvert.SerializeObject(dbOrder.ContactInfo) : "",
                            EventID = orderEventTickets[eventTicketIndex].EventID,
                            OrderID = orderID,
                            Price = orderEventTickets[eventTicketIndex].Price,
                            PrizeID = orderEventTickets[eventTicketIndex].PrizeID,
                            RaffleTicketID = ticketID,
                            TicketNumber = await GenerateTicketNumberAsync(ticketID, context),
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Paid)
                        };

                        tickets.Add(raffleTicket);
                    }

                    if (tickets.Count > 0)
                    {
                        orderEventTickets[eventTicketIndex].Tickets = tickets;
                        await AddPaidRaffleTicketsAsync(dbOrder.ContactInfo, tickets, context);
                    }

                    tickets = new List<RaffleTicket>();
                }

                if (orderEventTickets.Count > 0)
                {
                    string orderNumber = FormatValue.NotEmptyValue(dbOrder.OrderNumber) ? dbOrder.OrderNumber : await GenerateOrderNumberAsync(orderID, context);
                    await DbCRUD<RaffleTicketOrderDb>.UpdateAsync(orderID, context, put: () => new RaffleTicketOrderDb
                    {
                        EventTickets = orderEventTickets,
                        LastUpdate = DefaultValue.UtcNow(),
                        OrderNumber = orderNumber,
                        StatusState = StatusStateType.StatusToString(StatusStateType.Type.Paid)
                    });
                }
            }
        }

        // support for raffle ticket
        public static async Task<string> GenerateTicketNumberAsync(string id, ILambdaContext context, int numberLength = 12)
        {
            string number = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                number = await DataOperation.GenerateUniqueNumberAsync("RFT", id, IDType.TypeToString(IDType.Type.RaffleTicket), context, numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }

        public static async Task<string> GenerateOrderNumberAsync(string id, ILambdaContext context, int numberLength = 10)
        {
            string number = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                number = await DataOperation.GenerateUniqueNumberAsync(PrefixType.TypeToString(PrefixType.Type.RaffleOrder), 
                    id, IDType.TypeToString(IDType.Type.RaffleOrder), context, numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }

        public static async Task<RaffleTicketOrder> OrderFromDbAsync(RaffleTicketOrderDb dbOrder, ILambdaContext context)
        {
            RaffleTicketOrder order = null;

            if (FormatValue.NotNull(dbOrder))
            {
                string orderNumber = dbOrder.OrderNumber;
                if (FormatValue.EmptyValue(orderNumber))
                {
                    // generate order number
                    orderNumber = await RaffleOperation.GenerateOrderNumberAsync(dbOrder.TicketOrderID, context);

                    // update the order number so no need to constantly inquiry dbase
                    await DbCRUD<RaffleTicketOrderDb>.UpdateAsync(dbOrder.TicketOrderID, context, put: () => new RaffleTicketOrderDb
                    {
                        OrderNumber = orderNumber,
                        LastUpdate = DefaultValue.UtcNow()
                    });
                }

                SponsorshipPurchaseDb sponsorshipPurchase = null;

                if (FormatValue.NotNull(dbOrder.SponsorshipCheckout))
                {
                    sponsorshipPurchase = await DbCRUD<SponsorshipPurchaseDb>.ReadAsync(
                        dbOrder.TicketOrderID, context);
                }

                order = new RaffleTicketOrder()
                {
                    AdditionalInfo = dbOrder.AdditionalInfo,
                    ContactInfo = dbOrder.ContactInfo,
                    Date = dbOrder.CreateDate,
                    NumberOfTickets = dbOrder.NumberOfTickets,
                    OrderNumber = orderNumber,
                    PayeeAccountID = dbOrder.PayeeAccountID,
                    PayerAccountID = dbOrder.PayerAccountID,
                    StatusState = dbOrder.StatusState,
                    TicketOrderID = dbOrder.TicketOrderID,
                    TotalAmount = dbOrder.TotalAmount,
                    TransactionID = dbOrder.TransactionID,
                    TaxAmount = dbOrder.TaxAmount,
                    xReferenceID = dbOrder.xReferenceID,
                    EventTickets = dbOrder.EventTickets,
                    SponsorshipPurchase = SponsorshipPurchaseSummaries.FromRaffle(dbOrder, sponsorshipPurchase),
                    AppliedPromoCodes = dbOrder.AppliedPromoCodes,
                    DiscountAmount = dbOrder.DiscountAmount,
                    Notes = dbOrder.Notes
                };
            }

            return order;
        }

        public static async Task<GetOrderInfoResponse> GetOrderInfoAsync(string orderID, ILambdaContext context)
        {
            GetOrderInfoResponse orderResponse = null;

            if (FormatValue.NotEmptyValue(orderID))
            {
                RaffleTicketOrderDb dbOrder = await DbCRUD<RaffleTicketOrderDb>.ReadAsync(orderID, context);
                if (FormatValue.NotNull(dbOrder))
                {
                    RaffleTicketOrder order = await OrderFromDbAsync(dbOrder, context);
                    if (FormatValue.NotNull(order))
                    {
                        string orgName = "";
                        string orgEmail = "";

                        OrganizationDb orgDb = await DbCRUD<OrganizationDb>.ReadAsync(order.PayeeAccountID, context);
                        if (FormatValue.NotNull(orgDb))
                        {
                            orgName = orgDb.DisplayName;
                            orgEmail = orgDb.Email;
                        }

                        orderResponse = new GetOrderInfoResponse()
                        {
                            OwnerID = order.PayeeAccountID,
                            Owner = orgName,
                            OwnerEmail = orgEmail,
                            IntakeRules = await QRCodeOperation.GetIntakeRulesAsync(order.PayeeAccountID, context),
                            SmallLogoPath = await QRCodeOperation.GetIntakeLogoPathAsync(order.PayeeAccountID, context),
                            Order = order
                        };
                    }
                }
            }

            return orderResponse;
        }

    }
}
