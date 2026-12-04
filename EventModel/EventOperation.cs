using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Auction.Model;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.PromoCode.Model;
using ScanPay.QRCode.Model;
using ScanPay.Queue.Model;
using ScanPay.Raffle.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using EventType = ScanPay.DataModel.Model.EventType;

namespace ScanPay.Event.Model
{
    public class EventOperation : BaseLambdaClass
    {
        private static List<RaffleTicketBundle> ValidatedBundles(List<RaffleTicketBundle> bundles)
        {
            bundles ??= new();
            try { RaffleTicketBundle.Validate(bundles); }
            catch (InvalidOperationException ex) { throw ResponseStatusFactory.BadRequest(ex.Message); }
            return bundles;
        }

        public static async Task<bool> IsActiveEventAsync(string eventID, ILambdaContext context)
        {
            bool isActive = false;

            if (FormatValue.NotEmptyValue(eventID))
            {
                EventDb eventDb = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                if (FormatValue.NotNull(eventDb))
                {
                    isActive = ((StatusStateType.StringToStatus(eventDb.StatusState) == StatusStateType.Type.Open) ||
                                (StatusStateType.StringToStatus(eventDb.StatusState) == StatusStateType.Type.Created) ||
                                (StatusStateType.StringToStatus(eventDb.StatusState) == StatusStateType.Type.Running)) && eventDb.Display;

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

        public static async Task ThrowIfNotAllowAsync(string eventID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(eventID))
            {
                EventDb dbEvent = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                if (FormatValue.NotNull(dbEvent))
                {
                    if (FormatValue.DateDefined(dbEvent.EventEndDateTime))
                    {
                        if ((dbEvent.EventEndDateTime < DateTime.UtcNow) || (StatusStateType.StringToStatus(dbEvent.StatusState) == StatusStateType.Type.Expired))
                        {
                            throw ResponseStatusFactory.Forbidden($"This event is expired! Update is not allow.");
                        }
                    }
                    else
                    {
                        if (StatusStateType.StringToStatus(dbEvent.StatusState) == StatusStateType.Type.Expired)
                        {
                            throw ResponseStatusFactory.Forbidden($"This event is expired! Update is not allow.");
                        }
                    }
                }
            }
        }

        public static async Task<DataModel.Model.Event> GetEventAsync(string accountID, string eventType, string eventID, ILambdaContext context, bool useCache = true)
        {
            DataModel.Model.Event ganyEvent = null;

            try
            {
                List<DataModel.Model.Event> events = await GetEventsAsync(accountID, eventType, context, useCache);
                ganyEvent = events.Find(item => item.EventID == eventID);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::GetEvents", ex, context);
                throw;
            }

            if (ganyEvent != null)
                ganyEvent.DataFields = await DataOperation.GetDataFieldsAsync(eventID, context) ?? new List<DataField>();
            return ganyEvent;
        }

        public static async Task<List<DataModel.Model.Event>> GetDisplayEventsAsync(string accountID, string eventType, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Event> displayEvents = new List<DataModel.Model.Event>();

            List<DataModel.Model.Event> events = await GetEventsAsync(accountID, eventType, context, useCache);
            if (FormatValue.NotNull(events)) 
            {
                foreach(DataModel.Model.Event e in events)
                {
                    if (e.Open) 
                    {
                        displayEvents.Add(e);
                    }
                }
            }

            return displayEvents; 
        }

        public static async Task<List<DataModel.Model.Event>> GetEventsAsync(string accountID, string eventType, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Event> events = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        switch (DataModel.Model.EventType.StringToType(eventType))
                        {
                            case DataModel.Model.EventType.Type.Event:
                            case DataModel.Model.EventType.Type.Ticket:
                                events = MemcachedStore.Get<List<DataModel.Model.Event>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_EVENTS_FORMAT_KEY, accountID), context);
                                break;

                            case DataModel.Model.EventType.Type.Raffle:
                                events = MemcachedStore.Get<List<DataModel.Model.Event>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_RAFFLE_EVENTS_FORMAT_KEY, accountID), context);
                                break;

