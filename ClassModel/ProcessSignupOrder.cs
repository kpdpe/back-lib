using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Class.Model
{
    public class ProcessSignupOrder
    {
        protected string _orderID = "";
        protected SignupOrder _order = null;
        protected List<SignupOrderItem> _orderItems = null;
        protected Dictionary<string, CampaignClassSignupOrderInfo> _dictCampaignClassSignupOrderInfo = new Dictionary<string, CampaignClassSignupOrderInfo>();

        protected ILambdaContext _context = null;

        protected string _email = "";
        protected decimal _totalAmount = 0;

        protected ProcessSignupOrder() { }

        public ProcessSignupOrder(string orderID, List<SignupOrderItem> orderItems, ILambdaContext context)
        {
            _orderID = orderID;
            _orderItems = orderItems;
            _context = context;
        }

        public async Task DoItAsync()
        {
            // load the order 
            LoadOrderInfo(_orderID, _context);
            SignupOrderDb dbOrder = await DbCRUD<SignupOrderDb>.ReadConsistentAsync(_orderID, _context);
            bool orderAlreadyPaid = FormatValue.NotNull(dbOrder) &&
                StatusStateType.StringToStatus(dbOrder.StatusState) == StatusStateType.Type.Paid;

            // sync invetory if needed
            foreach (SignupOrderItem orderItem in _orderItems)
            {
                if (FormatValue.NotEmptyValue(orderItem.ActiveClassID))
                {
                    ActiveClassDb dbActiveClass = await DbCRUD<ActiveClassDb>.ReadAsync(orderItem.ActiveClassID, _context);
                    if (FormatValue.NotNull(dbActiveClass))
                    {
                        if (!orderAlreadyPaid && dbActiveClass.AvailableCapacity > 0)
                        {
                            // track inventoy -- update number on hand
                            long adjustedAvailability = dbActiveClass.AvailableCapacity - orderItem.Quantity;

                            // update store front item
                            await DbCRUD<ActiveClassDb>.UpdateAsync(orderItem.ActiveClassID, _context, put: () => new ActiveClassDb
                            {
                                AvailableCapacity = adjustedAvailability,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        }

                        // Invalidate on retries too, without repopulating from a lagging index.
                        MemcachedStore.Delete(MemcachedStore.GetCacheKey(
                            MemcachedStore.ACTIVE_CLASSES_FORMAT_KEY, dbActiveClass.ClassID), _context);

                        // group order items into campaign bucket
                        if (FormatValue.NotEmptyValue(orderItem.ClassID))
                        {
                            if (!_dictCampaignClassSignupOrderInfo.ContainsKey(orderItem.ClassID))
                            {
                                ClassDb dbClass = await DbCRUD<ClassDb>.ReadAsync(orderItem.ClassID, _context);
                                if (FormatValue.NotNull(dbClass))
                                {
                                    // campaign
                                    if (FormatValue.NotEmptyValue(dbClass.CampaignID))
                                    {
                                        CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(dbClass.CampaignID, _context);
                                        if (FormatValue.NotNull(dbCampaign))
                                        {
                                            List<SignupOrderItem> items = new List<SignupOrderItem>() { orderItem };
                                            CampaignClassSignupOrderInfo campaignOrderInfo = new CampaignClassSignupOrderInfo()
                                            {
                                                CampaignID = dbClass.CampaignID,
                                                CampaignName = dbCampaign.CampaignName,
                                                CampaignType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, _context),
                                                TotalAmount = (orderItem.Price * orderItem.Quantity),
                                                Items = items,
                                            };

                                            _dictCampaignClassSignupOrderInfo.Add(orderItem.ClassID, campaignOrderInfo);
                                        }
                                        else
                                        {
                                            // general offering 
                                            OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(dbClass.CampaignID, _context);
                                            if (FormatValue.NotNull(dbOffering))
                                            {
                                                List<SignupOrderItem> items = new List<SignupOrderItem>() { orderItem };
                                                CampaignClassSignupOrderInfo campaignOrderInfo = new CampaignClassSignupOrderInfo()
                                                {
                                                    CampaignID = dbClass.CampaignID,
                                                    CampaignName = "General Fund",
                                                    CampaignType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Offering, _context),
                                                    TotalAmount = (orderItem.Price * orderItem.Quantity),
                                                    Items = items,
                                                };

                                                _dictCampaignClassSignupOrderInfo.Add(orderItem.ClassID, campaignOrderInfo);
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (FormatValue.NotNull(_dictCampaignClassSignupOrderInfo[orderItem.ClassID]))
                                {
                                    _dictCampaignClassSignupOrderInfo[orderItem.ClassID].TotalAmount += (orderItem.Price * orderItem.Quantity);
                                    _dictCampaignClassSignupOrderInfo[orderItem.ClassID].Items.Add(orderItem);
                                }
                            }
                        }
                    }
                }
            }

            // is there an order number already?
            string orderNumber = "";
            if (FormatValue.NotNull(dbOrder))
            {
                orderNumber = FormatValue.NotEmptyValue(dbOrder.OrderNumber) ? dbOrder.OrderNumber :
                    await ClassOperation.GenerateOrderNumberAsync(_orderID, _context);
            }

            if (!orderAlreadyPaid)
            {
                await DbCRUD<SignupOrderDb>.UpdateAsync(_orderID, _context, put: () => new SignupOrderDb
                {
                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Paid),
                    LastUpdate = DefaultValue.UtcNow(),
                    OrderNumber = orderNumber
                });
            }
            // Payment status must not depend on successful receipt/admission generation.
            MemcachedStore.Delete(MemcachedStore.GetCacheKey(
                MemcachedStore.CLASS_ORDER_INFO_RESPONSE_FORMAT_KEY, _orderID), _context);
        }


        protected void LoadOrderInfo(string orderID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(orderID))
            {
                SignupOrderDb dbOrder = DbCRUD<SignupOrderDb>.Read(orderID, context);
                if (FormatValue.NotNull(dbOrder))
                {
                    _email = dbOrder.Email;
                    _totalAmount = dbOrder.TotalAmount;
                }
            }
        }

        public Dictionary<string, CampaignClassSignupOrderInfo> GetCampaignOrderInfos()
        {
            return _dictCampaignClassSignupOrderInfo;
        }

        public string GetEmail()
        {
            return _email;
        }

        public decimal GetTotalAmount()
        {
            return _totalAmount;
        }
    }
}
