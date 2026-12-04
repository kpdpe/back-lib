using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Notification.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class ProcessOrder
    {
        protected string _orderID = "";
        protected StoreFrontOrder _order = null;
        protected List<StoreFrontOrderItem> _orderItems = null;
        protected Dictionary<string, CampaignOrderInfo> _dictCampaignOrderInfo = new Dictionary<string, CampaignOrderInfo>();

        protected ILambdaContext _context = null;

        protected NamedAddress _shippingAddress = null;
        protected string _email = "";
        protected decimal _totalAmount = 0;

        protected ProcessOrder() { }

        public ProcessOrder(string orderID, List<StoreFrontOrderItem> orderItems, ILambdaContext context)
        {
            _orderID = orderID;
            _orderItems = orderItems;
            _context = context;
        }

        protected async Task NotifyItemThresholdAsync(string storeFrontItemID, StoreInventoryFieldItem outOfItem)
        {
            if (FormatValue.NotNull(outOfItem) && FormatValue.NotEmptyValue(storeFrontItemID))
            {
                StoreFrontItemDb dbStoreFrontItem = await DbCRUD<StoreFrontItemDb>.ReadAsync(storeFrontItemID, _context);
                if (FormatValue.NotNull(dbStoreFrontItem))
                {
                    if (FormatValue.NotEmptyValue(dbStoreFrontItem.StoreFrontID))
                    {
                        StoreFrontDb dbStoreFront = await DbCRUD<StoreFrontDb>.ReadAsync(dbStoreFrontItem.StoreFrontID, _context);
                        if (FormatValue.NotNull(dbStoreFront))
                        {
                            if (FormatValue.NotEmptyValue(dbStoreFront.AccountID))
                            {
                                if (FormatValue.NotNull(outOfItem.Fields))
                                {
                                    // send notification
                                    await AccountOperation.CreateMessageAsync(AppConfigSettings.MASTER_ACCOUNT_ID, dbStoreFront.AccountID, "Inventory Alert",
                                        $"Item {dbStoreFrontItem.Name}({JsonConvert.SerializeObject(outOfItem.Fields)}) is low on stock.", _context);
                                }
                                else
                                {
                                    // send notification
                                    await AccountOperation.CreateMessageAsync(AppConfigSettings.MASTER_ACCOUNT_ID, dbStoreFront.AccountID, "Inventory Alert",
                                        $"Item {dbStoreFrontItem.Name} is low on stock.", _context);
                                }
                            }
                        }
                    }
                }
            }
        }

        protected async Task<List<StoreInventoryFieldItem>> UpdateItemInventoryAsync(string storeFrontItemID, List<StoreInventoryFieldItem> inventoryFieldItems, List<KeyValue> orderItemFields, long quantity)
        {
            List<StoreInventoryFieldItem> newInventoryFieldItems = inventoryFieldItems;
            if (FormatValue.NotNull(inventoryFieldItems) && FormatValue.NotNull(orderItemFields))
            {
                for (int i = 0; i < newInventoryFieldItems.Count; i++)
                {
                    if (FormatValue.NotNull(newInventoryFieldItems[i].Fields))
                    {
                        if (StoreOperation.CompareKeyValues(newInventoryFieldItems[i].Fields, orderItemFields, _context))
                        {
                            // found the item
                            long adjustedNumberOnHand = newInventoryFieldItems[i].NumberOnHand - quantity;
                            newInventoryFieldItems[i].NumberOnHand = adjustedNumberOnHand;

                            if (adjustedNumberOnHand < newInventoryFieldItems[i].Threshold)
                            {
                                // send notification
                                await NotifyItemThresholdAsync(storeFrontItemID, newInventoryFieldItems[i]);
                            }
                        }
                    }
                }
            }

            return newInventoryFieldItems;
        }

        public async Task DoItAsync()
        {
            // load the order 
            await LoadOrderInfoAsync(_orderID, _context);
            StoreFrontOrderDb dbOrder = await DbCRUD<StoreFrontOrderDb>.ReadConsistentAsync(_orderID, _context);
            bool orderAlreadyPaid = FormatValue.NotNull(dbOrder) &&
                StatusStateType.StringToStatus(dbOrder.StatusState) == StatusStateType.Type.Paid;

            // sync invetory if needed
            foreach (StoreFrontOrderItem orderItem in _orderItems)
            {
                if (FormatValue.NotEmptyValue(orderItem.StoreFrontItemID))
                {
                    StoreFrontItemDb dbStoreFrontItem = await DbCRUD<StoreFrontItemDb>.ReadAsync(orderItem.StoreFrontItemID, _context);
                    if (FormatValue.NotNull(dbStoreFrontItem))
                    {
                        if (!orderAlreadyPaid && !(orderItem.PrintOnDemand?.Variants?.Count > 0) && dbStoreFrontItem.ManageInventory)
                        {
                            if (dbStoreFrontItem.InventoryFieldItems?.Count > 0)
                            {
                                List<StoreInventoryFieldItem> updatedItenInventory = await UpdateItemInventoryAsync(dbStoreFrontItem.StoreFrontItemID, dbStoreFrontItem.InventoryFieldItems, orderItem.AttributeFields, orderItem.Quantity);
                                if (FormatValue.NotNull(updatedItenInventory))
                                {
                                    await StoreOperation.UpdateStoreItemInventoryAsync(dbStoreFrontItem.AccountID, dbStoreFrontItem.StoreFrontItemID, updatedItenInventory, _context);
                                }
                            }
                            else
                            {
                                // no matrix, deduct inventory quantity for the item
                                if (dbStoreFrontItem.NumberOnHand > 0)
                                {
                                    // track inventoy -- update number on hand
                                    long adjustedNumberOnHand = dbStoreFrontItem.NumberOnHand - orderItem.Quantity;
                                    await DbCRUD<StoreFrontItemDb>.UpdateAsync(orderItem.StoreFrontItemID, _context, put: () => new StoreFrontItemDb
                                    {
                                        NumberOnHand = adjustedNumberOnHand,
                                        LastUpdate = DefaultValue.UtcNow()
                                    });
                                }
                            }
                        }

                        // Clear plain and variant inventory caches on paid retries too.
                        MemcachedStore.Delete(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_STORE_ITEMS_FORMAT_KEY, dbStoreFrontItem.AccountID), _context);

                        // group order items into campaign bucket
                        if (FormatValue.NotEmptyValue(orderItem.StoreFrontID))
                        {
                            if (!_dictCampaignOrderInfo.ContainsKey(orderItem.StoreFrontID))
                            {
                                StoreFrontDb dbStoreFront = await DbCRUD<StoreFrontDb>.ReadAsync(orderItem.StoreFrontID, _context);
                                if (FormatValue.NotNull(dbStoreFront))
                                {
                                    if (FormatValue.NotEmptyValue(dbStoreFront.CampaignID))
                                    {
                                        // campaign 
                                        CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(dbStoreFront.CampaignID, _context);
                                        if (FormatValue.NotNull(dbCampaign))
                                        {
                                            List<StoreFrontOrderItem> items = new List<StoreFrontOrderItem>() { orderItem };
                                            CampaignOrderInfo campaignOrderInfo = new CampaignOrderInfo()
                                            {
                                                StoreName = dbStoreFront.Name,
                                                CampaignID = dbStoreFront.CampaignID,
                                                CampaignName = dbCampaign.CampaignName,
                                                CampaignType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, _context),
                                                TotalAmount = (orderItem.Price * orderItem.Quantity),
                                                Items = items
                                            };

                                            _dictCampaignOrderInfo.Add(orderItem.StoreFrontID, campaignOrderInfo);
                                        }
                                        else
                                        {
                                            // offering
                                            OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(dbStoreFront.CampaignID, _context);
                                            if (FormatValue.NotNull(dbOffering))
                                            {
                                                List<StoreFrontOrderItem> items = new List<StoreFrontOrderItem>() { orderItem };
                                                CampaignOrderInfo campaignOrderInfo = new CampaignOrderInfo()
                                                {
                                                    StoreName = dbStoreFront.Name,
                                                    CampaignID = dbStoreFront.CampaignID,
                                                    CampaignName = "General Fund",
                                                    CampaignType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Offering, _context),
                                                    TotalAmount = (orderItem.Price * orderItem.Quantity),
                                                    Items = items
                                                };

                                                _dictCampaignOrderInfo.Add(orderItem.StoreFrontID, campaignOrderInfo);

                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (FormatValue.NotNull(_dictCampaignOrderInfo[orderItem.StoreFrontID]))
                                {
                                    _dictCampaignOrderInfo[orderItem.StoreFrontID].TotalAmount += (orderItem.Price * orderItem.Quantity);
                                    _dictCampaignOrderInfo[orderItem.StoreFrontID].Items.Add(orderItem);
                                }
                            }
                        }
                    }
                }
            }

            string orderNumber = "";
            if(FormatValue.NotNull(dbOrder))
            {
                // update order status
                orderNumber = await StoreOperation.GenerateOrderNumberAsync(_orderID, _context);
            }

            if (!orderAlreadyPaid)
            {
                await DbCRUD<StoreFrontOrderDb>.UpdateAsync(_orderID, _context, put: () => new StoreFrontOrderDb
                {
                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Paid),
                    LastUpdate = DefaultValue.UtcNow(),
                    StoreFrontOrderNumber = orderNumber
                });
            }
        }


        protected async Task LoadOrderInfoAsync(string orderID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(orderID))
            {
                StoreFrontOrderDb dbStoreFrontOrder = await DbCRUD<StoreFrontOrderDb>.ReadAsync(orderID, context);
                if (FormatValue.NotNull(dbStoreFrontOrder))
                {
                    _shippingAddress = dbStoreFrontOrder.Address;
                    _email = dbStoreFrontOrder.Email;
                    _totalAmount = dbStoreFrontOrder.TotalAmount;
                }
            }
        }

        public Dictionary<string, CampaignOrderInfo> GetCampaignOrderInfos()
        {
            return _dictCampaignOrderInfo;
        }

        public string GetEmail()
        {
            return _email;
        }

        public NamedAddress GetShippingAddress()
        {
            return _shippingAddress;
        }

        public decimal GetTotalAmount()
        {
            return _totalAmount;
        }
    }
}