                            case DataModel.Model.EventType.Type.Auction:
                                events = MemcachedStore.Get<List<DataModel.Model.Event>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_AUCTION_EVENTS_FORMAT_KEY, accountID), context);
                                break;
                        }
                    }

                    if (FormatValue.IsNull(events))
                    {
                        events = new List<DataModel.Model.Event>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Event",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<EventDb> eventDbs = DbCRUD<EventDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(eventDbs))
                        {
                            await foreach (EventDb eventDb in eventDbs)
                            {
                                if (FormatValue.IsEqual(eventDb.EventType, eventType))
                                {
                                    events.Add(await EventFromDbAsync(eventDb, context));
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(events))
                                {
                                    if (events.Count > 0)
                                    {
                                        switch (DataModel.Model.EventType.StringToType(eventType))
                                        {
                                            case DataModel.Model.EventType.Type.Event:
                                            case DataModel.Model.EventType.Type.Ticket:
                                                MemcachedStore.AddOrUpdate<List<DataModel.Model.Event>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_EVENTS_FORMAT_KEY, accountID), events, context);
                                                break;

                                            case DataModel.Model.EventType.Type.Raffle:
                                                MemcachedStore.AddOrUpdate<List<DataModel.Model.Event>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_RAFFLE_EVENTS_FORMAT_KEY, accountID), events, context);
                                                break;

                                            case DataModel.Model.EventType.Type.Auction:
                                                MemcachedStore.AddOrUpdate<List<DataModel.Model.Event>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_AUCTION_EVENTS_FORMAT_KEY, accountID), events, context);
                                                break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::GetEvents", ex, context);
                throw;
            }

            return events;
        }

        public static async Task<List<DataModel.Model.Event>> GetEventsByStatusAsync(string accountID, string eventType, string status, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Event> statusEvents = new List<DataModel.Model.Event>();
            try
            {
                List<DataModel.Model.Event> events = await GetEventsAsync(accountID, eventType, context, useCache);
                if (FormatValue.NotEmptyValue(status))
                {
                    if (FormatValue.NotNull(events))
                    {
                        if (events.Count > 0)
                        {
                            foreach (DataModel.Model.Event eventItem in events)
                            {
                                // allow open and runnnig 
                                if (StatusStateType.StringToStatus(status) == StatusStateType.Type.Open || StatusStateType.StringToStatus(status) == StatusStateType.Type.Running)
                                {
                                    if (FormatValue.IsEqual(eventItem.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Open)) ||
                                        FormatValue.IsEqual(eventItem.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Created)) ||
                                        FormatValue.IsEqual(eventItem.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Running)))
                                    {
                                        statusEvents.Add(eventItem);
                                    }
                                }
                                else
                                {
                                    if (FormatValue.IsEqual(eventItem.StatusState, status))
                                    {
                                        statusEvents.Add(eventItem);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (DataModel.Model.EventType.StringToType(eventType) == DataModel.Model.EventType.Type.Auction)
                    {
                        // open and closed with winners

                        // open and running
                        foreach (DataModel.Model.Event eventItem in events)
                        {
                            // allow open and runnnig 
                            if (FormatValue.IsEqual(eventItem.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Open)) ||
                                FormatValue.IsEqual(eventItem.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Running)) ||
                                FormatValue.IsEqual(eventItem.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Created)))
                            {
                                statusEvents.Add(eventItem);
                            }
                        }

                        // closed with winner
                        List<DataModel.Model.Event> auctionsWithWinner = await EventOperation.ClosedAuctionsWithWinnerAsync(accountID, context);
                        statusEvents.AddRange(auctionsWithWinner);
                    }
                    else
                    {
                        statusEvents = events;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::GetEventsByStatus", ex, context);
                throw;
            }

            return statusEvents;
        }

        public static async Task RefreshEventsCacheAsync(string accountID, string eventType, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DataModel.Model.Event> events = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    switch (DataModel.Model.EventType.StringToType(eventType))
                    {
                        case DataModel.Model.EventType.Type.Event:
                        case DataModel.Model.EventType.Type.Ticket:
                            events = MemcachedStore.Get<List<DataModel.Model.Event>>(
                                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_EVENTS_FORMAT_KEY, accountID), context);
                            break;

                        case DataModel.Model.EventType.Type.Raffle:
                            events = MemcachedStore.Get<List<DataModel.Model.Event>>(
                                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_RAFFLE_EVENTS_FORMAT_KEY, accountID), context);
                            break;

                        case DataModel.Model.EventType.Type.Auction:
                            events = MemcachedStore.Get<List<DataModel.Model.Event>>(
                                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_AUCTION_EVENTS_FORMAT_KEY, accountID), context);
                            break;
                    }
                }

                if (FormatValue.NotNull(events) || !checkCacheExists)
                {
                    // cache exists, refresh it
                    events = await GetEventsAsync(accountID, eventType, context, false);

                    if (events.Count >= 0)
                    {
                        switch (DataModel.Model.EventType.StringToType(eventType))
                        {
                            case DataModel.Model.EventType.Type.Event:
                            case DataModel.Model.EventType.Type.Ticket:
                                MemcachedStore.AddOrUpdate<List<DataModel.Model.Event>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TICKET_EVENTS_FORMAT_KEY, accountID), events, context);
                                break;

                            case DataModel.Model.EventType.Type.Raffle:
                                MemcachedStore.AddOrUpdate<List<DataModel.Model.Event>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_RAFFLE_EVENTS_FORMAT_KEY, accountID), events, context);
                                break;

                            case DataModel.Model.EventType.Type.Auction:
                                MemcachedStore.AddOrUpdate<List<DataModel.Model.Event>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_AUCTION_EVENTS_FORMAT_KEY, accountID), events, context);
                                break;
                        }
                    }
                }
            }
        }

        public static async Task<GeoInfo> CreateGeoInfoAsync(Address address, ILambdaContext context)
        {
            GeoInfo geoInfo = null;
            try
            {
                if (FormatValue.NotNull(address))
                {
                    geoInfo = await DataOperation.GetGeoInfoAsync(address, context);
                }
            }
            catch (Exception)
            {
            }

            return geoInfo;
        }

        public static async Task<DataModel.Model.Event> EventFromDbAsync(EventDb dbEvent, ILambdaContext context)
        {
            ScanPay.DataModel.Model.Event convertEvent = null;

            if (FormatValue.NotNull(dbEvent))
            {
                string slug = dbEvent.Slug;
                string code = dbEvent.Code;

                if (FormatValue.EmptyValue(dbEvent.Slug))
                {
                    slug = FormatValue.Slugify(dbEvent.Name);
                }

                if (FormatValue.EmptyValue(dbEvent.Code))
                {
                    code = GetCode(dbEvent.EventType);
                }

                // backward compatible
                await DbCRUD<EventDb>.UpdateAsync(dbEvent.EventID, context, put: () =>
                        new EventDb
                        {
                            Slug = slug,
                            Code = code,
                            LastUpdate = DefaultValue.UtcNow(),
                        }); 

                string defaultImageUrl = "";
                string tinyUrlShortCode = "";

                // what the event type
                switch (DataModel.Model.EventType.StringToType(dbEvent.EventType))
                {
                    case DataModel.Model.EventType.Type.Event:
                    case DataModel.Model.EventType.Type.Ticket:
                        defaultImageUrl = S3FileLocation.DEFAULT_EVENT_IMAGE;
                        tinyUrlShortCode = FormatValue.NotEmptyValue(dbEvent.TinyUrlShortCode) ? dbEvent.TinyUrlShortCode : await CreateEventTinyUrlShortCodeAsync(dbEvent.AccountID, dbEvent.EventID, context);
                        break;

                    case DataModel.Model.EventType.Type.Raffle:
                        defaultImageUrl = S3FileLocation.DEFAULT_RAFFLE_IMAGE;
                        tinyUrlShortCode = FormatValue.NotEmptyValue(dbEvent.TinyUrlShortCode) ? dbEvent.TinyUrlShortCode : await CreateRaffleTinyUrlShortCodeAsync(dbEvent.AccountID, dbEvent.EventID, context);
                        break;

                    case DataModel.Model.EventType.Type.Auction:
                        defaultImageUrl = S3FileLocation.DEFAULT_AUCTION_IMAGE;
                        tinyUrlShortCode = FormatValue.NotEmptyValue(dbEvent.TinyUrlShortCode) ? dbEvent.TinyUrlShortCode : await CreateAuctionTinyUrlShortCodeAsync(dbEvent.AccountID, dbEvent.EventID, context);
                        break;
                }

                convertEvent = new DataModel.Model.Event()
                {
                    AccountID = dbEvent.AccountID,
                    EventID = dbEvent.EventID,
                    CreateDate = dbEvent.CreateDate,
                    Description = dbEvent.Description,
                    ImageUrl = FormatValue.NotEmptyValue(dbEvent.ImageUrl) ? dbEvent.ImageUrl : defaultImageUrl,
                    Location = dbEvent.Location,
                    LocationName = dbEvent.LocationName,
                    MaxCapacity = dbEvent.MaxCapacity,
                    Name = dbEvent.Name,
                    StatusState = dbEvent.StatusState,
                    VideoUrl = dbEvent.VideoUrl,
                    CampaignID = dbEvent.CampaignID,
                    CampaignName = await CampaignOperation.GetCampaignNameAsync(dbEvent.CampaignID, context),
                    Open = dbEvent.Display,
                    EventType = dbEvent.EventType,
                    Price = dbEvent.Price,
                    RaffleBundles = dbEvent.RaffleBundles ?? new(),
                    RequiresLocation = dbEvent.RequiresLocation,
                    DoPhysically = dbEvent.DoPhysically,
                    DrawingDateTime = dbEvent.DrawingDateTime,
                    DrawingLevel = dbEvent.DrawingLevel,
                    EventDateTime = dbEvent.EventDateTime,
                    EventEndDateTime = dbEvent.EventEndDateTime,
                    RecurringSettings = dbEvent.RecurringSettings,
                    HasWinner = DataModel.Model.EventType.StringToType(dbEvent.EventType) == DataModel.Model.EventType.Type.Auction ?
                                    await AuctionOperation.HasAuctionWinnerAsync(dbEvent.EventID, context) : false,
                    QRCodeUrl = dbEvent.QRCodeUrl,
                    TinyUrlShortCode = tinyUrlShortCode,
                    Runway = FormatValue.EmptyValue(dbEvent.Runway) ? GetAlias(context) : dbEvent.Runway,

                    GeoInfo = FormatValue.NotNull(dbEvent.GeoInfo) ? dbEvent.GeoInfo : await CreateGeoInfoAsync(dbEvent.Location, context),
                    RequireAdditionalInfo = dbEvent.RequireAdditionalInfo,
                    Code = FormatValue.NotEmptyValue(code) ? code : dbEvent.Code,
                    Slug = FormatValue.NotEmptyValue(slug) ? slug : dbEvent.Slug
                };
            }

            return convertEvent;
        }

        public static async Task<List<DataModel.Model.Event>> GetEventsByStatusAsync(string eventType, string statusState, ILambdaContext context)
        {
            List<DataModel.Model.Event> events = new List<DataModel.Model.Event>();
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_StatusState", new AttributeValue(statusState));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Event",
                    IndexName = "StatusState-index",
                    KeyConditionExpression = "StatusState = :v_StatusState",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<EventDb> eventDbs = DbCRUD<EventDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(eventDbs))
                {
                    await foreach (EventDb eventDb in eventDbs)
                    {
                        if (FormatValue.IsEqual(eventDb.EventType, eventType))
                        {
                            events.Add(await EventFromDbAsync(eventDb, context));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::GetEventsByStatus", ex, context);
                throw;
            }

            return events;
        }

        public static async Task<string> UploadEventImageAsync(string accountID, string base64Image, string eventID, string eventType, ILambdaContext context, string imageUri = "")
        {
            return await FileOperation.UploadChannelImageAsync(accountID, eventType, eventID, base64Image, imageUri, context);
        }

        /// <summary>Change web availability without rewriting channel details or its reporting association.</summary>
        public static async Task SetAvailabilityAsync(string accountID, string eventID, string eventType, bool open, ILambdaContext context)
        {
            await ThrowIfNotAllowAsync(eventID, context);
            var saved = await DbCRUD<EventDb>.ReadAsync(eventID, context)
                ?? throw ResponseStatusFactory.BadRequest("The channel was not found.");
            if (saved.AccountID != accountID || saved.EventType != eventType)
                throw ResponseStatusFactory.Forbidden("The channel does not belong to this organization.");
            if (saved.Display != open)
            {
                if (open) await ValidateOpeningAsync(accountID, saved, context);
                await DbCRUD<EventDb>.UpdateAsync(eventID, context, put: () => new EventDb
                { Display = open, LastUpdate = DefaultValue.UtcNow() });
            }
            await RefreshEventsCacheAsync(accountID, eventType, context, false);
        }

        private static async Task ValidateOpeningAsync(string accountID, EventDb dbEvent, ILambdaContext context)
        {
            switch (DataModel.Model.EventType.StringToType(dbEvent.EventType))
            {
                case DataModel.Model.EventType.Type.Auction:
                    {
                        List<AuctionItem> items = await AuctionOperation.GetAuctionItemsAsync(dbEvent.EventID, context);
                        if (items.Count == 0)
                        {
                            throw ResponseStatusFactory.BadRequest($"Minimium of 1 item is required to open the auction event!");
                        }

                        await NotificationOperation.TriggerCRMEventAsync(accountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenAuction), EventType.TypeToString(EventType.Type.Auction), dbEvent.EventID, context);
                    }
                    break;

                case DataModel.Model.EventType.Type.Raffle:
                    {
                        List<RafflePrize> items = await RaffleOperation.GetRafflePrizesAsync(dbEvent.EventID, context);
                        if (items.Count == 0)
                        {
                            throw ResponseStatusFactory.BadRequest($"Minimium of 1 prize is required to open the raffle event!");
                        }
                        await NotificationOperation.TriggerCRMEventAsync(accountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenRaffle), EventType.TypeToString(EventType.Type.Raffle), dbEvent.EventID, context);
                    }
                    break;


                case DataModel.Model.EventType.Type.Event:
                case DataModel.Model.EventType.Type.Ticket:
                    {
                        await NotificationOperation.TriggerCRMEventAsync(accountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenEvent), EventType.TypeToString(EventType.Type.Ticket), dbEvent.EventID, context);
                    }
                    break;
                default:
                    break;
            }

        }

        public static async Task<string> UpdateEventAsync(string accountID, UpdateEventRequest request, string eventType, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(request))
                {
                    await ThrowIfNotAllowAsync(request.EventID, context);

                    // does the default store exists?
                    EventDb dbEvent = await DbCRUD<EventDb>.ReadAsync(request.EventID, context);
                    if (request.DataFieldChanges != null && dbEvent == null)
                        throw ResponseStatusFactory.BadRequest("The channel was not found.");
                    if (FormatValue.NotNull(dbEvent))
                    {
                        if (request.DataFieldChanges != null)
                        {
                            if (!FormatValue.IsEqual(dbEvent.AccountID, accountID))
                                throw ResponseStatusFactory.Forbidden("The channel does not belong to this organization.");
                            await DataOperation.ApplyDataFieldChangeAsync(dbEvent.EventType, request.EventID, request.DataFieldChanges, context);
                            await RefreshEventsCacheAsync(accountID, eventType, context, false);
                            return request.EventID;
                        }

                        if (FormatValue.NotEmptyValue(request.Name))
                        {
                            // is it the same as current one? 
                            if (FormatValue.NotEqual(dbEvent.Name, request.Name))
                            {
                                if (await EventExistsAsync(accountID, eventType, request.Name, context))
                                {
                                    throw ResponseStatusFactory.Conflict($"An event named {request.Name} already exist!");
                                }
                            }
                        }

                        string imageUrl = "";
                        if (ChannelImageSource.HasSource(request.base64Image, request.ImageUri))
                        {
                            imageUrl = await UploadEventImageAsync(accountID, request.base64Image, request.EventID, eventType, context, request.ImageUri);
                        }
                        else
                        {
                            if (request.DeleteImage)
                            {
                                // what the event type
                                switch (DataModel.Model.EventType.StringToType(eventType))
                                {
                                    case DataModel.Model.EventType.Type.Event:
                                    case DataModel.Model.EventType.Type.Ticket:
                                        imageUrl = S3FileLocation.DEFAULT_EVENT_IMAGE;
                                        break;

                                    case DataModel.Model.EventType.Type.Raffle:
                                        imageUrl = S3FileLocation.DEFAULT_RAFFLE_IMAGE;
                                        break;

                                    case DataModel.Model.EventType.Type.Auction:
                                        imageUrl = S3FileLocation.DEFAULT_AUCTION_IMAGE;
                                        break;
                                }
                            }
                            else
                            {
                                imageUrl = dbEvent.ImageUrl;
                            }
                        }

                        // Use the same opening prerequisites and notifications as the narrow availability operation.
                        bool display = request.Open;
                        if (display && !dbEvent.Display)
                            await ValidateOpeningAsync(accountID, dbEvent, context);

                        GeoInfo geoInfo = FormatValue.NotNull(request.Location) ? await CreateGeoInfoAsync(request.Location, context) : null;

                        string runway = GetAlias(context);
                        await DbCRUD<EventDb>.UpdateAsync(request.EventID, context, put: () =>
                            new EventDb
                            {
                                Name = FormatValue.NotEmptyValue(request.Name) ? request.Name : dbEvent.Name,
                                Slug = FormatValue.NotEmptyValue(request.Name) ? FormatValue.Slugify(request.Name) : dbEvent.Slug,
                                Description = FormatValue.NotEmptyValue(request.Description) ? request.Description : dbEvent.Description,
                                CampaignID = FormatValue.NotEmptyValue(request.CampaignID) ? request.CampaignID : dbEvent.CampaignID,
                                ImageUrl = FormatValue.NotEmptyValue(imageUrl) ? imageUrl : dbEvent.ImageUrl,
                                Location = FormatValue.NotNull(request.Location) ? request.Location : dbEvent.Location,
                                LocationName = FormatValue.NotEmptyValue(request.LocationName) ? request.LocationName : dbEvent.LocationName,
                                VideoUrl = request.VideoUrl,
                                EventDateTime = FormatValue.DateDefined(request.EventDateTime) ? request.EventDateTime : dbEvent.EventDateTime,
                                EventEndDateTime = FormatValue.DateDefined(request.EventEndDateTime) ? request.EventEndDateTime : null,
                                LastUpdate = DefaultValue.UtcNow(),
                                AccountID = accountID,
                                Price = request.Price,
                                RaffleBundles = ValidatedBundles(request.RaffleBundles ?? dbEvent.RaffleBundles),
                                RequiresLocation = request.RequiresLocation,
                                DrawingDateTime = request.DrawingDateTime,
                                DrawingLevel = request.DrawingLevel,
                                RecurringSettings = request.RecurringSettings,
                                DoPhysically = request.DoPhysically,
                                Display = display,
                                GeoInfo = geoInfo,
                                StatusState = FormatValue.NotEmptyValue(request.StatusState) ? request.StatusState : dbEvent.StatusState,
                                Runway = FormatValue.EmptyValue(dbEvent.Runway) ? runway : dbEvent.Runway,
                                RequireAdditionalInfo = request.RequireAdditionalInfo != dbEvent.RequireAdditionalInfo ? request.RequireAdditionalInfo : dbEvent.RequireAdditionalInfo,
                            });

                        await RefreshEventsCacheAsync(accountID, eventType, context, false);

                        if (FormatValue.NotEmptyValue(request.CampaignID))
                        {
                            // updating campaign.... decrement old campaign reference and add reference to the new campaign

                            // decrement old 
                            await CampaignOperation.DecrementCampaignReferenceAsync(dbEvent.CampaignID, context);

                            // reference new
                            await CampaignOperation.AddCampaignReferenceAsync(request.CampaignID, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::UpdateTicketEvent", ex, context);
                throw;
            }

            return request.EventID;
        }

        public static async Task<bool> EventExistsAsync(string accountID, string eventType, string name, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(accountID))
            {
                Logger.Info($"EventExistsAsync: accountID is empty.", context);
                return false;
            }

            if (FormatValue.EmptyValue(eventType))
            {
                Logger.Info($"EventExistsAsync: eventType is empty. AccountID={accountID}", context);
                return false;
            }

            if (FormatValue.EmptyValue(name))
            {
                Logger.Info($"EventExistsAsync: name is empty. AccountID={accountID}, EventType={eventType}", context);
                return false;
            }

            List<DataModel.Model.Event> ticketEvents = await GetEventsAsync(accountID, eventType, context);
            DataModel.Model.Event ticketEvent = ticketEvents.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(ticketEvent);
        }

        public static async Task<string> CreateRaffleTinyUrlShortCodeAsync(string organizationID, string eventID, ILambdaContext context)
        {
            string url = FormatValue.RaffleUrl(organizationID, eventID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Raffle), eventID, context);
        }


        public static async Task<string> CreateRaffleQRCodeAsync(string accountID, string eventID, ILambdaContext context)
        {
            string raffleQRCodeUrl = "";
            try
            {
                string shortCode = await CreateRaffleTinyUrlShortCodeAsync(accountID, eventID, context);
                string data = FormatValue.TinyUrl(shortCode);

                GenerateQRCodeRequest request = new GenerateQRCodeRequest() 
                {
                    Data = data,
                };

                string base64 = await QRCodeOperation.GenerateQRCodeAsync(request, context);
                if (FormatValue.NotEmptyValue(base64)) 
                {
                    // upload it
                    UploadImageRequest requestUpload = new UploadImageRequest()
                    {
                        AccountID = accountID,
                        Type = ImageType.TypeToString(ImageType.Type.RaffleQRCode),
                        TypeID = eventID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        raffleQRCodeUrl = attributes.Url;
                    }


                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::CreateRaffleQRCodeAsync", ex, context);
                throw;
            }

            return raffleQRCodeUrl;
        }

        public static async Task<string> CreateAuctionTinyUrlShortCodeAsync(string organizationID, string eventID, ILambdaContext context)
        {
            string url = FormatValue.AuctionUrl(organizationID, eventID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Auction), eventID, context);
        }

        public static async Task<string> CreateAuctionQRCodeAsync(string accountID, string eventID, ILambdaContext context)
        {
            string auctionQRCodeUrl = "";
            try
            {
                string shortCode = await CreateAuctionTinyUrlShortCodeAsync(accountID, eventID, context);
                string data = FormatValue.TinyUrl(shortCode);

                GenerateQRCodeRequest request = new GenerateQRCodeRequest()
                {
                    Data = data,
                };

                string base64 = await QRCodeOperation.GenerateQRCodeAsync(request, context);
                if (FormatValue.NotEmptyValue(base64))
                {
                    // upload it
                    UploadImageRequest requestUpload = new UploadImageRequest()
                    {
                        AccountID = accountID,
                        Type = ImageType.TypeToString(ImageType.Type.AuctionQRCode),
                        TypeID = eventID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        auctionQRCodeUrl = attributes.Url;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::CreateAuctionQRCodeAsync", ex, context);
                throw;
            }

            return auctionQRCodeUrl;
        }

        public static string GetCode(string eventType)
        {
            string prefix = "";

            switch (EventType.StringToType(eventType))
            {
                case DataModel.Model.EventType.Type.Ticket:
                case DataModel.Model.EventType.Type.Event:
                    prefix = PrefixType.TypeToString(PrefixType.Type.Event); break;

                case DataModel.Model.EventType.Type.Raffle:
                    prefix = PrefixType.TypeToString(PrefixType.Type.Raffle); break;

                case DataModel.Model.EventType.Type.Auction:
                    prefix = PrefixType.TypeToString(PrefixType.Type.Auction); break;

                default:
                    prefix = ""; break;
            }

            return FormatValue.GetCode(prefix);
        }

        public static async Task<string> CreateEventTinyUrlShortCodeAsync(string organizationID, string eventID, ILambdaContext context)
        {
            string url = FormatValue.EventUrl(organizationID, eventID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Ticket), eventID, context);
        }

        public static async Task<string> CreateEventQRCodeAsync(string accountID, string eventID, ILambdaContext context)
        {
            string eventQRCodeUrl = "";
            try
            {
                string shortCode = await CreateEventTinyUrlShortCodeAsync(accountID, eventID, context);
                string data = FormatValue.TinyUrl(shortCode);

                GenerateQRCodeRequest request = new GenerateQRCodeRequest()
                {
                    Data = data,
                };

                string base64 = await QRCodeOperation.GenerateQRCodeAsync(request, context);
                if (FormatValue.NotEmptyValue(base64))
                {
                    // upload it
                    UploadImageRequest requestUpload = new UploadImageRequest()
                    {
                        AccountID = accountID,
                        Type = ImageType.TypeToString(ImageType.Type.EventQRCode),
                        TypeID = eventID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        eventQRCodeUrl = attributes.Url;
                    }


                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::CreateEventQRCodeAsync", ex, context);
                throw;
            }

            return eventQRCodeUrl;
        }

        public static async Task<string> CreateEventQRCodeAsync(string accountID, string eventID, string eventType, ILambdaContext context)
        {
            string eventQRCodeUrl = "";
            try
            {
                switch (DataModel.Model.EventType.StringToType(eventType))
                {
                    case DataModel.Model.EventType.Type.Event:
                    case DataModel.Model.EventType.Type.Ticket:
                        eventQRCodeUrl = await CreateEventQRCodeAsync(accountID, eventID, context);
                        break;

                    case DataModel.Model.EventType.Type.Raffle:
                        eventQRCodeUrl = await CreateRaffleQRCodeAsync(accountID, eventID, context);
                        break;

                    case DataModel.Model.EventType.Type.Auction:
                        eventQRCodeUrl = await CreateAuctionQRCodeAsync(accountID, eventID, context);
                        break;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::CreateEventQRCodeAsync", ex, context);
                throw;
            }

            return eventQRCodeUrl;
        }


        public static async Task<string> CreateEventAsync(string accountID, CreateEventRequest request, string eventType, ILambdaContext context)
        {
            string eventID = "";
            try
            {
                if (FormatValue.NotNull(request))
                {
                    var provenance = await CreationProvenance.ResolveAsync(accountID, eventType, request.CreationSource,
                        request.SourceRecommendationID, request.SourceJourneyID, request.AccountID, context);
                    // no recurring
                    if (await EventExistsAsync(accountID, eventType, request.Name, context))
                    {
                        if (FormatValue.IsNull(request.RecurringSettings))
                        {
                            // if it's not recurring, it's an error as name is unique.  recurring -> cloning the event, which means name is the same. 
                            throw ResponseStatusFactory.Conflict($"An event named {request.Name} already exist!");
                        }
                        else
                        {
                            if (RecurringFrequency.StringToFrequency(request.RecurringSettings.Frequency) == RecurringFrequency.Frequency.Onetime)
                            {
                                throw ResponseStatusFactory.Conflict($"An event named {request.Name} already exist!");
                            }
                        }
                    }
                    else
                    {
                        eventID = FormatValue.NewID();
                        string imageUrl = "";
                        string tinyUrlShortCode = "";
                        if (ChannelImageSource.HasSource(request.base64Image, request.ImageUri))
                        {
                            imageUrl = await UploadEventImageAsync(accountID, request.base64Image, eventID, eventType, context, request.ImageUri);
                        }
                        else if (FormatValue.NotEmptyValue(request.ImageUrl))
                        {
                            imageUrl = request.ImageUrl;
                            tinyUrlShortCode = await CreateEventTinyUrlShortCodeAsync(accountID, eventID, context);
                        }
                        else
                        {
                            // what the event type
                            switch (DataModel.Model.EventType.StringToType(eventType))
                            {
                                case DataModel.Model.EventType.Type.Event:
                                case DataModel.Model.EventType.Type.Ticket:
                                    imageUrl = S3FileLocation.DEFAULT_EVENT_IMAGE;
                                    tinyUrlShortCode = await CreateEventTinyUrlShortCodeAsync(accountID, eventID, context);
                                    break;

                                case DataModel.Model.EventType.Type.Raffle:
                                    imageUrl = S3FileLocation.DEFAULT_RAFFLE_IMAGE;
                                    tinyUrlShortCode = await CreateRaffleTinyUrlShortCodeAsync(accountID, eventID, context);
                                    break;

                                case DataModel.Model.EventType.Type.Auction:
                                    imageUrl = S3FileLocation.DEFAULT_AUCTION_IMAGE;
                                    tinyUrlShortCode = await CreateAuctionTinyUrlShortCodeAsync(accountID, eventID, context);
                                    break;
                            }
                        }

                        string qrCodeUrl = await CreateEventQRCodeAsync(accountID, eventID, eventType, context);

                        EventDb dbTicketEvent = new EventDb()
                        {
                            CreationSource = provenance.Source,
                            SourceRecommendationID = provenance.RecommendationID,
                            SourceJourneyID = provenance.JourneyID,
                            CreatedByUserID = provenance.CreatedByUserID,
                            RequireAdditionalInfo = request.RequireAdditionalInfo,
                            EventType = eventType,
                            AccountID = accountID,
                            CampaignID = request.CampaignID,
                            EventID = eventID,
                            Description = request.Description,
                            Name = request.Name,
                            Location = request.Location,
                            LocationName = request.LocationName,
                            VideoUrl = request.VideoUrl,
                            ImageUrl = imageUrl,
                            EventDateTime = FormatValue.NotNull(request.EventDateTime) ? request.EventDateTime : DefaultValue.MinValue(),
                            EventEndDateTime = FormatValue.DateDefined(request.EventEndDateTime) ? request.EventEndDateTime : null,
                            Price = request.Price,
                                RaffleBundles = ValidatedBundles(request.RaffleBundles),
                            RequiresLocation = request.RequiresLocation,
                            DrawingDateTime = request.DrawingDateTime,
                            DrawingLevel = request.DrawingLevel,
                            DoPhysically = request.DoPhysically,
                            RecurringSettings = request.RecurringSettings,
                            QRCodeUrl = qrCodeUrl,
                            Display = request.Open,
                            TinyUrlShortCode = tinyUrlShortCode,
                            GeoInfo = FormatValue.NotNull(request.Location) ? await CreateGeoInfoAsync(request.Location, context) : null,
                            Runway = GetAlias(context),
                            Slug = FormatValue.Slugify(request.Name),
                            Code = GetCode(eventType),
                        };

                        await DbCRUD<EventDb>.CreateAsync(dbTicketEvent, context);
                        await RefreshEventsCacheAsync(accountID, eventType, context, false);

                        // add camapign reference 
                        await CampaignOperation.AddCampaignReferenceAsync(request.CampaignID, context);

                        // check for crm event trigger
                        EventPayload payload = new EventPayload()
                        {
                            OrganizationID = accountID,
                            EventID = eventID,
                            EventType = eventType
                        };

                        ProcessTriggerEventRequest processRequest = new ProcessTriggerEventRequest()
                        {
                            OrganizationID = accountID,
                            TriggerEventType = CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenEvent),
                            TriggerEventPayload = JsonConvert.SerializeObject(payload)
                        };

                        await ProcessTriggerEventAsync(processRequest, context);

                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::CreateTicketEventAsync", ex, context);
                throw;
            }

            return eventID;
        }

        public static async Task ProcessTriggerEventAsync(ProcessTriggerEventRequest request, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(request))
                {
                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessCRM),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(request),
                        Type = PayloadType.TypeToString(PayloadType.Type.ProcessTriggerEvent)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessCRM, payload, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::ProcessTriggerEvent", ex, context);
                throw;
            }
        }

        public static async Task RemoveEventAsync(string accountID, string eventID, string eventType, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(eventID))
                {
                    bool isActive = await IsActiveEventAsync(eventID, context);
                    if(isActive)
                    {
                        throw ResponseStatusFactory.Conflict($"{EventType.TypeToFriendlyString(EventType.StringToType(eventType))} is active, cannot be removed!");
                    }
             
                    EventDb dbEvent = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                    if (FormatValue.NotNull(dbEvent))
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
                            await DbCRUD<EventDb>.DeleteAsync(eventID, context);
                            await CampaignOperation.DecrementCampaignReferenceAsync(dbEvent.CampaignID, context);

                            string category = "";
                            switch (EventType.StringToType(eventType))
                            {
                                case EventType.Type.Auction:
                                    category = PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.Auction);
                                    break;

                                case EventType.Type.Raffle:
                                    category = PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.Raffle);
                                    break;

                                case EventType.Type.Event:
                                case EventType.Type.Ticket:
                                    category = PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.Event);
                                    break;
                            }

                            // remove promo code associations
                            await PromoCodeOperation.RemoveCatageoryItemAsync(accountID, category, eventID, context);
                        }

                        await RefreshEventsCacheAsync(accountID, eventType, context, false);
                    }
                    else
                    {
                        // front-end call with an invalid event id 
                        if (FormatValue.NotEmptyValue(accountID))
                        {
                            await RefreshEventsCacheAsync(accountID, eventType, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::RemoveEvent", ex, context);
                throw;
            }
        }

        public static async Task SuspendEventsAsync(string accountID, string eventType, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // get all stores 
                    List<DataModel.Model.Event> events = await GetEventsAsync(accountID, eventType, context);
                    foreach (DataModel.Model.Event eventItem in events)
                    {
                        if ((StatusStateType.StringToStatus(eventItem.StatusState) == StatusStateType.Type.Open) ||
                            (StatusStateType.StringToStatus(eventItem.StatusState) == StatusStateType.Type.Running))
                        {
                            await DbCRUD<EventDb>.UpdateAsync(eventItem.EventID, context, put: () =>
                              new EventDb
                              {
                                  StatusState = StatusStateType.StatusToString(StatusStateType.Type.Suspended),
                                  LastUpdate = DefaultValue.UtcNow()
                              });
                        }
                    }

                    await RefreshEventsCacheAsync(accountID, eventType, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventAPI::SuspendEvents", ex, context);
                throw;
            }
        }

        public static async Task UnsuspendEventsAsync(string accountID, string eventType, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // get all events 
                    List<DataModel.Model.Event> events = await GetEventsAsync(accountID, eventType, context);
                    foreach (DataModel.Model.Event eventItem in events)
                    {
                        if (StatusStateType.StringToStatus(eventItem.StatusState) == StatusStateType.Type.Suspended)
                        {
                            await DbCRUD<EventDb>.UpdateAsync(eventItem.EventID, context, put: () =>
                              new EventDb
                              {
                                  StatusState = StatusStateType.StatusToString(StatusStateType.Type.Running),
                                  LastUpdate = DefaultValue.UtcNow()
                              });
                        }
                    }

                    await RefreshEventsCacheAsync(accountID, eventType, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventAPI::SuspendEvents", ex, context);
                throw;
            }
        }

        public static async Task<List<DataModel.Model.Event>> ClosedAuctionsWithWinnerAsync(string organizationID, ILambdaContext context)
        {
            List<DataModel.Model.Event> closedAuctionsWithWinner = new List<DataModel.Model.Event>();
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    // get all closed auctions
                    List<DataModel.Model.Event> closedAuctions = await GetEventsByStatusAsync(organizationID, DataModel.Model.EventType.TypeToString(DataModel.Model.EventType.Type.Auction), StatusStateType.StatusToString(StatusStateType.Type.Closed), context);
                    foreach (DataModel.Model.Event closedAuction in closedAuctions)
                    {
                        if (closedAuction.HasWinner)
                        {
                            closedAuctionsWithWinner.Add(closedAuction);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AuctionOperation::ClosedAuctionsWithWinnerAsync", ex, context);
                throw;
            }
            return closedAuctionsWithWinner;
        }

        public static bool IsAuctionCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.StartsWith(PrefixType.TypeToString(PrefixType.Type.Auction), StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsRaffleCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.StartsWith(PrefixType.TypeToString(PrefixType.Type.Raffle), StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsEventCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.StartsWith(PrefixType.TypeToString(PrefixType.Type.Event), StringComparison.OrdinalIgnoreCase);
        }

        public static async Task<string> ConvertEventGuidAsync(string accountID, string eventType, string eventID, ILambdaContext context)
        {
            string eventGuid = "";

            if (FormatValue.NotEmptyValue(eventID))
            {
                bool isGuid = FormatValue.IsGuid(eventID);
                if (isGuid)
                {
                    return eventID;
                }

                List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(accountID, eventType, context);
                if (FormatValue.NotNull(events) && events.Count > 0)
                {
                    switch (EventType.StringToType(eventType))
                    {
                        case EventType.Type.Auction:
                            {
                                if (IsAuctionCode(eventID))
                                {
                                    DataModel.Model.Event evt = events.Find(item => FormatValue.IsEqual(item.Code, eventID));
                                    if (FormatValue.NotNull(evt))
                                    {
                                        eventGuid = evt.EventID;
                                    }
                                }
                                else if (FormatValue.IsSlug(eventID))
                                {
                                    DataModel.Model.Event evt = events.Find(item => FormatValue.IsEqual(item.Slug, eventID));
                                    if (FormatValue.NotNull(evt))
                                    {
                                        eventGuid = evt.EventID;
                                    }
                                }
                            }
                            break;

                        case EventType.Type.Raffle:
                            {
                                if (IsRaffleCode(eventID))
                                {
                                    DataModel.Model.Event evt = events.Find(item => FormatValue.IsEqual(item.Code, eventID));
                                    if (FormatValue.NotNull(evt))
                                    {
                                        eventGuid = evt.EventID;
                                    }
                                }
                                else if (FormatValue.IsSlug(eventID))
                                {
                                    DataModel.Model.Event evt = events.Find(item => FormatValue.IsEqual(item.Slug, eventID));
                                    if (FormatValue.NotNull(evt))
                                    {
                                        eventGuid = evt.EventID;
                                    }
                                }
                            }
                            break;

                        case EventType.Type.Event:
                        case EventType.Type.Ticket:
                            {
                                if (IsEventCode(eventID))
                                {
                                    DataModel.Model.Event evt = events.Find(item => FormatValue.IsEqual(item.Code, eventID));
                                    if (FormatValue.NotNull(evt))
                                    {
                                        eventGuid = evt.EventID;
                                    }
                                }
                                else if (FormatValue.IsSlug(eventID))
                                {
                                    DataModel.Model.Event evt = events.Find(item => FormatValue.IsEqual(item.Slug, eventID));
                                    if (FormatValue.NotNull(evt))
                                    {
                                        eventGuid = evt.EventID;
                                    }
                                }
                            }
                            break;
                    }
                }
            }

            return eventGuid;
        }
    }
}
