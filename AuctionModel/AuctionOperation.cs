using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Auction.Model
{
    public class AuctionOperation : BaseLambdaClass
    {
        public static async Task<bool> IsActiveAuctionAsync(string eventID, ILambdaContext context)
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

        public static async Task ThrowIfNotAllowAsync(string auctionItemID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(auctionItemID))
            {
                AuctionItemDb dbAuctionItem = await DbCRUD<AuctionItemDb>.ReadAsync(auctionItemID, context);
                if (FormatValue.NotNull(dbAuctionItem))
                {
                    //if ((dbAuctionItem.EndDateTime < DateTime.UtcNow) || (StatusStateType.StringToStatus(dbAuctionItem.StatusState) == StatusStateType.Type.Closed))
                    if (StatusStateType.StringToStatus(dbAuctionItem.StatusState) == StatusStateType.Type.Closed)
                    {
                        throw ResponseStatusFactory.BadRequest($"This auction item is closed. Update or bidding is not allow.");
                    }
                }
            }
        }

        public static async Task UpdateAuctionItemAsync(string accountID, string eventID, string auctionItemID, UpdateAuctionItemRequest request, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(request))
                {
                    await ThrowIfNotAllowAsync(auctionItemID, context);
                        
                    // does the default store exists?
                    AuctionItemDb dbItem = await DbCRUD<AuctionItemDb>.ReadAsync(auctionItemID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        AuctionItem item = request.AuctionItem;
                        if (FormatValue.NotNull(item))
                        {
                            string imageUrl = dbItem.ImageUrl;
                            if (ChannelImageSource.HasSource(item.Image, item.ImageUri))
                            {
                                imageUrl = await UploadAuctionItemImageAsync(accountID, auctionItemID, item.Image, context, item.ImageUri);
                            }

                            await DbCRUD<AuctionItemDb>.UpdateAsync(request.AuctionItemID, context, put: () =>
                                new AuctionItemDb
                                {
                                    Name = FormatValue.NotEmptyValue(item.Name) ? item.Name : dbItem.Name,
                                    Description = FormatValue.NotEmptyValue(item.Description) ? item.Description : dbItem.Description,
                                    ImageUrl = FormatValue.NotEmptyValue(imageUrl) ? imageUrl : dbItem.ImageUrl,
                                    VideoUrl = FormatValue.NotEmptyValue(item.VideoUrl) ? item.VideoUrl : dbItem.VideoUrl,
                                    AccountID = FormatValue.NotEmptyValue(accountID) ? accountID : dbItem.AccountID,
                                    EventID = FormatValue.NotEmptyValue(eventID) ? eventID : dbItem.EventID,
                                    Terms = FormatValue.NotEmptyValue(item.Terms) ? item.Terms : dbItem.Terms,
                                    Condition = FormatValue.NotEmptyValue(item.Condition) ? item.Condition : dbItem.Condition,
                                    Category = FormatValue.NotEmptyValue(item.Category) ? item.Category : dbItem.Category,
                                    SellBy = FormatValue.NotEmptyValue(item.SellBy) ? item.SellBy : dbItem.SellBy,
                                    StatusState = FormatValue.NotEmptyValue(item.StatusState) ? item.StatusState : dbItem.StatusState,
                                    ClosedReason = FormatValue.NotEmptyValue(item.ClosedReason) ? item.ClosedReason : dbItem.ClosedReason,
                                    WinnerContactInfo = FormatValue.NotNull(item.WinnerContactInfo) ? item.WinnerContactInfo : dbItem.WinnerContactInfo,
                                    WinningPrice = item.WinningPrice > 0 ? item.WinningPrice : dbItem.WinningPrice,
                                    BidIncrement = item.BidIncrement > 0 ? item.BidIncrement : dbItem.BidIncrement,
                                    CurrentBidPrice = item.CurrentBidPrice > 0 ? item.CurrentBidPrice : dbItem.CurrentBidPrice,
                                    ReservePrice = item.ReservePrice > 0 ? item.ReservePrice : dbItem.ReservePrice,
                                    StartBidPrice = item.StartBidPrice > 0 ? item.StartBidPrice : dbItem.StartBidPrice,
                                    EndDateTime = FormatValue.DateDefined(item.EndDateTime) ? item.EndDateTime : dbItem.EndDateTime,
                                    StartDateTime = FormatValue.DateDefined(item.StartDateTime) ? item.StartDateTime : dbItem.StartDateTime,
                                    IsSilent = item.IsSilent != dbItem.IsSilent ? item.IsSilent : dbItem.IsSilent,
                                    LastUpdate = DefaultValue.UtcNow(),
                                    EstimatedValue = item.EstimatedValue >= 0 ? item.EstimatedValue : dbItem.EstimatedValue,
                                });

                            await RefreshAuctionItemsCacheAsync(eventID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AuctionOperation::UpdateAuctionItem", ex, context);
                throw;
            }
        }

        public static async Task<string> UploadAuctionItemImageAsync(string accountID, string auctionItemID, string base64Image, ILambdaContext context, string imageUri = "")
        {
            return await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.AuctionItem), auctionItemID, base64Image, imageUri, context);
        }

        public static async Task<bool> AuctionItemExistsAsync(string eventID, string name, ILambdaContext context)
        {
            List<AuctionItem> items = await GetAuctionItemsAsync(eventID, context);
            AuctionItem item = items.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(item);
        }

        public static async Task<string> CreateAuctionItemAsync(string accountID, string eventID, CreateAuctionItemRequest request, ILambdaContext context)
        {
            string itemID = "";
            try
            {
                if (FormatValue.NotNull(request))
                {
                    AuctionItem item = request.AuctionItem;
                    if (FormatValue.NotNull(item))
                    {
                        if (await AuctionItemExistsAsync(eventID, item.Name, context))
                        {
                            throw ResponseStatusFactory.Conflict($"An item named {item.Name} already exist!");
                        }
                        else
                        {
                            itemID = FormatValue.NewID();
                            AuctionItemDb dbItem = new AuctionItemDb()
                            {
                                VideoUrl = item.VideoUrl,
                                Terms = item.Terms,
                                AccountID = accountID,
                                StartDateTime = item.StartDateTime,
                                StartBidPrice = item.StartBidPrice,
                                SellBy = item.SellBy,
                                ReservePrice = item.ReservePrice,
                                AuctionItemID = itemID,
                                BidIncrement = item.BidIncrement,
                                Category = item.Category,
                                Condition = item.Condition,
                                Description = item.Description,
                                EndDateTime = item.EndDateTime,
                                EventID = eventID,
                                Name = item.Name,
                                ImageUrl = await UploadAuctionItemImageAsync(accountID, itemID, item.Image, context, item.ImageUri),
                                IsSilent = item.IsSilent,
                                EstimatedValue = item.EstimatedValue,
                                Runway = GetAlias(context),
                            };

                            await DbCRUD<AuctionItemDb>.CreateAsync(dbItem, context);

                            await RefreshAuctionItemsCacheAsync(eventID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AuctionOperation::CreateAuctionItemAsync", ex, context);
                throw;
            }

            return itemID;
        }

        public static AuctionItem AuctionItemFromDb(AuctionItemDb dbItem, ILambdaContext context)
        {
            AuctionItem item = null;

            if (FormatValue.NotNull(dbItem))
            {
                item = new AuctionItem()
                {
                    AuctionItemID = dbItem.AuctionItemID,
                    BidIncrement = dbItem.BidIncrement,
                    Category = dbItem.Category,
                    Condition = dbItem.Condition,
                    CurrentBidPrice = dbItem.CurrentBidPrice,
                    Description = dbItem.Description,
                    ImageUrl = dbItem.ImageUrl,
                    Name = dbItem.Name,
                    ReservePrice = dbItem.ReservePrice,
                    SellBy = dbItem.SellBy,
                    StartBidPrice = dbItem.StartBidPrice,
                    Terms = dbItem.Terms,
                    VideoUrl = dbItem.VideoUrl,
                    StatusState = dbItem.StatusState,
                    ClosedReason = dbItem.ClosedReason,
                    AccountID = dbItem.AccountID,
                    EventID = dbItem.EventID,
                    IsSilent = dbItem.IsSilent,
                    WinnerContactInfo = dbItem.WinnerContactInfo,
                    WinningPrice = dbItem.WinningPrice,
                    StartDateTime = dbItem.StartDateTime,
                    EndDateTime = dbItem.EndDateTime,
                    EstimatedValue = dbItem.EstimatedValue,
                };
            }

            return item;
        }

        public static async Task<List<AuctionItem>> GetAuctionItemsByStatusAsync(string statusState, ILambdaContext context)
        {
            List<AuctionItem> items = new List<AuctionItem>();
            try
            {
                if (FormatValue.NotEmptyValue(statusState))
                {
                    items = new List<AuctionItem>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_StatusState", new AttributeValue(statusState));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "AuctionItem",
                        IndexName = "StatusState-index",
                        KeyConditionExpression = "StatusState = :v_StatusState",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<AuctionItemDb> itemDbs = DbCRUD<AuctionItemDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(itemDbs))
                    {
                        await foreach (AuctionItemDb itemDb in itemDbs)
                        {
                            items.Add(AuctionItemFromDb(itemDb, context));
                        }
                    }        
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AuctionOperation::GetAuctionItemsByStatus", ex, context);
                throw;
            }
            return items;
        }

        public static async Task<List<AuctionItem>> GetAuctionItemsByStatusAsync(string eventID, string statusState, ILambdaContext context)
        {
            List<AuctionItem> statusItems = new List<AuctionItem>();
            try
            {
                if (FormatValue.NotEmptyValue(eventID))
                {
                    List<AuctionItem> allItems = await GetAuctionItemsAsync(eventID, context);
                    foreach (AuctionItem item in allItems)
                    {
                        if (FormatValue.IsEqual(item.StatusState, statusState)) 
                        {
                            statusItems.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AuctionOperation::GetAuctionItemsByStatus", ex, context);
                throw;
            }

            return statusItems;
        }

        public static async Task<List<AuctionItem>> GetAuctionItemsAsync(string eventID, ILambdaContext context, bool useCache = true)
        {
            List<AuctionItem> items = null;
            try
            {
                if (FormatValue.NotEmptyValue(eventID))
                {
                    if (useCache)
                    {
                        items = MemcachedStore.Get<List<AuctionItem>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.AUCTION_EVENT_ITEMS_FORMAT_KEY, eventID), context);
                    }

                    if (FormatValue.IsNull(items))
                    {
                        items = new List<AuctionItem>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_EventID", new AttributeValue(eventID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "AuctionItem",
                            IndexName = "EventID-index",
                            KeyConditionExpression = "EventID = :v_EventID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<AuctionItemDb> itemDbs = DbCRUD<AuctionItemDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(itemDbs))
                        {
                            await foreach (AuctionItemDb itemDb in itemDbs)
                            {
                                items.Add(AuctionItemFromDb(itemDb, context));
#if false
                                // only show open prizes
                                if (FormatValue.NotEqual(StatusStateType.StatusToString(StatusStateType.Type.Closed), itemDb.StatusState))
                                {
                                    items.Add(AuctionItemFromDb(itemDb, context));
                                }
#endif
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(items))
                                {
                                    if (items.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<AuctionItem>>(MemcachedStore.GetCacheKey(MemcachedStore.AUCTION_EVENT_ITEMS_FORMAT_KEY, eventID), items, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AuctionOperation::GetAuctionItems", ex, context);
                throw;
            }
            return items;
        }

        public static async Task<AuctionItem> GetAuctionItemAsync(string eventID, string auctionItemID, ILambdaContext context, bool useCache = true)
        {
            AuctionItem item = null;

            List<AuctionItem> items = await GetAuctionItemsAsync(eventID, context, useCache);
            if (FormatValue.NotNull(items))
            {
                item = items.Find(item => FormatValue.IsEqual(item.AuctionItemID, auctionItemID));
            }

            return item;
        }

        public static async Task RemoveAuctionItemAsync(string eventID, string auctionItemID, ILambdaContext context)
        {
            try
            {
                // if it's open, don't allow a prize to be deleted
                EventDb dbEvent = await DbCRUD<EventDb>.ReadAsync(eventID, context);
                if (FormatValue.NotNull(dbEvent))
                {
                    if (dbEvent.Display)
                    {
                        throw ResponseStatusFactory.Conflict($"An auction event is open! Removing an item from an open auction event is not allow.");                        
                    }
                }

                if (FormatValue.NotEmptyValue(auctionItemID))
                {
                    AuctionItemDb dbItem = await DbCRUD<AuctionItemDb>.ReadAsync(auctionItemID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<AuctionItemDb>.DeleteAsync(auctionItemID, context);
                        await RefreshAuctionItemsCacheAsync(eventID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AuctionOperation::RemoveAuctionItem", ex, context);
                throw;
            }
        }

        public static async Task RefreshAuctionItemsCacheAsync(string eventID, ILambdaContext context, bool checkCacheExists=true)
        {
            // update cache
            List<AuctionItem> items = null;

            if (FormatValue.NotEmptyValue(eventID))
            {
                if (checkCacheExists)
                {
                    items = MemcachedStore.Get<List<AuctionItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.AUCTION_EVENT_ITEMS_FORMAT_KEY, eventID), context);
                }

                if (FormatValue.NotNull(items) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    items = await GetAuctionItemsAsync(eventID, context, false);
                    if (FormatValue.NotNull(items))
                    {
                        if (items.Count >= 0)
                        {
                            MemcachedStore.AddOrUpdate<List<AuctionItem>>(MemcachedStore.GetCacheKey(MemcachedStore.AUCTION_EVENT_ITEMS_FORMAT_KEY, eventID), items, context);
                        }
                    }
                }
            }
        }

        public static async Task<bool> HasAuctionWinnerAsync(string eventID, ILambdaContext context)
        {
            bool hasWinner = false;

            List<AuctionItem> auctionItems = await GetAuctionItemsAsync(eventID, context);
            foreach (AuctionItem item in auctionItems) 
            {
                if (FormatValue.NotNull(item)) 
                {
                    if (FormatValue.NotNull(item.WinnerContactInfo)) 
                    {
                        hasWinner = true;
                        break;
                    }
                }
            }

            return hasWinner;
        }

        public static async Task<string> GenerateTransactionNumberAsync(string id, ILambdaContext context, int numberLength = 10)
        {
            string number = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                number = await DataOperation.GenerateUniqueNumberAsync(PrefixType.TypeToString(PrefixType.Type.Auction), 
                    id, IDType.TypeToString(IDType.Type.AuctionItem), context, numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }
    }
}
