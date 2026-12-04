using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Ticket.Model
{
    public class ProcessTicketOrder
    {
        protected string _orderID = "";
        protected TicketOrder _order = null;
        protected List<TicketOrderItem> _orderItems = null;
        protected Dictionary<string, CampaignTicketOrderInfo> _dictCampaignTicketOrderInfo = new Dictionary<string, CampaignTicketOrderInfo>();

        protected ILambdaContext _context = null;

        protected string _email = "";
        protected decimal _totalAmount = 0;

        protected ProcessTicketOrder() { }

        public ProcessTicketOrder(string orderID, List<TicketOrderItem> orderItems, ILambdaContext context)
        {
            _orderID = orderID;
            _orderItems = orderItems;
            _context = context;
        }

        public async Task DoItAsync()
        {
            // load the order 
            LoadOrderInfo(_orderID, _context);
            TicketOrderDb dbOrder = await DbCRUD<TicketOrderDb>.ReadConsistentAsync(_orderID, _context);
            if (dbOrder?.SponsorshipCheckout?.CartChannel == "event")
            {
                await CombinedTicketInventory.ApplyAsync(dbOrder, _orderItems, _context);
                dbOrder = await DbCRUD<TicketOrderDb>.ReadConsistentAsync(_orderID, _context);
            }
            bool orderAlreadyPaid = FormatValue.NotNull(dbOrder) &&
                StatusStateType.StringToStatus(dbOrder.StatusState) == StatusStateType.Type.Paid;

            // sync invetory if needed
            foreach (TicketOrderItem orderItem in _orderItems)
            {
                if (FormatValue.NotEmptyValue(orderItem.TicketTypeID))
                {
                    TicketTypeDb dbTicketType = await DbCRUD<TicketTypeDb>.ReadAsync(orderItem.TicketTypeID, _context);
                    if (FormatValue.NotNull(dbTicketType))
                    {
                        if (!orderAlreadyPaid && dbTicketType.NumberOnHand > 0)
                        {
                            // track inventoy -- update number on hand
                            long adjustedNumberOnHand = dbTicketType.NumberOnHand - orderItem.Quantity;

                            // update store front item
                            await DbCRUD<TicketTypeDb>.UpdateAsync(orderItem.TicketTypeID, _context, put: () => new TicketTypeDb
                            {
                                NumberOnHand = adjustedNumberOnHand,
                                LastUpdate = DefaultValue.UtcNow()
                            });
                        }

                        // Ticket GETs share an organization-wide cache. Invalidate it even
                        // for an already-paid retry so stale inventory can be repaired
                        // without deducting the order quantity a second time.
                        MemcachedStore.Delete(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_TICKET_TYPES_FORMAT_KEY,
                                dbTicketType.AccountID), _context);

                        // group order items into campaign bucket
                        if (FormatValue.NotEmptyValue(orderItem.EventID))
                        {
                            if (!_dictCampaignTicketOrderInfo.ContainsKey(orderItem.EventID))
                            {
                                EventDb dbTicketEvent = await DbCRUD<EventDb>.ReadAsync(orderItem.EventID, _context);
                                if (FormatValue.NotNull(dbTicketEvent))
                                {
                                    // campaign
                                    if (FormatValue.NotEmptyValue(dbTicketEvent.CampaignID))
                                    {
                                        CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(dbTicketEvent.CampaignID, _context);
                                        if (FormatValue.NotNull(dbCampaign))
                                        {
                                            List<TicketOrderItem> items = new List<TicketOrderItem>() { orderItem };
                                            CampaignTicketOrderInfo campaignOrderInfo = new CampaignTicketOrderInfo()
                                            {
                                                CampaignID = dbTicketEvent.CampaignID,
                                                CampaignName = dbCampaign.CampaignName,
                                                CampaignType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, _context),
                                                TotalAmount = (orderItem.Price * orderItem.Quantity),
                                                Items = items,
                                            };

                                            _dictCampaignTicketOrderInfo.Add(orderItem.EventID, campaignOrderInfo);
                                        }
                                        else
                                        {
                                            // general offering 
                                            OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(dbTicketEvent.CampaignID, _context);
                                            if (FormatValue.NotNull(dbOffering))
                                            {
                                                List<TicketOrderItem> items = new List<TicketOrderItem>() { orderItem };
                                                CampaignTicketOrderInfo campaignOrderInfo = new CampaignTicketOrderInfo()
                                                {
                                                    CampaignID = dbTicketEvent.CampaignID,
                                                    CampaignName = "General Fund",
                                                    CampaignType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Offering, _context),
                                                    TotalAmount = (orderItem.Price * orderItem.Quantity),
                                                    Items = items,
                                                };

                                                _dictCampaignTicketOrderInfo.Add(orderItem.EventID, campaignOrderInfo);
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (FormatValue.NotNull(_dictCampaignTicketOrderInfo[orderItem.EventID]))
                                {
                                    _dictCampaignTicketOrderInfo[orderItem.EventID].TotalAmount += (orderItem.Price * orderItem.Quantity);
                                    _dictCampaignTicketOrderInfo[orderItem.EventID].Items.Add(orderItem);
                                }
                            }
                        }
                    }
                }
            }

            // is there an order number already?
            string orderNumber = "";
            if(FormatValue.NotNull(dbOrder))
            {
                orderNumber = FormatValue.NotEmptyValue(dbOrder.OrderNumber) ? dbOrder.OrderNumber : 
                    await TicketOperation.GenerateOrderNumberAsync(_orderID, _context);
            }

            if (!orderAlreadyPaid)
            {
                await DbCRUD<TicketOrderDb>.UpdateAsync(_orderID, _context, put: () => new TicketOrderDb
                {
                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Paid),
                    LastUpdate = DefaultValue.UtcNow(),
                    OrderNumber = orderNumber
                });
            }
        }


        protected void LoadOrderInfo(string orderID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(orderID))
            {
                TicketOrderDb dbTicketOrder = DbCRUD<TicketOrderDb>.Read(orderID, context);
                if (FormatValue.NotNull(dbTicketOrder))
                {
                    _email = dbTicketOrder.Email;
                    _totalAmount = dbTicketOrder.TotalAmount;
                }
            }
        }

        public Dictionary<string, CampaignTicketOrderInfo> GetCampaignOrderInfos()
        {
            return _dictCampaignTicketOrderInfo;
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
