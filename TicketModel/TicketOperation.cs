using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.S3.Model;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.Notification.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using EventType = ScanPay.DataModel.Model.EventType;

namespace ScanPay.Ticket.Model
{
    public class TicketOperation : BaseLambdaClass
    {
        public static async Task<bool> IsActiveTicketEventAsync(string eventID, ILambdaContext context)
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

                    if (isActive)
                    {
                        // did it expire?
                        if (FormatValue.DateDefined(eventDb.EventEndDateTime))
                        {
                            if (eventDb.EventEndDateTime < DateTime.UtcNow)
                            {
                                isActive = false;
                            }
                        }
                    }
                }
            }

            return isActive;
        }

        public static async Task RemoveTicketEventAsync(string accountID, string eventID, ILambdaContext context)
        {
         
            // remove the event - make sure accountID is an organization ID and not a staff ID
            string organizationID = await BaseAccount.ConvertStaffToOrganizationAsync(accountID, context);
            EventDb ticketEventDb = await DbCRUD<EventDb>.ReadAsync(eventID, context);
            if (FormatValue.NotNull(ticketEventDb))
            {
                if (StatusStateType.StringToStatus(ticketEventDb.StatusState) != StatusStateType.Type.Closed)
                {
                    List<TransactionAmount> eventDonations = await DataOperation.GetTransactionDataAsync(eventID, context);
                    if (eventDonations.Count > 0)
                    {
                        // close the event instead of removing it
                        await DbCRUD<EventDb>.UpdateAsync(eventID, context, put: () => new EventDb
                        {
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Closed),
                            LastUpdate = DefaultValue.UtcNow()
                        });

                    }
                    else
                    {
                        // remove the event - no donations found
                        await EventOperation.RemoveEventAsync(organizationID, eventID, EventType.TypeToString(EventType.Type.Ticket), context);

                        // remove ticket types
                        List<TicketType> ticketTypes = await GetAccountTicketTypesAsync(organizationID, context);
                        if (FormatValue.NotNull(ticketTypes))
                        {
                            foreach (TicketType ticketType in ticketTypes)
                            {
                                if (FormatValue.IsEqual(ticketType.EventID, eventID))
                                {
                                    await RemoveTicketTypeAsync(organizationID, ticketType.EventID, ticketType.TicketTypeID, context);
                                }
                            }
                        }
                    }

                    await RefreshTicketEventsCacheAsync(organizationID, context, false);
                }
            }
        }

        public static async Task<string> CreateTicketEventAsync(string accountID, CreateEventRequest request, ILambdaContext context)
        {
            return await EventOperation.CreateEventAsync(accountID, request, EventType.TypeToString(EventType.Type.Ticket), context);
        }
        
        public static async Task<string> UpdateTicketEventAsync(string accountID, UpdateEventRequest request, ILambdaContext context)
        {
            if (request.Open)
            {
                List<TicketType> ticketTypes = await TicketOperation.GetTicketTypesAsync(accountID, request.EventID, context);
                if (ticketTypes.Count == 0)
                {
                    throw ResponseStatusFactory.BadRequest($"Minimium of 1 available ticket type is required to open the event!");
                }
                else
                {
                    bool available = false;

                    // are ticket types available
                    foreach (TicketType ticketType in ticketTypes)
                    {
                        if (ticketType.Available)
                        {
                            available = true;
                            break;
                        }
                    }

                    if (!available)
                    {
                        throw ResponseStatusFactory.BadRequest($"Minimium of 1 available ticket type is required to open the event!");
                    }
                }
            }
            return await EventOperation.UpdateEventAsync(accountID, request, EventType.TypeToString(EventType.Type.Ticket), context);
        }

        public static async Task<string> UploadTicketEventImageAsync(string accountID, string base64Image, string eventID, ILambdaContext context)
        {
            return await EventOperation.UploadEventImageAsync(accountID, base64Image, eventID, EventType.TypeToString(EventType.Type.Ticket), context);
        }

        public static async Task RefreshTicketEventsCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists=true)
        {
            await EventOperation.RefreshEventsCacheAsync(accountID, EventType.TypeToString(EventType.Type.Ticket), context, checkCacheExists);
        }

        public static async Task<List<DataModel.Model.Event>> GetTicketEventsAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(accountID, EventType.TypeToString(EventType.Type.Ticket), context, useCache);
            // Older cached lists can contain missing records. Re-read once before
            // normalizing so an incomplete cache does not hide an existing event.
            if (useCache && (events == null || events.Exists(item => item == null)))
            {
                events = await EventOperation.GetEventsAsync(accountID, EventType.TypeToString(EventType.Type.Ticket), context, false);
            }

            return NormalizeTicketEvents(events);
        }

        public static List<DataModel.Model.Event> NormalizeTicketEvents(List<DataModel.Model.Event> events)
        {
            var validEvents = new List<DataModel.Model.Event>();
            if (events == null) return validEvents;

            foreach (var ticketEvent in events)
            {
                if (ticketEvent == null) continue;

                // Missing recurrence data must not be parsed as a recurring event.
                string frequency = ticketEvent.RecurringSettings?.Frequency;
                if (!string.IsNullOrWhiteSpace(frequency))
                {
                    var recurringFrequency = RecurringFrequency.StringToFrequency(frequency);
                    if (recurringFrequency == RecurringFrequency.Frequency.Daily ||
                        recurringFrequency == RecurringFrequency.Frequency.Weekly ||
                        recurringFrequency == RecurringFrequency.Frequency.Monthly)
                    {
                        ticketEvent.EventEndDateTime = null;
                    }
                }
                validEvents.Add(ticketEvent);
            }
            return validEvents;
        }

        public static async Task<DataModel.Model.Event> GetTicketEventAsync(string accountID, string ticketEvetID, ILambdaContext context, bool useCache = true)
        {
            DataModel.Model.Event ticketEvent = null;

            List<DataModel.Model.Event> ticketEvents = await GetTicketEventsAsync(accountID, context, useCache);
            if (FormatValue.NotNull(ticketEvents))
            {
                ticketEvent = ticketEvents.Find(item => FormatValue.IsEqual(item.EventID, ticketEvetID));

                // fix potential max capacity error condition
                if (FormatValue.NotNull(ticketEvent)) 
                {
                    long maxCapacity = 0;

                    if (ticketEvent.MaxCapacity == 0) 
                    {
                        maxCapacity = await GetEventMaxCapacityAsync(accountID, ticketEvent.EventID, context);

                        if (maxCapacity > 0)
                        {
                            await UpdateEventMaxCapacityAsync(accountID, ticketEvent.EventID, context, useCache);
                            await RefreshTicketEventsCacheAsync(accountID, context, useCache);
                        }
                    }
                }
            }

            // Admission tickets also belong to Raffle and Auction parents.
            if (ticketEvent == null)
            {
                var parent = await DbCRUD<EventDb>.ReadAsync(ticketEvetID, context);
                if (parent != null && parent.AccountID == accountID &&
                    (parent.EventType == EventType.TypeToString(EventType.Type.Raffle) ||
                     parent.EventType == EventType.TypeToString(EventType.Type.Auction)))
                    ticketEvent = await EventOperation.GetEventAsync(accountID, parent.EventType, ticketEvetID, context, useCache);
            }
            return ticketEvent;
        }

        public static async Task<long> GetEventMaxCapacityAsync(string accountID, string ticketEventID, ILambdaContext context)
        {
            long maxCapacity = 0;

            List<TicketType> ticketTypes = await GetTicketTypesAsync(accountID, ticketEventID, context);
            foreach (TicketType ticketType in ticketTypes)
            {
                maxCapacity += ticketType.MaxCapacity;
            }

            return maxCapacity;
        }

        public static async Task<TrackTicketEventInventoryDetails> TrackInventoryAsync(string accountID, string orderID, ILambdaContext context, bool useCache = true)
        {
            //!TODO update inventory tracking after successful payment of an order
            TrackTicketEventInventoryDetails trackingDetails = null;
            if (FormatValue.NotEmptyValue(orderID))
            {
                List<TicketOrderItem> orderItems = await GetOrderItemsAsync(orderID, context, useCache);
                if (FormatValue.NotNull(orderItems))
                {
                    ProcessTicketOrder processOrder = new ProcessTicketOrder(orderID, orderItems, context);
                    await processOrder.DoItAsync();

                    trackingDetails = new TrackTicketEventInventoryDetails()
                    {
                        CampaignOrderInfos = processOrder.GetCampaignOrderInfos(),
                        Email = processOrder.GetEmail(),
                        OrganizationID = accountID,
                        OrganizationName = await BaseAccount.GetOrganizationNameAsync(accountID, context),
                        TotalAmount = processOrder.GetTotalAmount()
                    };

                }
            }

            return trackingDetails;
        }

        public static async Task<List<PurchasedTicket>> GenerateTicketsAsync(string orderID, ILambdaContext context)
        {
            List<PurchasedTicket> purchasedTickets = new List<PurchasedTicket>();
            try
            {
                GetTicketOrderInfoRequest getRequest = new GetTicketOrderInfoRequest()
                {
                    TicketOrderID = orderID
                };

                var response = await InvokeAsync("scanpay_get_ticket_order_info", JsonConvert.SerializeObject(getRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload, false);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        GetTicketOrderInfoResponse getResponse = JsonConvert.DeserializeObject<GetTicketOrderInfoResponse>(payload);
                        if (FormatValue.NotNull(getResponse))
                        {
                            if (FormatValue.NotNull(getResponse.Items))
                            {
                                TicketGenerator generator = new TicketGenerator(getResponse.Order, getResponse.Items, context);
                                purchasedTickets = await generator.DoItAsync();
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GenerateTicketsAsync", ex, context);
                throw;
            }
            return purchasedTickets;
        }

        public static async Task<List<TicketOrderItem>> GetOrderItemsAsync(string orderID, ILambdaContext context, bool useCache = true)
        {
            List<TicketOrderItem> orderItems = null;
            try
            {
                if (FormatValue.NotEmptyValue(orderID))
                {
                    if (useCache)
                    {
                        orderItems = MemcachedStore.Get<List<TicketOrderItem>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.TICKET_ORDER_ITEMS_FORMAT_KEY, orderID), context);
                    }

                    if (FormatValue.IsNull(orderItems))
                    {
                        orderItems = new List<TicketOrderItem>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_TicketOrderID", new AttributeValue(orderID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "TicketOrderItem",
                            IndexName = "TicketOrderID-index",
                            KeyConditionExpression = "TicketOrderID = :v_TicketOrderID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<TicketOrderItemDb> items = DbCRUD<TicketOrderItemDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(items))
                        {
                            await foreach (TicketOrderItemDb item in items)
                            {
                                TicketOrderItem ticketOrderItem = TicketOrderItemFromDb(item);
                                if (FormatValue.NotNull(ticketOrderItem))
                                {
                                    orderItems.Add(ticketOrderItem);
                                }
                            }

                            if (useCache)
                            {
                                if (orderItems.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<TicketOrderItem>>(MemcachedStore.GetCacheKey(MemcachedStore.TICKET_ORDER_ITEMS_FORMAT_KEY, orderID), orderItems, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketManager::GetOrderItems", ex, context);
                throw;
            }

            return orderItems;
        }

        public static TicketOrderItem TicketOrderItemFromDb(TicketOrderItemDb dbOrderItem)
        {
            TicketOrderItem orderItem = null;

            if (FormatValue.NotNull(dbOrderItem))
            {
                orderItem = new TicketOrderItem()
                {
                    EventID = dbOrderItem.EventID,
                    TicketTypeID = dbOrderItem.TicketTypeID,
                    Price = dbOrderItem.Price,
                    AdmissionsPerTicket = Math.Max(1, dbOrderItem.AdmissionsPerTicket),
                    Quantity = dbOrderItem.Quantity,
                    TicketOrderItemID = dbOrderItem.TicketOrderItemID,
                    PriceCategory = dbOrderItem.PriceCategory,
                    EventTickets = dbOrderItem.EventTickets,
                    Notes = dbOrderItem.Notes,
                    PromoCode = dbOrderItem.PromoCode,
                    PromoDiscount = dbOrderItem.PromoDiscount,
                    AdditionalInfo = dbOrderItem.AdditionalInfo
                };
            }

            return orderItem;
        }

        public static async Task<List<DataModel.Model.Event>> GetOpenTicketEventsAsync(ILambdaContext context)
        {
            // open, created, running
            List<DataModel.Model.Event> availableEvents = new List<DataModel.Model.Event>();

            List<DataModel.Model.Event> openEvents = await EventOperation.GetEventsByStatusAsync(EventType.TypeToString(EventType.Type.Ticket), StatusStateType.StatusToString(StatusStateType.Type.Open), context);
            List<DataModel.Model.Event> createdEvents = await EventOperation.GetEventsByStatusAsync(EventType.TypeToString(EventType.Type.Ticket), StatusStateType.StatusToString(StatusStateType.Type.Created), context);
            List<DataModel.Model.Event> runningEvents = await EventOperation.GetEventsByStatusAsync(EventType.TypeToString(EventType.Type.Ticket), StatusStateType.StatusToString(StatusStateType.Type.Running), context);

            if (FormatValue.NotNull(openEvents))
            {
                availableEvents.AddRange(openEvents);
            }
            if (FormatValue.NotNull(createdEvents))
            {
                availableEvents.AddRange(createdEvents);
            }
            if (FormatValue.NotNull(runningEvents))
            {
                availableEvents.AddRange(runningEvents);
            }

            return availableEvents;

        }

        public static async Task<long> GetPriceCategoryReferenceCountAsync(string priceCategoryID, ILambdaContext context)
        {
            long count = 0;
            if (FormatValue.NotEmptyValue(priceCategoryID)) 
            { 
                TicketPriceCategoryDb dbPriceCategory = await DbCRUD<TicketPriceCategoryDb>.ReadAsync(priceCategoryID, context);
                if(FormatValue.NotNull(dbPriceCategory)) 
                {
                    count = dbPriceCategory.ReferenceCount;
                }
            }

            return count;
        }

        public static async Task AddPriceCategoryReferenceAsync(string priceCategoryID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(priceCategoryID))
            {
                TicketPriceCategoryDb dbPriceCategory = await DbCRUD<TicketPriceCategoryDb>.ReadAsync(priceCategoryID, context);
                if (FormatValue.NotNull(dbPriceCategory))
                {
                    await DbCRUD<TicketPriceCategoryDb>.UpdateAsync(priceCategoryID, context, put: () =>
                        new TicketPriceCategoryDb
                        {
                            ReferenceCount = dbPriceCategory.ReferenceCount + 1,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }
        }

        public static async Task AddPriceCategoriesReferenceAsync(List<TicketPriceCategory> priceCategories, ILambdaContext context)
        {
            if (FormatValue.NotNull(priceCategories))
            {
                foreach(TicketPriceCategory priceCategory in priceCategories) 
                {
                    await AddPriceCategoryReferenceAsync(priceCategory.PriceCategoryID, context);
                }
            }
        }

        public static async Task<long> DecrementPriceCategoryReferenceAsync(string priceCategoryID, ILambdaContext context)
        {
            long refCount = -1;

            if (FormatValue.NotEmptyValue(priceCategoryID))
            {
                TicketPriceCategoryDb dbPriceCategory = await DbCRUD<TicketPriceCategoryDb>.ReadAsync(priceCategoryID, context);
                if (FormatValue.NotNull(dbPriceCategory))
                {
                    refCount = dbPriceCategory.ReferenceCount - 1;
                    await DbCRUD<TicketPriceCategoryDb>.UpdateAsync(priceCategoryID, context, put: () =>
                        new TicketPriceCategoryDb
                        {
                            ReferenceCount = refCount,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }

            return refCount;
        }

        public static async Task DecrementPriceCategoriesReferenceAsync(List<TicketPriceCategory> priceCategories, ILambdaContext context)
        {
            if (FormatValue.NotNull(priceCategories))
            {
                foreach (TicketPriceCategory priceCategory in priceCategories) 
                {
                    await DecrementPriceCategoryReferenceAsync(priceCategory.PriceCategoryID, context);
                }
            }
        }

        public static async Task<List<TicketAttribute>> GetAccountTicketAttributesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<TicketAttribute> ticketAttributes = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        ticketAttributes = MemcachedStore.Get<List<TicketAttribute>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_ATTRIBUTES_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(ticketAttributes))
                    {
                        ticketAttributes = new List<TicketAttribute>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "TicketAttribute",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<TicketAttributeDb> ticketAttributeDbs = DbCRUD<TicketAttributeDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(ticketAttributeDbs))
                        {
                            await foreach (TicketAttributeDb ticketAttributeDb in ticketAttributeDbs)
                            {
                                ticketAttributes.Add(TicketAttributeFromDb(ticketAttributeDb));
                            }

                            if (useCache)
                            {
                                if (ticketAttributes.Count >= 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<TicketAttribute>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.ORGANIZATION_TICKET_ATTRIBUTES_FORMAT_KEY, accountID), ticketAttributes, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GetAccountTicketAttributes", ex, context);
                throw;
            }

            return ticketAttributes;
        }

        public static TicketAttribute TicketAttributeFromDb(TicketAttributeDb dbTicketAttribute)
        {
            TicketAttribute ticketAttribute = null;

            if (FormatValue.NotNull(dbTicketAttribute))
            {
                ticketAttribute = new TicketAttribute()
                {
                    TicketAttributeID = dbTicketAttribute.TicketAttributeID,
                    AccountID = dbTicketAttribute.AccountID,
                    Default = FormatValue.IsEqual(dbTicketAttribute.AccountID, "00000000-0000-0000-0000-000000000000"),
                    Description = dbTicketAttribute.Description,
                    Label = dbTicketAttribute.Label,
                    Name = dbTicketAttribute.Name,
                    MaxCapacity = dbTicketAttribute.MaxCapacity
                };
            }

            return ticketAttribute;
        }

        public static async Task<List<TicketAttribute>> GetTicketAttributesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<TicketAttribute> ticketAttributes = await GetAccountTicketAttributesAsync("00000000-0000-0000-0000-000000000000", context, useCache);
            try
            {
                if (FormatValue.NotEqual("00000000-0000-0000-0000-000000000000", accountID))
                {
                    List<TicketAttribute> accountTicketAttributes = await GetAccountTicketAttributesAsync(accountID, context, useCache);
                    if (FormatValue.NotNull(accountTicketAttributes))
                    {
                        if (accountTicketAttributes.Count > 0)
                        {
                            ticketAttributes.AddRange(accountTicketAttributes);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GetTicketAttributes", ex, context);
                throw;
            }
            return ticketAttributes;
        }

        protected static async Task<bool> TicketAttributeExistsAsync(string accountID, string name, ILambdaContext context)
        {
            List<TicketAttribute> ticketAttributes = await GetTicketAttributesAsync(accountID, context);
            TicketAttribute ticketAttribute = ticketAttributes.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(ticketAttribute);
        }

        public static async Task RefreshTicketAttributesCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<TicketAttribute> ticketAttributes = null;

            if (checkCacheExists)
            {
                ticketAttributes = MemcachedStore.Get<List<TicketAttribute>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_ATTRIBUTES_FORMAT_KEY, accountID), context);
            }

            if (FormatValue.NotNull(ticketAttributes) || (!checkCacheExists))
            {
                // cache exists, refresh it
                ticketAttributes = await GetAccountTicketAttributesAsync(accountID, context, false);

                if (FormatValue.NotNull(ticketAttributes))
                {
                    if (ticketAttributes.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<TicketAttribute>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_ATTRIBUTES_FORMAT_KEY, accountID),
                            ticketAttributes, context);
                    }
                }
            }
        }

        public static async Task<string> CreateTicketAttributeAsync(string accountID, TicketAttribute ticketAttribute, ILambdaContext context)
        {
            string ticketAttributeID = "";
            try
            {

                if (FormatValue.NotNull(ticketAttribute))
                {
                    if (FormatValue.NotNull(ticketAttribute))
                    {
                        if (await TicketAttributeExistsAsync(accountID, ticketAttribute.Name, context))
                        {
                            throw ResponseStatusFactory.Conflict($"An ticket attribute named {ticketAttribute.Name} already exist!");
                        }
                        else
                        {
                            ticketAttributeID = FormatValue.NewID();
                            TicketAttributeDb dbTicketAttribute = new TicketAttributeDb()
                            {
                                TicketAttributeID = ticketAttributeID,
                                AccountID = accountID,
                                Description = ticketAttribute.Description,
                                Label = ticketAttribute.Label,
                                Name = ticketAttribute.Name,
                                MaxCapacity = ticketAttribute.MaxCapacity,
                                Runway = GetAlias(context),
                            };

                            await DbCRUD<TicketAttributeDb>.CreateAsync(dbTicketAttribute, context);

                            await RefreshTicketAttributesCacheAsync(accountID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)


            {
                Logger.Error($"TicketOperation::CreateTicketAttribute", ex, context);
                throw;
            }

            return ticketAttributeID;
        }

        public static async Task RemoveTicketAttributeAsync(string accountID, string ticketAttributeID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(ticketAttributeID))
                {
                    TicketAttributeDb dbTicketAttribute = await DbCRUD<TicketAttributeDb>.ReadAsync(ticketAttributeID, context);
                    if (FormatValue.NotNull(dbTicketAttribute))
                    {
                        TicketAttribute ticketAttribute = TicketAttributeFromDb(dbTicketAttribute);
                        if (FormatValue.NotNull(ticketAttribute))
                        {
                            if (ticketAttribute.Default)
                            {
                                throw ResponseStatusFactory.BadRequest($"Cannot remove a default ticket attribute - {ticketAttribute.Name}!");
                            }

                            await DbCRUD<TicketAttributeDb>.DeleteAsync(ticketAttributeID, context);
                            await RefreshTicketAttributesCacheAsync(accountID, context, false);
                        }
                    }
                }

            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::RemoveTicketAttribute", ex, context);
                throw;
            }
        }

        public static async Task UpdateTicketAttributeAsync(string accountID, string attributeID, TicketAttribute ticketAttribute, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(attributeID))
                {
                    if (FormatValue.NotNull(ticketAttribute))
                    {
                        if (FormatValue.NotEmptyValue(ticketAttribute.Name))
                        {
                            if (await TicketAttributeExistsAsync(accountID, ticketAttribute.Name, context))
                            {
                                throw ResponseStatusFactory.Conflict($"Unable to update the attribute as the attribute name {ticketAttribute.Name} already exists!");
                            }
                        }

                        TicketAttributeDb dbTicketAttribute = await DbCRUD<TicketAttributeDb>.ReadAsync(ticketAttribute.TicketAttributeID, context);
                        if (FormatValue.NotNull(dbTicketAttribute))
                        {
                            await DbCRUD<TicketAttributeDb>.UpdateAsync(ticketAttribute.TicketAttributeID, context, put: () =>
                                new TicketAttributeDb
                                {
                                    Name = FormatValue.NotEmptyValue(ticketAttribute.Name) ? ticketAttribute.Name : dbTicketAttribute.Name,
                                    Description = FormatValue.NotEmptyValue(ticketAttribute.Description) ? ticketAttribute.Description : dbTicketAttribute.Description,
                                    MaxCapacity = ticketAttribute.MaxCapacity != 0 ? ticketAttribute.MaxCapacity : dbTicketAttribute.MaxCapacity,
                                    Label = FormatValue.NotEmptyValue(ticketAttribute.Label) ? ticketAttribute.Label : dbTicketAttribute.Label,
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                            await RefreshTicketAttributesCacheAsync(accountID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"TicketOperation::UpdateTicketAttribute", ex, context);
                throw;
            }
        }

        public static async Task<List<TicketType>> GetAccountTicketTypesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<TicketType> ticketTypes = null;
            try
            {
                ticketTypes = await GetOrganizationTicketTypesAsync(accountID, context, useCache);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GetAccountTicketTypes", ex, context);
                throw;
            }

            return ticketTypes;
        }

        public static async Task UpdateEventMaxCapacityAsync(string accountID, string eventID, ILambdaContext context, bool checkCacheExists = true, bool refreshEventCache = true)
        {
            // add all tickettype max capacity and compare to eventdb. if not equal, update eventdb
            long maxCapacity = 0;
            List<TicketType> ticketTypes = await TicketOperation.GetTicketTypesAsync(accountID, eventID, context);

            if (FormatValue.NotNull(ticketTypes))
            {
                foreach (TicketType type in ticketTypes)
                {
                    maxCapacity += type.MaxCapacity;
                }

                EventDb dbEvent = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                if (FormatValue.NotNull(dbEvent))
                {
                    if (dbEvent.MaxCapacity != maxCapacity)
                    {
                        await DbCRUD<EventDb>.UpdateAsync(eventID, context, put: () =>
                            new EventDb
                            {
                                MaxCapacity = maxCapacity,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        // refresh ticket event as maxcapacity is a roll up of all tickettype's max capacity
                        if (refreshEventCache) await RefreshTicketEventsCacheAsync(accountID, context, checkCacheExists);
                    }
                }
            }
        }

        public static async Task RefreshTicketTypesCacheAsync(string accountID, string eventID, ILambdaContext context, bool checkCacheExists = true, bool refreshEventCache = true)
        {
            List<TicketType> ticketTypes = null;

            if (checkCacheExists)
            {
                // update cache
                ticketTypes = MemcachedStore.Get<List<TicketType>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY, accountID), context);
            }

            if (FormatValue.NotNull(ticketTypes) || (!checkCacheExists))
            {
                // cache exists, refresh it
                ticketTypes = await GetAccountTicketTypesAsync(accountID, context, false);

                if (FormatValue.NotNull(ticketTypes))
                {
                    if (ticketTypes.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<TicketType>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY, accountID),
                            ticketTypes, context);
                    }
                }
            }

            // update event capacity
            await UpdateEventMaxCapacityAsync(accountID, eventID, context, checkCacheExists, refreshEventCache);
        }

        public static async Task RemoveTicketTypeAsync(string accountID, string ticketEventID, string ticketTypeID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(ticketTypeID))
                {
                    TicketTypeDb dbTicketType = await DbCRUD<TicketTypeDb>.ReadAsync(ticketTypeID, context);
                    if (FormatValue.NotNull(dbTicketType))
                    {
                        // remove references
                        await TicketOperation.DecrementPriceCategoriesReferenceAsync(dbTicketType.PriceCategories, context);
                        await DbCRUD<TicketTypeDb>.DeleteAsync(ticketTypeID, context);
                    }
                }

                await RefreshTicketTypesCacheAsync(accountID, ticketEventID, context, false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::RemoveTicketType", ex, context);
                throw;
            }
        }

        public static async Task<List<TicketType>> GetTicketTypesAsync(string organizationID, string ticketEventID, ILambdaContext context, bool useCache = true)
        {
            List<TicketType> eventTicketTypes = new List<TicketType>();
            try
            {
                if (FormatValue.EmptyValue(organizationID)) 
                {
                    throw ResponseStatusFactory.BadRequest("OrganizationID cannot be empty!");
                }

                if (FormatValue.NotEmptyValue(ticketEventID))
                {
                    // return all ticket types for the event
                    List<TicketType> ticketTypes = await GetOrganizationTicketTypesAsync(organizationID, context, useCache);
                    foreach (TicketType ticketType in ticketTypes)
                    {
                        if (FormatValue.IsEqual(ticketType.EventID, ticketEventID))
                        {
                            eventTicketTypes.Add(ticketType);
                        }
                    }
                }
                else 
                { 
                    // return all ticket types for the organization
                    eventTicketTypes = await GetOrganizationTicketTypesAsync(organizationID, context, useCache);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GetTicketTypes", ex, context);
                throw;
            }


            return eventTicketTypes;
        }

        public static async Task<TicketType> GetTicketTypeAsync(string organizationID, string ticketEventID, string ticketTypeID, ILambdaContext context, bool useCache = true)
        {
            TicketType eventTicketType = null;
            try
            {
                List<TicketType> eventTicketTypes = await GetTicketTypesAsync(organizationID, ticketEventID, context, useCache);
                if (FormatValue.NotNull(eventTicketTypes))
                {
                    eventTicketType = eventTicketTypes.Find(item => FormatValue.IsEqual(item.TicketTypeID, ticketTypeID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GetTicketType", ex, context);
                throw;
            }


            return eventTicketType;
        }

        public static async Task<List<TicketType>> GetOrganizationTicketTypesAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<TicketType> ticketTypes = null;
            try
            {
                Logger.Info($"GetOrganizationTicketTypesAsync - 0", context);
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    Logger.Info($"GetOrganizationTicketTypesAsync - 1", context);
                    if (useCache)
                    {
                        ticketTypes = MemcachedStore.Get<List<TicketType>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY, organizationID), context);
                        Logger.Info($"GetOrganizationTicketTypesAsync - 2: {ticketTypes?.Count ?? 0} ticket types retrieved from cache", context);
                    }

                    Logger.Info($"GetOrganizationTicketTypesAsync - 3", context);
                    if (FormatValue.IsNull(ticketTypes))
                    {
                        ticketTypes = new List<TicketType>();
                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "TicketType",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        Logger.Info($"GetOrganizationTicketTypesAsync - 4", context);
                        IAsyncEnumerable<TicketTypeDb> ticketTypeDbs = DbCRUD<TicketTypeDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(ticketTypeDbs))
                        {
                            Logger.Info($"GetOrganizationTicketTypesAsync - 5", context);
                            await foreach (TicketTypeDb ticketTypeDb in ticketTypeDbs)
                            {
                                TicketType ticketType = await TicketTypeFromDbAsync(ticketTypeDb, context);
                                if (FormatValue.NotNull(ticketType))
                                {
                                    Logger.Info($"GetOrganizationTicketTypesAsync - 6: tickettype={JsonConvert.SerializeObject(ticketType)}", context);

                                    ticketTypes.Add(ticketType);
                                }
                            }

                            if (useCache)
                            {
                                if (ticketTypes.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<TicketType>>(
                                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY, organizationID), ticketTypes, context);
                                }
                            }
                            Logger.Info($"GetOrganizationTicketTypesAsync - 7", context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketManager::GetOrganizationTicketTypes", ex, context);
                throw;
            }

            return ticketTypes;
        }

        public static async Task<TicketType> TicketTypeFromDbAsync(TicketTypeDb dbTicketType, ILambdaContext context)
        {
            TicketType ticketType = null;

            if (FormatValue.NotNull(dbTicketType))
            {
                if (FormatValue.NotEmptyValue(dbTicketType.TicketAttributeID))
                {
                    TicketAttributeDb dbAttribute = await DbCRUD<TicketAttributeDb>.ReadAsync(dbTicketType.TicketAttributeID, context);
                    if (FormatValue.NotNull(dbAttribute))
                    {
                        ticketType = new TicketType()
                        {
                            TicketTypeID = dbTicketType.TicketTypeID,
                            AccountID = dbTicketType.AccountID,
                            Price = dbTicketType.Price,
                            AdmissionsPerTicket = Math.Max(1, dbTicketType.AdmissionsPerTicket),
                            AdmissionFormat = dbTicketType.AdmissionFormat,
                            AttributeID = dbTicketType.TicketAttributeID,
                            Available = dbTicketType.Available,
                            Description = FormatValue.NotNull(dbAttribute) ? dbAttribute.Description : "",
                            Name = FormatValue.NotNull(dbAttribute) ? dbAttribute.Name : "",
                            Label = FormatValue.NotNull(dbAttribute) ? dbAttribute.Label : "",
                            MaxAllowed = dbTicketType.MaxAllowed,
                            MaxCapacity = dbTicketType.MaxCapacity,
                            MinAllowed = dbTicketType.MinAllowed,
                            NumberOnHand = dbTicketType.NumberOnHand,
                            EventID = dbTicketType.EventID,
                            PriceCategories = dbTicketType.PriceCategories,
                            HasPriceCategories = dbTicketType.HasPriceCategories,
                            RequireAdditionalInfo = dbTicketType.RequireAdditionalInfo
                        };
                    }
                }
            }

            return ticketType;
        }

        public static async Task<bool> TicketTypeExistsAsync(string accountID, string ticketEventID, string name, ILambdaContext context)
        {
            List<TicketType> ticketTypes = await GetTicketTypesAsync(accountID, ticketEventID, context);
            TicketType ticketType = ticketTypes.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(ticketType);
        }

        public static async Task<string> CreateTicketTypeAsync(string accountID, string eventID, TicketType ticketType, ILambdaContext context, bool refreshEventCache = true)
        {
            string ticketTypeID = "";
            try
            {
                if (FormatValue.NotEmptyValue(eventID))
                {
                    if (FormatValue.NotNull(ticketType))
                    {
                        if (await TicketTypeExistsAsync(accountID, eventID, ticketType.Name, context))
                        {
                            throw ResponseStatusFactory.Conflict($"An ticket type named {ticketType.Name} already exist!");
                        }
                        else
                        {
                            ticketTypeID = FormatValue.NewID();
                            string ticketAttributeID = ticketType.AttributeID;

                            if (FormatValue.IsEqual(
                                    ticketAttributeID,
                                    "00000000-0000-0000-0000-000000000000"))
                            {
                                List<TicketAttribute> attributes =
                                    await GetTicketAttributesAsync(
                                        accountID,
                                        context);
                                TicketAttribute existingAttribute =
                                    attributes.Find(
                                        item => FormatValue.IsEqual(
                                            item.Name,
                                            ticketType.Name));

                                ticketAttributeID =
                                    FormatValue.NotNull(existingAttribute)
                                        ? existingAttribute.TicketAttributeID
                                        : await CreateTicketAttributeAsync(
                                            accountID,
                                            new TicketAttribute
                                            {
                                                Name = ticketType.Name,
                                                Label = ticketType.Label,
                                                Description = ticketType.Description,
                                                MaxCapacity = ticketType.MaxCapacity
                                            },
                                            context);
                            }

                            TicketTypeDb dbTicketType = new TicketTypeDb()
                            {
                                TicketTypeID = ticketTypeID,
                                AccountID = accountID,
                                Price = ticketType.Price,
                                AdmissionsPerTicket = Math.Max(1, ticketType.AdmissionsPerTicket),
                                AdmissionFormat = ticketType.AdmissionFormat,
                                Available = ticketType.Available,
                                MaxAllowed = ticketType.MaxAllowed,
                                MinAllowed = ticketType.MinAllowed,
                                MaxCapacity = ticketType.MaxCapacity,
                                NumberOnHand = ticketType.MaxCapacity,
                                TicketAttributeID = ticketAttributeID,
                                EventID = eventID,
                                HasPriceCategories = ticketType.HasPriceCategories,
                                PriceCategories = ticketType.PriceCategories,
                                RequireAdditionalInfo = ticketType.RequireAdditionalInfo,
                                Runway = GetAlias(context)
                            };

                            await DbCRUD<TicketTypeDb>.CreateAsync(dbTicketType, context);
                            await RefreshTicketTypesCacheAsync(accountID, eventID, context, false, refreshEventCache);

                            if (refreshEventCache && ticketType.MaxCapacity > 0)
                            {
                                await RefreshTicketEventsCacheAsync(accountID, context, false);
                            }

                            // manage price category reference count.  
                            if (FormatValue.NotNull(ticketType.PriceCategories))
                            {
                                await AddPriceCategoriesReferenceAsync(ticketType.PriceCategories, context);
                            }
                        }
                    }

                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::CreateTicketType", ex, context);
                throw;
            }


            return ticketTypeID;
        }

        public static async Task UpdateTicketTypeAsync(string accountID, string eventID, string ticketTypeID, TicketType ticketType, ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(ticketTypeID) || FormatValue.IsNull(ticketType))
                {
                    throw ResponseStatusFactory.BadRequest("Ticket type ID and ticket type are required.");
                }

                TicketTypeDb dbTicketType = await DbCRUD<TicketTypeDb>.ReadAsync(ticketTypeID, context);

                if (FormatValue.IsNull(dbTicketType))
                {
                    throw ResponseStatusFactory.BadRequest("Ticket type was not found.");
                }

                // Resolve General Admission when the frontend sends its zero GUID.
                string ticketAttributeID = ticketType.AttributeID;

                if (FormatValue.IsEqual(ticketAttributeID, "00000000-0000-0000-0000-000000000000"))
                {
                    List<TicketAttribute> attributes = await GetTicketAttributesAsync(accountID, context);

                    TicketAttribute selectedAttribute = attributes?.Find(item => FormatValue.IsEqual(item.Name?.Trim(), ticketType.Name?.Trim()));

                    if (FormatValue.IsNull(selectedAttribute))
                    {
                        throw ResponseStatusFactory.BadRequest($"Unable to find ticket attribute: {ticketType.Name}");
                    }

                    ticketAttributeID = selectedAttribute.TicketAttributeID;
                }

                // Calculate the inventory adjustment.
                long maxCapacityDelta = ticketType.MaxCapacity - dbTicketType.MaxCapacity;

                long numberOnHand = dbTicketType.NumberOnHand + maxCapacityDelta;

                if (numberOnHand < 0)
                {
                    numberOnHand = 0;
                }

                await DbCRUD<TicketTypeDb>.UpdateAsync(ticketTypeID, context, put: () =>
                                new TicketTypeDb
                                {
                        Price = ticketType.Price != 0 ? ticketType.Price : dbTicketType.Price,
                        MaxAllowed = ticketType.MaxAllowed >= 0 ? ticketType.MaxAllowed : dbTicketType.MaxAllowed,
                        MinAllowed = ticketType.MinAllowed > 1 ? ticketType.MinAllowed : dbTicketType.MinAllowed,
                        MaxCapacity = ticketType.MaxCapacity > 0 ? ticketType.MaxCapacity : dbTicketType.MaxCapacity,
                        NumberOnHand = ticketType.MaxCapacity > 0 ? numberOnHand : dbTicketType.NumberOnHand,
                        TicketAttributeID = ticketAttributeID,
                        Available = ticketType.Available != dbTicketType.Available ? ticketType.Available : dbTicketType.Available,
                        LastUpdate = DefaultValue.UtcNow(),
                        HasPriceCategories = ticketType.HasPriceCategories != dbTicketType.HasPriceCategories ? ticketType.HasPriceCategories : dbTicketType.HasPriceCategories,
                        PriceCategories = ticketType.PriceCategories.Count > 0 ? ticketType.PriceCategories : dbTicketType.PriceCategories,
                        RequireAdditionalInfo = ticketType.RequireAdditionalInfo != dbTicketType.RequireAdditionalInfo ? ticketType.RequireAdditionalInfo : dbTicketType.RequireAdditionalInfo
                    });

                // Refresh ticket types and event capacity.
                await RefreshTicketTypesCacheAsync(accountID, eventID, context, false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("TicketOperation::UpdateTicketType", ex, context);
                throw;
            }
        }

        public static async Task RemovePriceCategoryAsync(string accountID, string priceCategoryID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(priceCategoryID))
                {
                    long referenceCount = await TicketOperation.GetPriceCategoryReferenceCountAsync(priceCategoryID, context);
                    if (referenceCount == 0)
                    {
                        // no one referencing it -> ok to remove
                        TicketPriceCategoryDb dbPriceCategory = await DbCRUD<TicketPriceCategoryDb>.ReadAsync(priceCategoryID, context);
                        if (FormatValue.NotNull(dbPriceCategory))
                        {
                            // check if it belongs to master list before removing
                            if (FormatValue.NotEqual(dbPriceCategory.AccountID, AppConfigSettings.MASTER_ACCOUNT_ID))
                            {
                                // not in master list -- ok to remove
                                await DbCRUD<TicketPriceCategoryDb>.DeleteAsync(priceCategoryID, context);
                                await RefreshPriceCategoriesCacheAsync(accountID, context, false, removedCategoryID: priceCategoryID);
                            }
                            else
                            {
                                throw ResponseStatusFactory.Forbidden($"This is a default price category. Cannot be removed!");
                            }
                        }
                    }
                    else
                    {
                        throw ResponseStatusFactory.Forbidden($"This price category is in used and cannot be remove at the moment");
                    }
                }

            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::RemovePriceCategory", ex, context);
                throw;
            }

        }

        public static async Task<string> CreatePriceCategoryAsync(string accountID, CreatePriceCategoryRequest request, ILambdaContext context)
        {
            string priceCategoryID = "";
            try
            {
                if (FormatValue.NotNull(request))
                {
                    TicketPriceCategory priceCategory = request.PriceCategory;
                    if (FormatValue.NotNull(priceCategory))
                    {
                        if (await PriceCategoryExistsAsync(accountID, priceCategory.Name, context))
                        {
                            throw ResponseStatusFactory.Conflict($"An ticket attribute named {priceCategory.Name} already exist!");
                        }
                        else
                        {
                            priceCategoryID = FormatValue.NewID();
                            TicketPriceCategoryDb dbPriceCategory = new TicketPriceCategoryDb()
                            {
                                Name = priceCategory.Name,
                                AccountID = accountID,
                                PriceCategoryID = priceCategoryID,
                                Description = priceCategory.Description,
                                Price = priceCategory.Price,
                                Runway = GetAlias(context)
                            };

                            await DbCRUD<TicketPriceCategoryDb>.CreateAsync(dbPriceCategory, context);

                            await RefreshPriceCategoriesCacheAsync(accountID, context, false, savedCategory: PriceCategoryFromDb(dbPriceCategory, context));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketIOperation::CreatePriceCategory", ex, context);
                throw;
            }


            return priceCategoryID;
        }

        public static async Task<List<TicketPriceCategory>> GetPriceCategoriesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<TicketPriceCategory> priceCategories = await GetAccountPriceCategoriesAsync("00000000-0000-0000-0000-000000000000", context, useCache);
            try
            {
                if (FormatValue.NotEqual("00000000-0000-0000-0000-000000000000", accountID))
                {
                    List<TicketPriceCategory> accountPriceCategories = await GetAccountPriceCategoriesAsync(accountID, context, useCache);
                    if (FormatValue.NotNull(accountPriceCategories))
                    {
                        if (accountPriceCategories.Count > 0)
                        {
                            priceCategories.AddRange(accountPriceCategories);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GetPriceCategories", ex, context);
                throw;
            }

            return priceCategories;
        }

        public static async Task<List<TicketPriceCategory>> GetAccountPriceCategoriesAsync(string accountID, ILambdaContext context, bool useCache)
        {
            List<TicketPriceCategory> priceCategories = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        priceCategories = MemcachedStore.Get<List<TicketPriceCategory>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_PRICE_CATEGORY_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(priceCategories))
                    {
                        priceCategories = new List<TicketPriceCategory>();
                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "TicketPriceCategory",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<TicketPriceCategoryDb> priceCategoryDbs = DbCRUD<TicketPriceCategoryDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(priceCategoryDbs))
                        {
                            await foreach (TicketPriceCategoryDb priceCategoryDb in priceCategoryDbs)
                            {
                                TicketPriceCategory priceCategory = PriceCategoryFromDb(priceCategoryDb, context);
                                if (FormatValue.NotNull(priceCategory))
                                {
                                    priceCategories.Add(priceCategory);
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(priceCategories))
                                {
                                    if (priceCategories.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<TicketPriceCategory>>(
                                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_PRICE_CATEGORY_FORMAT_KEY, accountID), priceCategories, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::GetPriceCategories", ex, context);
                throw;
            }

            return priceCategories;
        }

        public static async Task<bool> PriceCategoryExistsAsync(string accountID, string name, ILambdaContext context)
        {
            List<TicketPriceCategory> priceCategories = await GetPriceCategoriesAsync(accountID, context);
            TicketPriceCategory priceCategory = priceCategories.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(priceCategory);
        }

        public static async Task<TicketPriceCategory> GetPriceCategoryAsync(string accountID, string priceCategoryID, ILambdaContext context)
        {
            List<TicketPriceCategory> priceCategories = await GetPriceCategoriesAsync(accountID, context);
            return priceCategories.Find(item => FormatValue.IsEqual(item.PriceCategoryID, priceCategoryID));
        }

        public static async Task RefreshPriceCategoriesCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true,
            TicketPriceCategory savedCategory = null, string removedCategoryID = null)
        {
            List<TicketPriceCategory> priceCategories = null;

            if (checkCacheExists)
            {
                // update cache
                priceCategories = MemcachedStore.Get<List<TicketPriceCategory>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_PRICE_CATEGORY_FORMAT_KEY, accountID), context);
            }

            if (FormatValue.NotNull(priceCategories) || (!checkCacheExists))
            {
                // cache exists, refresh it
                // The account index can lag a successful write. Overlay the confirmed mutation
                // so an old/empty snapshot cannot hide it for the cache lifetime.
                priceCategories = await GetAccountPriceCategoriesAsync(accountID, context, false);
                priceCategories = ReconcilePriceCategorySnapshot(accountID, priceCategories, savedCategory, removedCategoryID);

                if (FormatValue.NotNull(priceCategories))
                {
                    if (priceCategories.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<TicketPriceCategory>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_PRICE_CATEGORY_FORMAT_KEY, 
                            accountID), priceCategories, context);
                    }
                }
            }
        }

        public static async Task UpdatePriceCategoryAsync(string accountID, UpdatePriceCategoryRequest request, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(request))
                {
                    TicketPriceCategory priceCategory = request.PriceCategory;
                    if (FormatValue.NotNull(priceCategory))
                    {
                        // does the default store exists?
                        TicketPriceCategoryDb dbPriceCategory = await DbCRUD<TicketPriceCategoryDb>.ReadAsync(priceCategory.PriceCategoryID, context);
                        if (FormatValue.NotNull(dbPriceCategory))
                        {
                            if (FormatValue.NotEmptyValue(priceCategory.Name))
                            {
                                // is it the same as current one? 
                                if (FormatValue.NotEqual(priceCategory.Name, dbPriceCategory.Name))
                                {
                                    if (await PriceCategoryExistsAsync(accountID, priceCategory.Name, context))
                                    {
                                        throw ResponseStatusFactory.Conflict($"A category named {priceCategory.Name} already exist!");
                                    }
                                }
                            }

                            await DbCRUD<TicketPriceCategoryDb>.UpdateAsync(priceCategory.PriceCategoryID, context, put: () =>
                                new TicketPriceCategoryDb
                                {
                                    Description = FormatValue.NotEmptyValue(priceCategory.Description) ? priceCategory.Description : dbPriceCategory.Description,
                                    Name = FormatValue.NotEmptyValue(priceCategory.Name) ? priceCategory.Name : dbPriceCategory.Name,
                                    Price = priceCategory.Price,
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                            dbPriceCategory.Name = FormatValue.NotEmptyValue(priceCategory.Name) ? priceCategory.Name : dbPriceCategory.Name;
                            dbPriceCategory.Description = FormatValue.NotEmptyValue(priceCategory.Description) ? priceCategory.Description : dbPriceCategory.Description;
                            dbPriceCategory.Price = priceCategory.Price;
                            await RefreshPriceCategoriesCacheAsync(accountID, context, false, savedCategory: PriceCategoryFromDb(dbPriceCategory, context));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketOperation::UpdateTicketAttribute", ex, context);
                throw;
            }

        }

        public static List<TicketPriceCategory> ReconcilePriceCategorySnapshot(string accountID,
            List<TicketPriceCategory> snapshot, TicketPriceCategory savedCategory = null, string removedCategoryID = null)
        {
            var result = new List<TicketPriceCategory>();
            foreach (var category in snapshot ?? new List<TicketPriceCategory>())
            {
                if (category == null || category.AccountID != accountID) continue;
                if (category.PriceCategoryID == removedCategoryID) continue;
                if (savedCategory != null && category.PriceCategoryID == savedCategory.PriceCategoryID) continue;
                result.Add(category);
            }
            if (savedCategory != null && savedCategory.AccountID == accountID
                && savedCategory.PriceCategoryID != removedCategoryID)
                result.Add(savedCategory);
            return result;
        }

        public static TicketPriceCategory PriceCategoryFromDb(TicketPriceCategoryDb dbPriceCategory, ILambdaContext context)
        {
            TicketPriceCategory priceCategory = null;

            if (FormatValue.NotNull(dbPriceCategory))
            {
                priceCategory = new TicketPriceCategory()
                {
                    PriceCategoryID = dbPriceCategory.PriceCategoryID,
                    AccountID = dbPriceCategory.AccountID,
                    Description = dbPriceCategory.Description,
                    Price = dbPriceCategory.Price,
                    Name = dbPriceCategory.Name,
                    Default = FormatValue.IsEqual(dbPriceCategory.AccountID, "00000000-0000-0000-0000-000000000000"),
                    ReferenceCount = dbPriceCategory.ReferenceCount
                };
            }

            return priceCategory;
        }

        public static async Task<string> CloneTicketEventAsync(string accountID, DataModel.Model.Event ticketEvent, DateTime newStartDateTime, ILambdaContext context)
        {
            CreateEventRequest createRequest = new CreateEventRequest()
            {
                AccountID = accountID,
                CampaignID = ticketEvent.CampaignID,
                Description = ticketEvent.Description,
                DoPhysically = ticketEvent.DoPhysically,
                DrawingDateTime = ticketEvent.DrawingDateTime,
                EventDateTime = newStartDateTime,
                EventEndDateTime = ticketEvent.EventEndDateTime,
                Location = ticketEvent.Location,
                LocationName = ticketEvent.LocationName,
                Name = ticketEvent.Name,
                Price = ticketEvent.Price,
                RequiresLocation = ticketEvent.RequiresLocation,
                VideoUrl = ticketEvent.VideoUrl,
                ImageUrl = ticketEvent.ImageUrl,
                RecurringSettings = ticketEvent.RecurringSettings
            };

            return await EventOperation.CreateEventAsync(accountID, createRequest, EventType.TypeToString(EventType.Type.Ticket), context);
        }

        public static async Task<string> GenerateOrderNumberAsync(string id, ILambdaContext context, int numberLength = 10)
        {
            string transactionNumber = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                transactionNumber = await DataOperation.GenerateUniqueNumberAsync(PrefixType.TypeToString(PrefixType.Type.EventOrder), 
                    id, IDType.TypeToString(IDType.Type.TicketOrder), context, numberLength);
            }
            else
            {
                transactionNumber = numberToID.Number;
            }

            return transactionNumber;
        }

        public static async Task<string> GenerateTicketNumberAsync(string id, ILambdaContext context,  int numberLength = 12)
        {
            string number = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                number = await DataOperation.GenerateUniqueNumberAsync(PrefixType.TypeToString(PrefixType.Type.Event), 
                    id, IDType.TypeToString(IDType.Type.EventTicket), context, numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }

        public static async Task CloseTicketAsync(DataModel.Model.Event ticketEvent, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(ticketEvent))
                {
                    // Check if the campaign is expired
                    DateTime currentTime = DefaultValue.UtcNow();

                    if (FormatValue.NotNull(ticketEvent.EventDateTime))
                    {
                        if (FormatValue.DateDefined(ticketEvent.EventDateTime))
                        {
                            if (currentTime > ticketEvent.EventDateTime)
                            {
                                // set campaign expired
                                await DbCRUD<EventDb>.UpdateAsync(ticketEvent.EventID, context, put: () => new EventDb
                                {
                                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Expired),
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                                await NotificationOperation.TriggerCRMEventAsync(ticketEvent.AccountID,
                                    CRMTriggerType.TypeToString(CRMTriggerType.Type.CloseEvent), EventType.TypeToString(EventType.Type.Ticket), ticketEvent.EventID, context);

                                // refresh organization campaign cache
                                await EventOperation.RefreshEventsCacheAsync(ticketEvent.EventID, EventType.TypeToString(EventType.Type.Ticket), context, false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CampaignOperation::CloseTicketAsync", ex, context);
                throw;
            }
        }
    }
}
