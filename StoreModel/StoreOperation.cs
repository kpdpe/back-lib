using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.PromoCode.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Store.Model
{
    public class StoreOperation : BaseLambdaClass
    {
        private static void ValidatePrintOnDemandProduct(StoreFrontItem item, PrintOnDemandProduct product)
        {
            if (product == null) return;
            if (product.Variants == null || product.Variants.Any(pair => string.IsNullOrWhiteSpace(pair.Key) || string.IsNullOrWhiteSpace(pair.Value)))
                throw ResponseStatusFactory.BadRequest("Print-on-demand mappings require provider names and variant IDs.");
            if (product.Variants.Count > 0 && (item.ManageInventory || !item.RequireShippingAddress || item.HasAttributes || item.Attributes?.Count > 0))
                throw ResponseStatusFactory.BadRequest("Print-on-demand products require shipping, no local inventory, and one store item per variant (size/color).");
        }
        public static async Task<List<StoreFront>> GetStoreFrontsAsync(GetStoreFrontsRequest getRequest, ILambdaContext context)
        {
            List<StoreFront> storeFronts = null;
            try
            {
                // check cache first 
                storeFronts = MemcachedStore.Get<List<StoreFront>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORES_FORMAT_KEY, getRequest.AccountID), context);

                if (FormatValue.IsNull(storeFronts))
                {
                    var response = await InvokeAsync("scanpay_get_stores", JsonConvert.SerializeObject(getRequest), context);
                    if (FormatValue.NotNull(response))
                    {
                        string payload = MemoryStreamToString(response.Payload);
                        if (FormatValue.NotEmptyValue(payload))
                        {
                            GetStoreFrontsResponse getResponse = JsonConvert.DeserializeObject<GetStoreFrontsResponse>(payload);
                            if (FormatValue.NotNull(getResponse))
                            {
                                storeFronts = getResponse.StoreFronts;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreFrontsAsync", ex, context);
                throw;
            }

            return storeFronts;
        }

        public static async Task<List<StoreFrontOrder>> GetOrdersAsync(GetOrdersRequest getRequest, ILambdaContext context)
        {
            List<StoreFrontOrder> orders = new List<StoreFrontOrder>();
            try
            {
                var response = await InvokeAsync("scanpay_get_orders", JsonConvert.SerializeObject(getRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        GetOrdersResponse getResponse = JsonConvert.DeserializeObject<GetOrdersResponse>(payload);
                        if (FormatValue.NotNull(getResponse))
                        {
                            orders = getResponse.Orders;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetOrdersAsync", ex, context);
                throw;
            }

            return orders;
        }

        public static async Task<List<StoreFrontOrderItem>> GetOrderItemsAsync(GetOrderItemsRequest getRequest, ILambdaContext context)
        {
            List<StoreFrontOrderItem> orderItems = new List<StoreFrontOrderItem>();
            try
            {
                var response = await InvokeAsync("scanpay_get_order_items", JsonConvert.SerializeObject(getRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        orderItems = JsonConvert.DeserializeObject<List<StoreFrontOrderItem>>(payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetOrderItemsAsync", ex, context);
                throw;
            }

            return orderItems;
        }

        public static async Task<TrackStoreInventoryDetails> TrackInventoryAsync(string accountID, string orderID, ILambdaContext context)
        {
            //!TODO update inventory tracking after successful payment of an order
            TrackStoreInventoryDetails trackingDetails = null;
            if (FormatValue.NotEmptyValue(orderID))
            {
                GetOrderItemsRequest getRequest = new GetOrderItemsRequest()
                {
                    AccountID = accountID,
                    OrderID = orderID
                };

                List<StoreFrontOrderItem> orderItems = await GetOrderItemsAsync(getRequest, context);
                if (FormatValue.NotNull(orderItems))
                {
                    ProcessOrder processOrder = new ProcessOrder(orderID, orderItems, context);
                    await processOrder.DoItAsync();

                    trackingDetails = new TrackStoreInventoryDetails()
                    {
                        CampaignOrderInfos = processOrder.GetCampaignOrderInfos(),
                        Email = processOrder.GetEmail(),
                        OrganizationID = accountID,
                        OrganizationName = await BaseAccount.GetOrganizationNameAsync(accountID, context),
                        ShippingAddress = processOrder.GetShippingAddress(),
                        TotalAmount = processOrder.GetTotalAmount()
                    };

                }
            }

            return trackingDetails;
        }

        public static async Task<List<StoreFront>> GetStoreFrontsAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<StoreFront> storeFronts = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        storeFronts = MemcachedStore.Get<List<StoreFront>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORES_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(storeFronts))
                    {
                        storeFronts = new List<StoreFront>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "StoreFront",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<StoreFrontDb> storeFrontDbs = DbCRUD<StoreFrontDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(storeFrontDbs))
                        {
                            await foreach (StoreFrontDb storeFrontDb in storeFrontDbs)
                            {
                                string code = storeFrontDb.Code;
                                string slug = storeFrontDb.Slug;

                                if(FormatValue.EmptyValue(storeFrontDb.Slug))
                                {
                                    slug = FormatValue.Slugify(storeFrontDb.Name);
                                }

                                if(FormatValue.EmptyValue(storeFrontDb.Code))
                                {
                                    code = FormatValue.GetCode(PrefixType.TypeToString(PrefixType.Type.Store));
                                }

                                if (FormatValue.EmptyValue(storeFrontDb.Slug) || FormatValue.EmptyValue(storeFrontDb.Code))
                                {
                                    // backward compatible
                                    await DbCRUD<StoreFrontDb>.UpdateAsync(storeFrontDb.StoreFrontID, context, put: () =>
                                    new StoreFrontDb
                                    {
                                        Slug = slug,
                                        Code = code,
                                        LastUpdate = DefaultValue.UtcNow()
                                    });
                                }

                                string campaign = "General Fund";
                                if (FormatValue.NotEmptyValue(storeFrontDb.CampaignID))
                                {
                                    CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(storeFrontDb.CampaignID, context);
                                    if (FormatValue.NotNull(dbCampaign))
                                    {
                                        campaign = dbCampaign.CampaignName;
                                    }
                                }

                                StoreFront storeFront = new StoreFront()
                                {
                                    Description = storeFrontDb.Description,
                                    ImageUrl = FormatValue.NotEmptyValue(storeFrontDb.ImageUrl) ? storeFrontDb.ImageUrl : S3FileLocation.DEFAULT_STORE_IMAGE,
                                    Name = storeFrontDb.Name,
                                    AccountID = storeFrontDb.AccountID,
                                    StoreFrontID = storeFrontDb.StoreFrontID,
                                    CampaignID = storeFrontDb.CampaignID,
                                    Campaign = campaign,
                                    StatusState = storeFrontDb.StatusState,
                                    Open = storeFrontDb.Display,
                                    RequireAdditionalInfo = storeFrontDb.RequireAdditionalInfo,
                                    QRCodeUrl = storeFrontDb.QRCodeUrl,
                                    TinyUrlShortCode = FormatValue.NotEmptyValue(storeFrontDb.TinyUrlShortCode) ? storeFrontDb.TinyUrlShortCode
                                        : await CreateShopTinyUrlShortCodeAsync(storeFrontDb.AccountID, storeFrontDb.StoreFrontID, context),
                                    Slug = slug,
                                    Code = code
                                };

                                storeFronts.Add(storeFront);
                            }

                            if (useCache)
                            {
                                MemcachedStore.AddOrUpdate<List<StoreFront>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORES_FORMAT_KEY, accountID), storeFronts, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreFronts", ex, context);
                throw;
            }

            return storeFronts;
        }

        public static async Task<List<StoreFront>> GetCampaignStoreFrontsAsync(string accountID, string campaignID, ILambdaContext context)
        {
            List<StoreFront> campaignStoreFronts = new List<StoreFront>();

            List<StoreFront> storeFronts = await GetStoreFrontsAsync(accountID, context);
            foreach (StoreFront storeFront in storeFronts)
            {
                if (FormatValue.IsEqual(storeFront.CampaignID, campaignID))
                {
                    campaignStoreFronts.Add(storeFront);
                }
            }

            return campaignStoreFronts;
        }

        public static async Task<StoreFront> StoreExistsAsync(string accountID, string campaignID, string name, ILambdaContext context)
        {
            List<StoreFront> campaignStoreFronts = await GetCampaignStoreFrontsAsync(accountID, campaignID, context);
            return campaignStoreFronts.Find(item => FormatValue.IsEqual(item.Name, name));
        }

        public static async Task RefreshStoreFrontsCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<StoreFront> stores = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    stores = MemcachedStore.Get<List<StoreFront>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORES_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(stores) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    stores = await GetStoreFrontsAsync(accountID, context, false);

                    if (stores.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<StoreFront>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_STORES_FORMAT_KEY, accountID), stores, context);
                    }
                }
            }
        }

        public static async Task<string> CreateStoreAsync(string accountID, string campaignID, string name, string description, string base64Image, ILambdaContext context, bool requireAdditionalInfo = false, string imageUri = "", string? creationSource = null, string? sourceRecommendationID = null, string? sourceJourneyID = null, string? createdByUserID = null)
        {
            string storeFrontID = "";

            try
            {
                var provenance = await CreationProvenance.ResolveAsync(accountID, "store", creationSource,
                    sourceRecommendationID, sourceJourneyID, createdByUserID, context);
                if (FormatValue.IsNull(await StoreExistsAsync(accountID, campaignID, name, context)))
                {
                    storeFrontID = FormatValue.NewID();
                    string imageUrl = "";
                    if (ChannelImageSource.HasSource(base64Image, imageUri))
                    {
                        imageUrl = await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.StoreFront), storeFrontID, base64Image, imageUri, context);
                    }
                    else
                    {
                        // no image -- use campaign image as a default
                        imageUrl = S3FileLocation.DEFAULT_STORE_IMAGE;
                    }

                    string qrCodeUrl = await CreateStoreQRCodeAsync(accountID, storeFrontID, context);

                    StoreFrontDb dbStore = new StoreFrontDb()
                    {
                        CreationSource = provenance.Source,
                            SourceRecommendationID = provenance.RecommendationID,
                            SourceJourneyID = provenance.JourneyID,
                            CreatedByUserID = provenance.CreatedByUserID,
                        RequireAdditionalInfo = requireAdditionalInfo,
                        AccountID = accountID,
                        StoreFrontID = storeFrontID,
                        CreateDate = DateTime.UtcNow,
                        Description = description,
                        Name = name,
                        ImageUrl = imageUrl,
                        CampaignID = campaignID,
                        QRCodeUrl = qrCodeUrl,
                        TinyUrlShortCode = await CreateShopTinyUrlShortCodeAsync(accountID, storeFrontID, context),
                        Slug = FormatValue.Slugify(name),
                        Code = FormatValue.GetCode(PrefixType.TypeToString(PrefixType.Type.Store)),
                        Runway = GetAlias(context)
                    };

                    await DbCRUD<StoreFrontDb>.CreateAsync(dbStore, context);

                    // refresh the cache to reflect the newly added store
                    await RefreshStoreFrontsCacheAsync(accountID, context, false);

                    // add campaign reference
                    await CampaignOperation.AddCampaignReferenceAsync(campaignID, context);

                    // check for crm event trigger
                    StorePayload payload = new StorePayload()
                    {
                        OrganizationID = accountID,
                        StoreID = storeFrontID
                    };

                    ProcessTriggerEventRequest request = new ProcessTriggerEventRequest()
                    {
                        OrganizationID = accountID,
                        TriggerEventType = CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenStore),
                        TriggerEventPayload = JsonConvert.SerializeObject(payload)
                    };
                    await EventOperation.ProcessTriggerEventAsync(request, context);
                }
                else
                {
                    throw ResponseStatusFactory.Conflict($"A store already existed for {name} with id={campaignID}");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::CreateStore", ex, context);
                throw;
            }

            return storeFrontID;
        }

        public static async Task<string> UpdateStoreAsync(string accountID, string storeFrontID, string campaignID, string name, string description, string base64Image, bool open, bool deleteImage, ILambdaContext context, bool? requireAdditionalInfo = null, string imageUri = "")
        {
            try
            {
                // does the default store exists?
                StoreFrontDb dbStore = await DbCRUD<StoreFrontDb>.ReadAsync(storeFrontID, context);
                if (FormatValue.NotNull(dbStore))
                {
                    string imageUrl = "";
                    if (ChannelImageSource.HasSource(base64Image, imageUri))
                    {
                        imageUrl = await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.StoreFront), storeFrontID, base64Image, imageUri, context);
                    }
                    else
                    {
                        imageUrl = dbStore.ImageUrl;
                        if (deleteImage)
                        {
                            imageUrl = S3FileLocation.DEFAULT_STORE_IMAGE;
                        }
                        else
                        {
                            imageUrl = dbStore.ImageUrl;
                        }
                    }

                    bool display = dbStore.Display != open ? open : dbStore.Display;

                    if (FormatValue.NotEmptyValue(campaignID))
                    {
                        await DbCRUD<StoreFrontDb>.UpdateAsync(storeFrontID, context, put: () => new StoreFrontDb
                        {
                            Name = FormatValue.NotEmptyValue(name) ? name : dbStore.Name,
                            Slug = FormatValue.NotEmptyValue(name) ? FormatValue.Slugify(name) : dbStore.Name,
                            CampaignID = FormatValue.NotEmptyValue(campaignID) ? campaignID : dbStore.CampaignID,
                            Description = FormatValue.NotEmptyValue(description) ? description : dbStore.Description,
#if false
                            StatusState = open ? StatusStateType.StatusToString(StatusStateType.Type.Open) : StatusStateType.StatusToString(StatusStateType.Type.Closed),
#endif
                            Display = display,
                            RequireAdditionalInfo = requireAdditionalInfo ?? dbStore.RequireAdditionalInfo,
                            ImageUrl = imageUrl,
                            LastUpdate = DefaultValue.UtcNow()
                        });

                        // decrement old
                        await CampaignOperation.DecrementCampaignReferenceAsync(dbStore.CampaignID, context);

                        // add reference to new
                        await CampaignOperation.AddCampaignReferenceAsync(campaignID, context);

                    }
                    else
                    {
                        await DbCRUD<StoreFrontDb>.UpdateAsync(storeFrontID, context, put: () => new StoreFrontDb
                        {
                            Name = FormatValue.NotEmptyValue(name) ? name : dbStore.Name,
                            Description = FormatValue.NotEmptyValue(description) ? description : dbStore.Description,
#if false
                            StatusState = open ? StatusStateType.StatusToString(StatusStateType.Type.Open) : StatusStateType.StatusToString(StatusStateType.Type.Closed),
#endif
                            Display = display,
                            RequireAdditionalInfo = requireAdditionalInfo ?? dbStore.RequireAdditionalInfo,
                            ImageUrl = imageUrl,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                    }

                    await RefreshStoreFrontsCacheAsync(accountID, context, false);

                    if (display) 
                    {
                        // open store
                        await NotificationOperation.TriggerCRMEventAsync(accountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenStore), 
                            EventType.TypeToString(EventType.Type.Store), storeFrontID, context);
                    } 
                    else 
                    {
                        // close store
                        await NotificationOperation.TriggerCRMEventAsync(accountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.CloseStore),
                            EventType.TypeToString(EventType.Type.Store), storeFrontID, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::UpdateStore", ex, context);
                throw;
            }

            return storeFrontID;
        }

        public static async Task RemoveStoreAsync(string accountID, string storeFrontID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(storeFrontID))
                {
                    bool isActive = await IsActiveStoreAsync(storeFrontID, context);
                    if (isActive)
                    {
                        throw ResponseStatusFactory.Forbidden($"Store is active, cannot be removed!");
                    }

                    StoreFrontDb dbStore = await DbCRUD<StoreFrontDb>.ReadAsync(storeFrontID, context);
                    if (FormatValue.NotNull(dbStore))
                    {
                        if (StatusStateType.StringToStatus(dbStore.StatusState) != StatusStateType.Type.Closed)
                        {
                            List<TransactionAmount> storeDonations = await DataOperation.GetTransactionDataAsync(storeFrontID, context);
                            if (storeDonations.Count > 0)
                            {
                                // close the event instead of removing it
                                await DbCRUD<StoreFrontDb>.UpdateAsync(storeFrontID, context, put: () => new StoreFrontDb
                                {
                                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Closed),
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                            }
                            else
                            {
                                // Remove store items, if not imported by other stores
                                await RemoveStoreItemsAsync(accountID, storeFrontID, context);

                                // remove it from dbase
                                await DbCRUD<StoreFrontDb>.DeleteAsync(storeFrontID, context);

                                // decrement the reference count
                                await CampaignOperation.DecrementCampaignReferenceAsync(dbStore.CampaignID, context);
                            }

                            // refresh cache
                            await RefreshStoreFrontsCacheAsync(accountID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::RemoveStore", ex, context);
                throw;
            }
        }

        public static async Task<StoreFront> GetStoreFrontAsync(string accountID, string storeFrontID, ILambdaContext context)
        {
            StoreFront storeFront = null;
            try
            {
                List<StoreFront> storeFronts = await GetStoreFrontsAsync(accountID, context);
                if (FormatValue.NotNull(storeFronts))
                {
                    storeFront = storeFronts.Find(item => FormatValue.IsEqual(item.StoreFrontID, storeFrontID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreFront", ex, context);
                throw;
            }
            if (storeFront != null)
                storeFront.DataFields = await DataOperation.GetDataFieldsAsync(storeFrontID, context) ?? new List<DataField>();
            return storeFront;
        }

        public static async Task AddStoreItemsAsync(string accountID, string storeFrontID, List<StoreFrontItem> items, ILambdaContext context)
        {
            foreach (var product in items) ValidatePrintOnDemandProduct(product, product.PrintOnDemand);
            foreach (StoreFrontItem item in items)
            {
                StoreFrontItem foundItem = await ItemExistsAsync(accountID, item, context);
                if (FormatValue.IsNull(foundItem))
                {
                    if (item.HasAttributes)
                    {
                        if(item.Attributes.Count > 2)
                        {
                            throw ResponseStatusFactory.BadRequest($"Store item - {item.Name} has more than 2 attributes! No more than 2 attributes are supported at this time.");
                        }
                    }

                    List<StoreInventoryFieldItem> inventoryFieldItems = null;

                    string storeFrontItemID = FormatValue.NewID();

                    string imageUrl = await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.StoreFrontItem), storeFrontItemID, item.Image, item.ImageUri, context);

                    // check if attributes has changed - if changed, adjust inventory field items accordingly
                    if (item.ManageInventory)
                    {
                        if (FormatValue.NotNull(item.Attributes))
                        {
                            // attributes have changed - create the matrix
                            inventoryFieldItems = CreateInventoryMatrix(item.Attributes, context);
                        }
                    }

                    StoreFrontItemDb dbItem = new StoreFrontItemDb()
                    {
                        PrintOnDemand = item.PrintOnDemand,
                        StoreFrontItemID = storeFrontItemID,
                        StoreFrontID = storeFrontID,
                        CreateDate = DateTime.UtcNow,
                        Description = item.Description,
                        ImageUrl = imageUrl,
                        MaximumNumberAllow = item.MaximumNumberAllow,
                        MinimumNumberAllow = item.MinimumNumberAllow,
                        Name = item.Name,
                        Price = item.Price,
                        AccountID = accountID,
                        Attributes = item.Attributes,
                        HasAttributes = item.HasAttributes,
                        ManageInventory = item.ManageInventory,
                        InventoryFieldItems = inventoryFieldItems,
                        RequireShippingAddress = item.RequireShippingAddress,
                        Runway = GetAlias(context)
                    };

                    await DbCRUD<StoreFrontItemDb>.CreateAsync(dbItem, context);

                    // assign it to the store
                    StoreFrontItemsDb dbStoreItems = new StoreFrontItemsDb()
                    {
                        AccountID = accountID,
                        StoreFrontID = storeFrontID,
                        StoreFrontItemID = storeFrontItemID,
                        StoreFrontItemsID = FormatValue.NewID(),
                        Runway = GetAlias(context)
                    };

                    await DbCRUD<StoreFrontItemsDb>.CreateAsync(dbStoreItems, context);
                }
                else
                {
                    throw ResponseStatusFactory.Conflict($"Store item - {item.Name} exists already!");
                }
            }

            await RefreshStoreFrontItemsCacheAsync(accountID, context, false);
        }

        public static async Task<StoreFrontItem> ItemExistsAsync(string accountID, StoreFrontItem storeFrontItem, ILambdaContext context)
        {
            List<StoreFrontItem> storeFrontItems = await GetStoreItemsAsync(accountID, context);
            return storeFrontItems.Find(item => FormatValue.IsEqual(item.Name, storeFrontItem.Name));
        }

        protected static List<StoreInventoryFieldItem> CreateInventoryMatrix(List<StoreFrontItemAttribute> attributes, ILambdaContext context)
        {
            List<StoreInventoryFieldItem> inventoryFieldItems = null;
            if (FormatValue.NotNull(attributes))
            {
                inventoryFieldItems = new List<StoreInventoryFieldItem>();

                if (attributes.Count == 1)
                {
                    if (attributes[0].Fields.Count > 0)
                    {
                        for (int i = 0; i < attributes[0].Fields.Count; i++)
                        {
                            if (attributes[0].Fields[i].Available)
                            {
                                StoreInventoryFieldItem fieldItem = new StoreInventoryFieldItem()
                                {
                                    Fields = new List<KeyValue>()
                                {
                                    new KeyValue()
                                    {
                                        Key = attributes[0].Name,
                                        Value = attributes[0].Fields[i].Label
                                    }
                                },
                                    Threshold = 0,
                                    NumberOnHand = 0
                                };

                                inventoryFieldItems.Add(fieldItem);
                            }
                        }
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"Attribute({attributes[0].Name}) fields are empty!");
                    }
                }
                else if (attributes.Count == 2)
                {
                    if (FormatValue.NotNull(attributes[0].Fields) && FormatValue.NotNull(attributes[1].Fields))
                    {
                        for (int i = 0; i < attributes[0].Fields.Count; i++)
                        {
                            for (int j = 0; j < attributes[1].Fields.Count; j++)
                            {
                                if (attributes[0].Fields[i].Available && attributes[1].Fields[j].Available)
                                {
                                    StoreInventoryFieldItem fieldItem = new StoreInventoryFieldItem()
                                    {
                                        Fields = new List<KeyValue>()
                                        {
                                            new KeyValue()
                                            {
                                                Key = attributes[0].Name,
                                                Value = attributes[0].Fields[i].Label
                                            },
                                            new KeyValue()
                                            {
                                                Key = attributes[1].Name,
                                                Value = attributes[1].Fields[j].Label
                                            }
                                        },
                                            
                                        Threshold = 0,
                                        NumberOnHand = 0
                                    };

                                    inventoryFieldItems.Add(fieldItem);
                                }
                            }
                        }
                    }
                }
                else
                {
                    //throw new Exception($"Only 1 or 2 attributes are supported for inventory matrix!");
                }

            }
            return inventoryFieldItems;
        }

        public static async Task<List<StoreFrontItem>> GetStoreItemsAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<StoreFrontItem> storeFrontItems = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        storeFrontItems = MemcachedStore.Get<List<StoreFrontItem>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORE_ITEMS_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(storeFrontItems))
                    {
                        storeFrontItems = new List<StoreFrontItem>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "StoreFrontItem",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<StoreFrontItemDb> dbItems = DbCRUD<StoreFrontItemDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(dbItems))
                        {
                            await foreach (StoreFrontItemDb dbItem in dbItems)
                            {
                                StoreFrontItem StoreFrontItem = new StoreFrontItem()
                                {
                                    PrintOnDemand = dbItem.PrintOnDemand,
                                    Description = dbItem.Description,
                                    
                                    ImageUrl = dbItem.ImageUrl,
                                    MaximumNumberAllow = dbItem.MaximumNumberAllow,
                                    MinimumNumberAllow = dbItem.MinimumNumberAllow,
                                    Name = dbItem.Name,
                                    Price = dbItem.Price,
                                    StoreFrontItemID = dbItem.StoreFrontItemID,
                                    AccountID = dbItem.AccountID,
                                    HasAttributes = dbItem.HasAttributes,
                                    ManageInventory = dbItem.ManageInventory,
                                    RequireShippingAddress = dbItem.RequireShippingAddress,
                                    Attributes = dbItem.Attributes,
                                    StoreFrontID = dbItem.StoreFrontID,
                                    Image = dbItem.ImageUrl,
                                    InventoryFieldItems = FormatValue.IsNull(dbItem.InventoryFieldItems) && dbItem.ManageInventory ? CreateInventoryMatrix(dbItem.Attributes, context) : dbItem.InventoryFieldItems
                                };

                                storeFrontItems.Add(StoreFrontItem);
                            }

                            if (useCache)
                            {
                                MemcachedStore.AddOrUpdate<List<StoreFrontItem>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORE_ITEMS_FORMAT_KEY, accountID), storeFrontItems, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreItems", ex, context);
                throw;
            }
            return storeFrontItems;
        }

        public static async Task<List<StoreFrontItems>> GetStoreItemsListAsync(string storeFrontID, ILambdaContext context)
        {
            List<StoreFrontItems> storeItemsList = new List<StoreFrontItems>();
            try
            {
                if (FormatValue.NotEmptyValue(storeFrontID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_StoreFrontID", new AttributeValue(storeFrontID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "StoreFrontItems",
                        IndexName = "StoreFrontID-index",
                        KeyConditionExpression = "StoreFrontID = :v_StoreFrontID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<StoreFrontItemsDb> items = DbCRUD<StoreFrontItemsDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(items))
                    {
                        await foreach (StoreFrontItemsDb item in items)
                        {
                            StoreFrontItems storeFrontItems = new StoreFrontItems()
                            {
                                StoreFrontItemsID = item.StoreFrontItemsID,
                                AccountID = item.AccountID,
                                StoreFrontID = item.StoreFrontID,
                                StoreFrontItemID = item.StoreFrontItemID
                            };

                            storeItemsList.Add(storeFrontItems);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreItemIDs", ex, context);
                throw;
            }
            return storeItemsList;
        }

        public static async Task<List<StoreFrontItem>> GetStoreItemsAsync(string accountID, string storeFrontID, ILambdaContext context)
        {
            List<StoreFrontItem> storeFrontItems = new List<StoreFrontItem>();
            try
            {
                if (FormatValue.EmptyValue(storeFrontID))
                {
                    storeFrontItems = await GetStoreItemsAsync(accountID, context);
                }
                else
                {
                    // fetch the from the association table
                    List<StoreFrontItems> storeItemsList = await GetStoreItemsListAsync(storeFrontID, context);
                    if (FormatValue.NotNull(storeItemsList))
                    {
                        List<StoreFrontItem> storeFrontItemsInAccount = await GetStoreItemsAsync(accountID, context);
                        if (FormatValue.NotNull(storeFrontItemsInAccount))
                        {
                            foreach (StoreFrontItems storeItems in storeItemsList)
                            {
                                StoreFrontItem storeFrontItem = storeFrontItemsInAccount.Find(item => FormatValue.IsEqual(item.StoreFrontItemID, storeItems.StoreFrontItemID));
                                if (FormatValue.NotNull(storeFrontItem))
                                {
                                    storeFrontItems.Add(storeFrontItem);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreItems", ex, context);
                throw;
            }
            return storeFrontItems;
        }

        public static async Task RefreshStoreFrontItemsCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<StoreFrontItem> items = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    items = MemcachedStore.Get<List<StoreFrontItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORE_ITEMS_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(items) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    items = await GetStoreItemsAsync(accountID, context, false);

                    if (items.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<StoreFrontItem>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_STORE_ITEMS_FORMAT_KEY, accountID), items, context);
                    }
                }
            }
        }

        public static async Task ImportStoreItemsAsync(string accountID, string storeFrontID, List<string> storeItemIDs, ILambdaContext context)
        {
            List<StoreFrontItems> existingStoreItemsList = await GetStoreItemsListAsync(storeFrontID, context);
            foreach (string storeItemID in storeItemIDs)
            {
                // if not an existing store item add it

                StoreFrontItems storeFrontItems = existingStoreItemsList.Find(item => FormatValue.IsEqual(item.StoreFrontItemID, storeItemID));
                if (FormatValue.IsNull(storeFrontItems))
                {
                    StoreFrontItemsDb dbStoreFrontItems = new StoreFrontItemsDb()
                    {
                        AccountID = accountID,
                        StoreFrontID = storeFrontID,
                        StoreFrontItemID = storeItemID,
                        StoreFrontItemsID = FormatValue.NewID(),
                        Runway = GetAlias(context)
                    };

                    await DbCRUD<StoreFrontItemsDb>.CreateAsync(dbStoreFrontItems, context);
                }
            }
        }


        public static async Task DeleteStoreItemAsync(string accountID, string storeFrontID, string storeFrontItemID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(accountID))
            {
                if (FormatValue.NotEmptyValue(storeFrontID))
                {
                    List<StoreFrontItem> storeItems = await GetStoreItemsAsync(accountID, storeFrontID, context);
                    if (storeItems.Count > 0)
                    {
                        StoreFrontItem storeFrontItem = storeItems.Find(item => FormatValue.IsEqual(item.StoreFrontItemID, storeFrontItemID));
                        if (FormatValue.NotNull(storeFrontItem))
                        {
                            // is it use by other store
                            await DbCRUD<StoreFrontItemDb>.DeleteAsync(storeFrontItem.StoreFrontItemID, context);
                        }
                    }
                }
            }
        }

        protected static async Task<bool> BelongToAnActiveStoreAsync(string accountID, string storeFrontItemID, ILambdaContext context)
        {
            bool belongToActiveStore = false;
            // need to remove all associated stores as an item is at an account scope that can be used by multiple stores
            // get stores for the account and loop through all as it could have been imported/associated
            List<StoreFront> stores = await GetStoreFrontsAsync(accountID, context);

            foreach (StoreFront store in stores)
            {
                List<StoreFrontItems> storeItemsList = await GetStoreItemsListAsync(store.StoreFrontID, context);
                if (FormatValue.NotNull(storeItemsList))
                {
                    StoreFrontItems storeFromItems = storeItemsList.Find(item => FormatValue.IsEqual(item.StoreFrontItemID, storeFrontItemID));
                    if (FormatValue.NotNull(storeFromItems))
                    {
                        if (store.Open)
                        {
                            belongToActiveStore = true;
                            break;
                        }
                    }
                }
            }

            return belongToActiveStore;
        }


        public static async Task RemoveStoreAssociationsAsync(string accountID, string storeFrontItemID, ILambdaContext context)
        {
            // need to remove all associated stores as an item is at an account scope that can be used by multiple stores
            // get stores for the account and loop through all as it could have been imported/associated

            if( await BelongToAnActiveStoreAsync(accountID, storeFrontItemID, context))
            {
                throw ResponseStatusFactory.Forbidden($"This item cannot be removed as is in use by an active store!");
            }

            List<StoreFront> stores = await GetStoreFrontsAsync(accountID, context);
            foreach (StoreFront store in stores)
            {
                List<StoreFrontItems> storeItemsList = await GetStoreItemsListAsync(store.StoreFrontID, context);
                if (FormatValue.NotNull(storeItemsList))
                {
                    StoreFrontItems storeFromItems = storeItemsList.Find(item => FormatValue.IsEqual(item.StoreFrontItemID, storeFrontItemID));
                    if (FormatValue.NotNull(storeFromItems))
                    {
                        // remove association to the store
                        await DbCRUD<StoreFrontItemsDb>.DeleteAsync(storeFromItems.StoreFrontItemsID, context);
                    }
                }
            }
        }

        public static async Task RemoveStoreAssociationAsync(string accountID, string storeFrontID, string storeFrontItemID, ILambdaContext context)
        {
            // need to remove all associated stores as an item is at an account scope that can be used by multiple stores
            // get stores for the account and loop through all as it could have been imported/associated
            StoreFront store = await GetStoreFrontAsync(accountID, storeFrontID, context);
            if (FormatValue.NotNull(store))
            {
                if(store.Open)
                {
                    throw ResponseStatusFactory.Forbidden($"This item cannot be removed as is in use by an active store - {store.Name}!");
                }

                List<StoreFrontItems> storeItemsList = await GetStoreItemsListAsync(store.StoreFrontID, context);
                if (FormatValue.NotNull(storeItemsList))
                {
                    StoreFrontItems storeFromItems = storeItemsList.Find(item => FormatValue.IsEqual(item.StoreFrontItemID, storeFrontItemID));
                    if (FormatValue.NotNull(storeFromItems))
                    {
                        // remove association to the store
                        await DbCRUD<StoreFrontItemsDb>.DeleteAsync(storeFromItems.StoreFrontItemsID, context);
                    }
                }
            }
        }

        public static async Task RemoveStoreItemAsync(string accountID, string storeFrontID, string storeFrontItemID, ILambdaContext context)
        {
            // only remove if no other stores have it
            List<StoreFrontItems> storesAssociatedItem = await GetStoresContainItemAsync(storeFrontItemID, context);
            if (FormatValue.NotNull(storesAssociatedItem))
            {
                StoreFrontItems storeAssociatedItem = storesAssociatedItem.Find(item => FormatValue.IsEqual(item.StoreFrontID, storeFrontID));
                if (FormatValue.NotNull(storeAssociatedItem))
                {
                    // only remove if no other stores have it
                    if (storesAssociatedItem.Count == 1)
                    {
                        // delete store item from account
                        await DeleteStoreItemAsync(accountID, storeFrontID, storeFrontItemID, context);

                        // remove store item from store association
                        await RemoveStoreAssociationsAsync(accountID, storeFrontItemID, context);

                        // refresh cache 
                        await RefreshStoreFrontItemsCacheAsync(accountID, context, false);

                        // remove promo code associations
                        await PromoCodeOperation.RemoveCatageoryItemAsync(accountID, PromoCodeCategory.CategoryToString(PromoCodeCategory.Category.Store), storeFrontItemID, context);
                    }
                    else
                    {
                        // remove store item from store association
                        await RemoveStoreAssociationAsync(accountID, storeAssociatedItem.StoreFrontID, storeFrontItemID, context);
                    }
                }
            }
        }

        public static async Task RemoveStoreItemsAsync(string accountID, string storeFrontID, List<StoreFrontItem> items, ILambdaContext context)
        {
            if (FormatValue.NotNull(items))
            {
                foreach (StoreFrontItem item in items)
                {
                    await RemoveStoreItemAsync(accountID, storeFrontID, item.StoreFrontItemID, context);
                }

                await RefreshStoreFrontItemsCacheAsync(accountID, context, false);
            }
        }

        public static async Task RemoveStoreItemsAsync(string accountID, string storeFrontID, ILambdaContext context)
        {
            List<StoreFrontItem> items = await GetStoreItemsAsync(accountID, storeFrontID, context);
            if (FormatValue.NotNull(items))
            {
                foreach (StoreFrontItem item in items)
                {
                    await RemoveStoreItemAsync(accountID, storeFrontID, item.StoreFrontItemID, context);
                }

                await RefreshStoreFrontItemsCacheAsync(accountID, context, false);
            }
        }


        protected static bool ChangeInventoryDimensions(List<StoreFrontItemAttribute> updateAttributes, List<StoreFrontItemAttribute> existingAttributes, ILambdaContext context)
        {
            bool same = false;
            if (FormatValue.NotNull(updateAttributes) && FormatValue.NotNull(existingAttributes))
            {
                if (updateAttributes.Count == existingAttributes.Count)
                {
                    if (updateAttributes.Count == 1)
                    {
                        if (updateAttributes[0].Fields.Count == existingAttributes[0].Fields.Count)
                        {
                            same = true;
                        }
                    }
                    else if (updateAttributes.Count == 2)
                    {
                        if (updateAttributes[0].Fields.Count == existingAttributes[0].Fields.Count &&
                            updateAttributes[1].Fields.Count == existingAttributes[1].Fields.Count)
                        {
                            same = true;
                        }
                    }
                }
            }
            return same;
        }

        protected static int FindInventoryIndex(List<StoreInventoryFieldItem> inventoryMatrix, List<KeyValue> fields, ILambdaContext context)
        {
            int index = -1;
            if (FormatValue.NotNull(inventoryMatrix) && FormatValue.NotNull(fields))
            {
                for (int i = 0; i < inventoryMatrix.Count; i++)
                {
                    if (CompareKeyValues(inventoryMatrix[i].Fields, fields, context))
                    {
                        index = i;
                        break;
                    }
                }
            }
            return index;
        }

        public static List<StoreInventoryFieldItem> AdjustInventoryMatrix(List<StoreFrontItemAttribute> updateAttributes, List<StoreFrontItemAttribute> existingAttributes, List<StoreInventoryFieldItem> inventoryMatrix, ILambdaContext context)
        {
            List<StoreInventoryFieldItem> adjustedInventory = inventoryMatrix;
            if (FormatValue.NotNull(updateAttributes) && FormatValue.NotNull(existingAttributes))
            {
                // resize matrix to the new dimensions
                adjustedInventory = CreateInventoryMatrix(updateAttributes, context);
                if (FormatValue.NotNull(adjustedInventory))
                {
                    if (FormatValue.NotNull(inventoryMatrix))
                    {
                        // smaller or same matrix - copy the existing values to the     
                        for (int i = 0; i < inventoryMatrix.Count; i++)
                        {
                            int index = FindInventoryIndex(adjustedInventory, inventoryMatrix[i].Fields, context);
                            if (index >= 0)
                            {
                                adjustedInventory[index] = inventoryMatrix[i];
                            }
                        }
                    }
                }
            }
            return adjustedInventory;
        }

        public static async Task UpdateStoreItemsAsync(string accountID, List<StoreFrontItem> items, ILambdaContext context)
        {
            if (FormatValue.NotNull(items))
            {
                foreach (StoreFrontItem item in items)
                {
                    if (FormatValue.NotEmptyValue(item.StoreFrontItemID))
                    {
                        StoreFrontItemDb dbItem = await DbCRUD<StoreFrontItemDb>.ReadAsync(item.StoreFrontItemID, context);
                        if (FormatValue.NotNull(dbItem))
                        {
                            if (!FormatValue.IsEqual(dbItem.AccountID, accountID))
                                throw ResponseStatusFactory.BadRequest("The item does not belong to this organization.");
                            ValidatePrintOnDemandProduct(item, item.PrintOnDemand ?? dbItem.PrintOnDemand);
                            List<StoreInventoryFieldItem> inventoryFieldItems = null;

                            string imageUrl = "";
                            if (ChannelImageSource.HasSource(item.Image, item.ImageUri))
                            {
                                imageUrl = await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.StoreFrontItem), item.StoreFrontItemID, item.Image, item.ImageUri, context);
                            }

                            // Use the quantities submitted with the item (GIVE-3098);
                            // only rebuild the matrix from stored values when the
                            // request carries no inventory rows.
                            if(item.ManageInventory)
                            {
                                if(FormatValue.NotNull(item.InventoryFieldItems))
                                {
                                    inventoryFieldItems = item.InventoryFieldItems;
                                }
                                else if(FormatValue.NotNull(item.Attributes))
                                {

                                    if (FormatValue.NotNull(dbItem.Attributes))
                                    {
                                        // attributes have changed - create the matrix
                                        inventoryFieldItems = AdjustInventoryMatrix(item.Attributes, dbItem.Attributes, dbItem.InventoryFieldItems, context);
                                    }
                                }
                            }

                            await DbCRUD<StoreFrontItemDb>.UpdateAsync(item.StoreFrontItemID, context, put: () =>
                                new StoreFrontItemDb
                                {
                                    PrintOnDemand = item.PrintOnDemand ?? dbItem.PrintOnDemand,
                                    MaximumNumberAllow = (item.MaximumNumberAllow != long.MaxValue) ? item.MaximumNumberAllow : dbItem.MaximumNumberAllow,
                                    Description = FormatValue.NotEmptyValue(item.Description) ? item.Description : dbItem.Description,
                                    ImageUrl = FormatValue.NotEmptyValue(imageUrl) ? imageUrl : dbItem.ImageUrl,
                                    MinimumNumberAllow = (item.MinimumNumberAllow != 1) ? item.MinimumNumberAllow : dbItem.MinimumNumberAllow,
                                    Name = FormatValue.NotEmptyValue(item.Name) ? item.Name : dbItem.Name,
                                    NumberOnHand = (item.NumberOnHand != long.MaxValue) ? item.NumberOnHand : dbItem.NumberOnHand,
                                    Price = (item.Price != decimal.Zero) ? item.Price : dbItem.Price,
                                    Attributes = FormatValue.NotNull(item.Attributes) ? item.Attributes : dbItem.Attributes,
                                    HasAttributes = item.HasAttributes,
                                    ManageInventory = item.ManageInventory,
                                    RequireShippingAddress = item.RequireShippingAddress,
                                    LastUpdate = DefaultValue.UtcNow(),
                                    InventoryFieldItems = FormatValue.NotNull(inventoryFieldItems) ? inventoryFieldItems : dbItem.InventoryFieldItems
                                });
                        }
                    }
                }

                await RefreshStoreFrontItemsCacheAsync(accountID, context, false);
            }
        }

        public static async Task<StoreFrontItemAttribute> StoreItemAttributeExistsAsync(string accountID, string name, ILambdaContext context)
        {
            List<StoreFrontItemAttribute> defaultStoreItemAttributes = await GetStoreAccountItemAttributesAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context);
            StoreFrontItemAttribute foundAttribute = defaultStoreItemAttributes.Find(item => FormatValue.IsEqual(item.Name, name));
            if (FormatValue.IsNull(foundAttribute))
            {
                List<StoreFrontItemAttribute> storeItemAttributes = await GetStoreItemAttributesAsync(accountID, context);
                foundAttribute = storeItemAttributes.Find(item => FormatValue.IsEqual(item.Name, name));
            }

            return foundAttribute;
        }

        public static async Task<List<StoreFrontItemAttribute>> GetStoreItemAttributesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<StoreFrontItemAttribute> storeItemAttributes = await GetStoreAccountItemAttributesAsync("00000000-0000-0000-0000-000000000000", context);
            try
            {
                if (FormatValue.NotEqual("00000000-0000-0000-0000-000000000000", accountID))
                {
                    List<StoreFrontItemAttribute> accountItemAttributes = await GetStoreAccountItemAttributesAsync(accountID, context);
                    if (FormatValue.NotNull(accountItemAttributes))
                    {
                        if (accountItemAttributes.Count > 0)
                        {
                            storeItemAttributes.AddRange(accountItemAttributes);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreItemAttributes", ex, context);
                throw;
            }

            return storeItemAttributes;
        }

        public static async Task<List<StoreFrontItemAttribute>> GetStoreAccountItemAttributesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<StoreFrontItemAttribute> storeItemAttributes = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        storeItemAttributes = MemcachedStore.Get<List<StoreFrontItemAttribute>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORE_ITEM_ATTRIBUTES_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(storeItemAttributes))
                    {
                        storeItemAttributes = new List<StoreFrontItemAttribute>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "StoreFrontItemAttribute",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<StoreFrontItemAttributeDb> storeItemAttributeDbs = DbCRUD<StoreFrontItemAttributeDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(storeItemAttributeDbs))
                        {
                            await foreach (StoreFrontItemAttributeDb storeItemAttributeDb in storeItemAttributeDbs)
                            {
                                StoreFrontItemAttribute storeItemAttribute = StoreItemAttributeFromDb(storeItemAttributeDb, context);
                                storeItemAttributes.Add(storeItemAttribute);
                            }

                            if (useCache)
                            {
                                MemcachedStore.AddOrUpdate<List<StoreFrontItemAttribute>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORE_ITEM_ATTRIBUTES_FORMAT_KEY, accountID), storeItemAttributes, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::GetStoreItemAttributes", ex, context);
                throw;
            }
            return storeItemAttributes;
        }

        public static async Task RefreshStoreItemAttributesCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<StoreFrontItemAttribute> attributes = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    attributes = MemcachedStore.Get<List<StoreFrontItemAttribute>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STORE_ITEM_ATTRIBUTES_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(attributes) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    attributes = await GetStoreAccountItemAttributesAsync(accountID, context, false);

                    if (attributes.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<StoreFrontItemAttribute>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_STORE_ITEM_ATTRIBUTES_FORMAT_KEY, accountID), attributes, context);
                    }
                }
            }
        }

        public static async Task<string> CreateStoreItemAttributeAsync(string accountID, string name, string description, List<StoreFrontItemAttributeField> fields, ILambdaContext context)
        {
            string storeItemAttributeID = "";
            try
            {
                StoreFrontItemAttribute attribute = await StoreItemAttributeExistsAsync(accountID, name, context);
                if (FormatValue.IsNull(attribute))
                {
                    storeItemAttributeID = FormatValue.NewID();
                    StoreFrontItemAttributeDb dbStoreItemAttribute = new StoreFrontItemAttributeDb()
                    {
                        AccountID = accountID,
                        CreateDate = DateTime.UtcNow,
                        Description = description,
                        Name = name,
                        LastUpdated = DateTime.UtcNow,
                        StoreFrontItemAttributeID = storeItemAttributeID,
                        Fields = fields,
                        Runway = GetAlias(context)
                    };

                    await DbCRUD<StoreFrontItemAttributeDb>.CreateAsync(dbStoreItemAttribute, context);

                    // refresh the cache to reflect the newly added store
                    await RefreshStoreItemAttributesCacheAsync(accountID, context, false);

                }
                else
                {
                    throw ResponseStatusFactory.Conflict($"A store item attribute named {name} already exists!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreOperation::CreateStore", ex, context);
                throw;
            }
            return storeItemAttributeID;
        }

        public static async Task DeleteStoreItemAttribueAsync(string storeFrontItemAttributeID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(storeFrontItemAttributeID))
            {
                StoreFrontItemAttributeDb dbAttribute = await DbCRUD<StoreFrontItemAttributeDb>.ReadAsync(storeFrontItemAttributeID, context);

                if (FormatValue.NotNull(dbAttribute))
                {
                    StoreFrontItemAttribute attribute = StoreItemAttributeFromDb(dbAttribute, context);
                    if (FormatValue.NotNull(attribute))
                    {
                        if (!attribute.Default)
                        {
                            await DbCRUD<StoreFrontItemAttributeDb>.DeleteAsync(storeFrontItemAttributeID, context);
                        }
                        else
                        {
                            throw ResponseStatusFactory.Forbidden($"Cannot remove a default store item attribute - {attribute.Name}!");
                        }
                    }
                }
            }
        }

        public static async Task RemoveItemAttributeAsync(string accountID, string storeFrontItemAttributeID, ILambdaContext context)
        {
            await DeleteStoreItemAttribueAsync(storeFrontItemAttributeID, context);
            await RefreshStoreItemAttributesCacheAsync(accountID, context);
        }

        public static async Task UpdateItemAttributeAsync(string accountID, string storeItemAttributeID, string name, string description, List<StoreFrontItemAttributeField> fields, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(storeItemAttributeID))
                {
                    StoreFrontItemAttribute attribute = await StoreItemAttributeExistsAsync(accountID, name, context);
                    if (FormatValue.IsNull(attribute))
                    {
                        // doesn't exist, update it
                        StoreFrontItemAttributeDb dbStoreFrontItemAttribute = await DbCRUD<StoreFrontItemAttributeDb>.ReadAsync(storeItemAttributeID, context);
                        if (FormatValue.NotNull(dbStoreFrontItemAttribute))
                        {
                            await DbCRUD<StoreFrontItemAttributeDb>.UpdateAsync(storeItemAttributeID, context, put: () =>
                                new StoreFrontItemAttributeDb
                                {
                                    Name = FormatValue.NotEmptyValue(name) ? name : dbStoreFrontItemAttribute.Name,
                                    Description = FormatValue.NotEmptyValue(description) ? description : dbStoreFrontItemAttribute.Description,
                                    Fields = FormatValue.NotNull(fields) ? fields : dbStoreFrontItemAttribute.Fields,
                                    LastUpdated = DateTime.UtcNow
                                });
                        }

                        // refresh the cache to reflect the newly added store
                        await RefreshStoreItemAttributesCacheAsync(accountID, context, false);
                    }
                    else 
                    {
                        // find something with the same name
                        StoreFrontItemAttributeDb storeFrontItemAttributeDb = await DbCRUD<StoreFrontItemAttributeDb>.ReadAsync(storeItemAttributeID, context);
                        if (FormatValue.NotNull(storeFrontItemAttributeDb))
                        {
                            if (FormatValue.IsEqual(storeFrontItemAttributeDb.Name, name))
                            {
                                // update existing attribute with the same name
                                StoreFrontItemAttributeDb dbStoreFrontItemAttribute = await DbCRUD<StoreFrontItemAttributeDb>.ReadAsync(storeItemAttributeID, context);
                                if (FormatValue.NotNull(dbStoreFrontItemAttribute))
                                {
                                    await DbCRUD<StoreFrontItemAttributeDb>.UpdateAsync(storeItemAttributeID, context, put: () =>
                                        new StoreFrontItemAttributeDb
                                        {
                                            Description = FormatValue.NotEmptyValue(description) ? description : dbStoreFrontItemAttribute.Description,
                                            Fields = FormatValue.NotNull(fields) ? fields : dbStoreFrontItemAttribute.Fields,
                                            LastUpdated = DateTime.UtcNow
                                        });
                                }
                                // refresh the cache to reflect the newly added store
                                await RefreshStoreItemAttributesCacheAsync(accountID, context, false);
                            }
                            else
                            {
                                throw ResponseStatusFactory.Conflict($"An attribute item with the name - {name} already exists!");
                            }
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Please specify an attribute ID!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreAPI::UpdateItemAttributeAsync", ex, context);
                throw;
            }
        }

        public static StoreFrontItemAttribute StoreItemAttributeFromDb(StoreFrontItemAttributeDb dbAttribute, ILambdaContext context)
        {
            StoreFrontItemAttribute attribute = null;

            if (FormatValue.NotNull(dbAttribute))
            {
                attribute = new StoreFrontItemAttribute()
                {
                    Name = dbAttribute.Name,
                    Fields = dbAttribute.Fields,
                    StoreFrontItemAttributeID = dbAttribute.StoreFrontItemAttributeID,
                    AccountID = dbAttribute.AccountID,
                    Descrtiption = dbAttribute.Description,
                    Default = FormatValue.IsEqual(dbAttribute.AccountID, "00000000-0000-0000-0000-000000000000")
                };

            }

            return attribute;
        }

        public static async Task SuspendStoresAsync(string accountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // get all stores 
                    List<StoreFront> stores = await GetStoreFrontsAsync(accountID, context);
                    foreach (StoreFront store in stores)
                    {
                        if ((StatusStateType.StringToStatus(store.StatusState) == StatusStateType.Type.Open) ||
                            (StatusStateType.StringToStatus(store.StatusState) == StatusStateType.Type.Created) ||
                            (StatusStateType.StringToStatus(store.StatusState) == StatusStateType.Type.Running))
                        {
                            await DbCRUD<StoreFrontDb>.UpdateAsync(store.StoreFrontID, context, put: () =>
                              new StoreFrontDb
                              {
                                  StatusState = StatusStateType.StatusToString(StatusStateType.Type.Suspended),
                                  LastUpdate = DefaultValue.UtcNow()
                              });
                        }
                    }

                    await RefreshStoreFrontsCacheAsync(accountID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreAPI::SuspendStores", ex, context);
                throw;
            }
        }

        public static async Task UnsuspendStoresAsync(string accountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // get all stores 
                    List<StoreFront> stores = await GetStoreFrontsAsync(accountID, context);
                    foreach (StoreFront store in stores)
                    {
                        if (StatusStateType.StringToStatus(store.StatusState) == StatusStateType.Type.Suspended)
                        {
                            await DbCRUD<StoreFrontDb>.UpdateAsync(store.StoreFrontID, context, put: () =>
                              new StoreFrontDb
                              {
                                  StatusState = StatusStateType.StatusToString(StatusStateType.Type.Running),
                                  LastUpdate = DefaultValue.UtcNow()
                              });
                        }
                    }

                    await RefreshStoreFrontsCacheAsync(accountID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreAPI::UnsuspendStores", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateStoreQRCodeAsync(string accountID, string storeID, ILambdaContext context)
        {
            string storeQRCodeUrl = "";
            try
            {
                string shortCode = await CreateShopTinyUrlShortCodeAsync(accountID, storeID, context);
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
                        Type = ImageType.TypeToString(ImageType.Type.StoreQRCode),
                        TypeID = storeID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        storeQRCodeUrl = attributes.Url;
                    }


                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EventOperation::CreateStoreQRCodeAsync", ex, context);
                throw;
            }

            return storeQRCodeUrl;
        }

        public static async Task<string> CreateShopTinyUrlShortCodeAsync(string organizationID, string storeID, ILambdaContext context)
        {
            string url = FormatValue.StoreUrl(organizationID, storeID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Store), storeID, context);
        }

        public static async Task<List<StoreFrontItems>> GetStoresContainItemAsync(string storeFrontItemID, ILambdaContext context)
        {
            List<StoreFrontItems> itemAssociatedStores = new List<StoreFrontItems>();

            try
            {
                if (FormatValue.NotEmptyValue(storeFrontItemID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_StoreFrontItemID", new AttributeValue(storeFrontItemID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "StoreFrontItems",
                        IndexName = "StoreFrontItemID-index",
                        KeyConditionExpression = "StoreFrontItemID = :v_StoreFrontItemID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<StoreFrontItemsDb> storeFrontItemsDbs = DbCRUD<StoreFrontItemsDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(storeFrontItemsDbs))
                    {
                        await foreach (StoreFrontItemsDb storeFrontItemsDb in storeFrontItemsDbs)
                        {
                            StoreFrontItems item = new StoreFrontItems()
                            {
                                AccountID = storeFrontItemsDb.AccountID,
                                StoreFrontID = storeFrontItemsDb.StoreFrontID,
                                StoreFrontItemID = storeFrontItemsDb.StoreFrontItemID,
                                StoreFrontItemsID = storeFrontItemsDb.StoreFrontItemsID
                            };

                            itemAssociatedStores.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreAPI::GetStoresContainItemAsync", ex, context);
                throw;
            }
            return itemAssociatedStores;
        }

        protected static long GetInventoryCount(List<StoreInventoryFieldItem> inventoryFieldItems)
        {
            long count = 0;

            if(FormatValue.NotNull(inventoryFieldItems))
            {
                foreach (StoreInventoryFieldItem item in inventoryFieldItems)
                {
                    if(FormatValue.NotNull(item))
                    {
                        count += item.NumberOnHand;
                    }
                }
            }

            return count;
        }


        public static async Task<GetStoreItemInventoryResponse> GetStoreItemInventoryAsync(string accountID, string storeFrontID, string storeFrontItemID, ILambdaContext context)
        {
            GetStoreItemInventoryResponse getInventoryResponse = null;
            try
            {
                if(FormatValue.NotEmptyValue(accountID) && FormatValue.NotEmptyValue(storeFrontID) && FormatValue.NotEmptyValue(storeFrontItemID))
                {
                    List<StoreFrontItem> items = await StoreOperation.GetStoreItemsAsync(accountID, storeFrontID, context);
                    if (FormatValue.NotNull(items))
                    {
                        StoreFrontItem item = items.Find(storeItem => FormatValue.IsEqual(storeItem.StoreFrontItemID, storeFrontItemID));
                        if (FormatValue.NotNull(item)) 
                        {
                            // get the inventory
                            getInventoryResponse = new GetStoreItemInventoryResponse()
                            {
                                NumberOnHand = StoreInventoryQuantity.Remaining(item.NumberOnHand, item.InventoryFieldItems),
                                StoreFrontItemID = item.StoreFrontItemID,
                                InventoryFieldItems = item.InventoryFieldItems
                            };
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreAPI::GetStoreItemInventoryAsync", ex, context);
                throw;
            }
            return getInventoryResponse;
        }

        public static async Task UpdateStoreItemInventoryAsync(string accountID, string storeFrontItemID, List<StoreInventoryFieldItem> inventoryFieldItems, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(storeFrontItemID))
                {
                    StoreFrontItemDb dbItem = await DbCRUD<StoreFrontItemDb>.ReadAsync(storeFrontItemID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<StoreFrontItemDb>.UpdateAsync(storeFrontItemID, context, put: () =>
                            new StoreFrontItemDb
                            {
                                InventoryFieldItems = inventoryFieldItems,
                                NumberOnHand = StoreInventoryQuantity.Remaining(dbItem.NumberOnHand, inventoryFieldItems),
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshStoreFrontItemsCacheAsync(accountID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"StoreAPI::UpdateStoreItemInventoryAsync", ex, context);
                throw;
            }
        }

        public static bool CompareKeyValues(List<KeyValue> list1, List<KeyValue> list2, ILambdaContext context)
        {
            // Check if the counts are the same
            if (list1.Count != list2.Count)
                return false;

            bool areEqual = list1.Count == list2.Count &&
                            !list1.Except(list2).Any();

            return areEqual;
        }

        public static async Task<string> GenerateOrderNumberAsync(string id, ILambdaContext context, int numberLength = 12)
        {
            string number = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                number = await DataOperation.GenerateUniqueNumberAsync(PrefixType.TypeToString(PrefixType.Type.StoreOrder), 
                    id, IDType.TypeToString(IDType.Type.StoreOrder), context, numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }

        public static async Task<bool> IsActiveStoreAsync(string storeID, ILambdaContext context)
        {
            bool isActive = false;

            if (FormatValue.NotEmptyValue(storeID))
            {
                StoreFrontDb storeDb = await DbCRUD<StoreFrontDb>.ReadAsync(storeID, context);
                if (FormatValue.NotNull(storeDb))
                {
#if false
                    isActive = ((StatusStateType.StringToStatus(storeDb.StatusState) == StatusStateType.Type.Open) ||
                                (StatusStateType.StringToStatus(storeDb.StatusState) == StatusStateType.Type.Created) ||
                                (StatusStateType.StringToStatus(storeDb.StatusState) == StatusStateType.Type.Running));
#endif
                    isActive = storeDb.Display;
                }
            }

            return isActive;
        }

        public static bool IsStoreCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.StartsWith(PrefixType.TypeToString(PrefixType.Type.Store), StringComparison.OrdinalIgnoreCase);
        }

        public static async Task<string> ConvertToStoreGuidAsync(string accountID, string storeID, ILambdaContext context)
        {
            string storeGuid = "";

            if (FormatValue.NotEmptyValue(storeID))
            {
                bool isGuid = FormatValue.IsGuid(storeID);
                if (isGuid)
                {
                    return storeID;

                }

                List<StoreFront> stores = await GetStoreFrontsAsync(accountID, context);
                if (FormatValue.NotNull(stores) && stores.Count > 0)
                {
                    if (IsStoreCode(storeID))
                    {
                        StoreFront store = stores.Find(item => FormatValue.IsEqual(item.Code, storeID));
                        if (FormatValue.NotNull(store))
                        {
                            storeGuid = store.StoreFrontID;
                        }
                    }
                    else if (FormatValue.IsSlug(storeID))
                    {
                        StoreFront store = stores.Find(item => FormatValue.IsEqual(item.Slug, storeID));
                        if (FormatValue.NotNull(store))
                        {
                            storeGuid = store.StoreFrontID;
                        }
                    }
                }
            }

            return storeGuid;
        }
    }
}
