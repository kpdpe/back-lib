using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Class.Model;
using ScanPay.DataModel.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using ScanPay.Store.Model;
using ScanPay.Event.Model;
using System;

namespace ScanPay.Subscription.Model
{
    public class SummaryDetailInfo
    {
        [JsonProperty("month")]
        public DateTime Month { get; set; } = DateTime.UtcNow;

        [JsonProperty("capability")]
        public string Capability { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("created")]
        public long CreatedCount { get; set; } = 0;

        [JsonProperty("running")]
        public long RunningCount { get; set; } = 0;

        [JsonProperty("expired")]
        public long ExpiredCount { get; set; } = 0;
    }

    public abstract class CapabilitySummaryDetails: BaseLambdaClass 
    {
        protected string _organizationID = "";


        public abstract string GetCapabilityType();

        public virtual async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync()
        {
            await Task.FromResult(0);
            return null; 
        }

        public virtual async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync(DateTime dtStart, DateTime dtEnd)
        {
            SummaryDetailInfo summaryDetailInfo = await GetSummaryDetailInfoAsync();
            if (FormatValue.NotNull(summaryDetailInfo))
            {
                if (summaryDetailInfo.Month < dtStart && summaryDetailInfo.Month > dtEnd)
                {
                    summaryDetailInfo = new SummaryDetailInfo()
                    {
                        Capability = GetCapabilityType(),
                    };
                }
            }
            else 
            {
                summaryDetailInfo = new SummaryDetailInfo()
                {
                    Capability = GetCapabilityType(),
                };
            }

            return summaryDetailInfo;
        }

        public CapabilitySummaryDetails(string organizationID, ILambdaContext context)
            : base(context)
        {
            _organizationID = organizationID;    
        }
    }

    public class CampaignSummary : CapabilitySummaryDetails
    {
        public CampaignSummary(string organizationID, ILambdaContext context)
            : base( organizationID, context)
        { 
        }
        
        public override string GetCapabilityType()
        {
            return CapabilityType.TypeToString(CapabilityType.Type.Campaign);
        }

        public override async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync()
        {
            SummaryDetailInfo summaryDetailInfo = new SummaryDetailInfo()
            {
                Capability = GetCapabilityType(),
            };

            List<CampaignInfo> campaigns = await CampaignOperation.GetCampaignsAsync(_organizationID, _context);
            if (FormatValue.NotNull(campaigns)) 
            {
                long expiredCount = 0;

                foreach (CampaignInfo campaignInfo in campaigns)
                {
                    if (StatusStateType.StringToStatus(campaignInfo.StatusState) == StatusStateType.Type.Closed ||
                        StatusStateType.StringToStatus(campaignInfo.StatusState) == StatusStateType.Type.Expired) 
                    {
                        expiredCount++;
                    }
                }

                // all campaigns
                summaryDetailInfo.CreatedCount = campaigns.Count;

                // expired = closed or expired
                summaryDetailInfo.ExpiredCount = expiredCount;

                // running = open or running
                summaryDetailInfo.RunningCount = campaigns.Count - expiredCount;
            }

            return summaryDetailInfo;
        }
    }

    public class StoreSummary : CapabilitySummaryDetails
    {
        public StoreSummary(string organizationID, ILambdaContext context)
            : base(organizationID, context)
        {
        }

        public override string GetCapabilityType()
        {
            return CapabilityType.TypeToString(CapabilityType.Type.Store);
        }

        public override async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync()
        {
            SummaryDetailInfo summaryDetailInfo = new SummaryDetailInfo()
            {
                Capability = GetCapabilityType(),
            };
   
            List<StoreFront> stores = await StoreOperation.GetStoreFrontsAsync(_organizationID, _context);
            if (FormatValue.NotNull(stores)) 
            {
                long expiredCount = 0;

                foreach (StoreFront store in stores)
                {
                    if (StatusStateType.StringToStatus(store.StatusState) == StatusStateType.Type.Closed ||
                        StatusStateType.StringToStatus(store.StatusState) == StatusStateType.Type.Expired)
                    {
                        expiredCount++;
                    }
                }

                // all campaigns
                summaryDetailInfo.CreatedCount = stores.Count;

                // expired = closed or expired
                summaryDetailInfo.ExpiredCount = expiredCount;

                // running = open or running
                summaryDetailInfo.RunningCount = stores.Count - expiredCount;
            }

            return summaryDetailInfo;
        }
    }

    public class EventSummary : CapabilitySummaryDetails
    {
        public EventSummary(string organizationID, ILambdaContext context)
            : base(organizationID, context)
        {
        }

        public override string GetCapabilityType()
        {
            return CapabilityType.TypeToString(CapabilityType.Type.Event);
        }

        public override async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync()
        {
            SummaryDetailInfo summaryDetailInfo = new SummaryDetailInfo()
            {
                Capability = GetCapabilityType(),
            };

            List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(_organizationID, EventType.TypeToString(EventType.Type.Ticket), _context);
            if (FormatValue.NotNull(events))
            {
                long expiredCount = 0;

                foreach (DataModel.Model.Event ticketEvent in events)
                {
                    if (StatusStateType.StringToStatus(ticketEvent.StatusState) == StatusStateType.Type.Closed ||
                        StatusStateType.StringToStatus(ticketEvent.StatusState) == StatusStateType.Type.Expired)
                    {
                        expiredCount++;
                    }
                }

                // all campaigns
                summaryDetailInfo.CreatedCount = events.Count;

                // expired = closed or expired
                summaryDetailInfo.ExpiredCount = expiredCount;

                // running = open or running
                summaryDetailInfo.RunningCount = events.Count - expiredCount;
            }

            return summaryDetailInfo;
        }
    }

    public class AuctionSummary : CapabilitySummaryDetails
    {
        public AuctionSummary(string organizationID, ILambdaContext context)
            : base(organizationID, context)
        {
        }

        public override string GetCapabilityType()
        {
            return CapabilityType.TypeToString(CapabilityType.Type.Auction);
        }

        public override async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync()
        {
            SummaryDetailInfo summaryDetailInfo = new SummaryDetailInfo()
            {
                Capability = GetCapabilityType(),
            };

            List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(_organizationID, EventType.TypeToString(EventType.Type.Auction), _context);
            if (FormatValue.NotNull(events))
            {
                long expiredCount = 0;

                foreach (DataModel.Model.Event ticketEvent in events)
                {
                    if (StatusStateType.StringToStatus(ticketEvent.StatusState) == StatusStateType.Type.Closed ||
                        StatusStateType.StringToStatus(ticketEvent.StatusState) == StatusStateType.Type.Expired)
                    {
                        expiredCount++;
                    }
                }

                // all campaigns
                summaryDetailInfo.CreatedCount = events.Count;

                // expired = closed or expired
                summaryDetailInfo.ExpiredCount = expiredCount;

                // running = open or running
                summaryDetailInfo.RunningCount = events.Count - expiredCount;
            }

            return summaryDetailInfo;
        }
    }

    public class RaffleSummary : CapabilitySummaryDetails
    {
        public RaffleSummary(string organizationID, ILambdaContext context)
            : base(organizationID, context)
        {
        }

        public override string GetCapabilityType()
        {
            return CapabilityType.TypeToString(CapabilityType.Type.Raffle);
        }

        public override async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync()
        {
            SummaryDetailInfo summaryDetailInfo = new SummaryDetailInfo()
            {
                Capability = GetCapabilityType(),
            };

            List<DataModel.Model.Event> events = await EventOperation.GetEventsAsync(_organizationID, EventType.TypeToString(EventType.Type.Auction), _context);
            if (FormatValue.NotNull(events))
            {
                long expiredCount = 0;

                foreach (DataModel.Model.Event ticketEvent in events)
                {
                    if (StatusStateType.StringToStatus(ticketEvent.StatusState) == StatusStateType.Type.Closed ||
                        StatusStateType.StringToStatus(ticketEvent.StatusState) == StatusStateType.Type.Expired)
                    {
                        expiredCount++;
                    }
                }

                // all campaigns
                summaryDetailInfo.CreatedCount = events.Count;

                // expired = closed or expired
                summaryDetailInfo.ExpiredCount = expiredCount;

                // running = open or running
                summaryDetailInfo.RunningCount = events.Count - expiredCount;
            }

            return summaryDetailInfo;
        }
    }

    public class ClassSummary : CapabilitySummaryDetails
    {
        public ClassSummary(string organizationID, ILambdaContext context)
            : base(organizationID, context)
        {
        }

        public override string GetCapabilityType()
        {
            return CapabilityType.TypeToString(CapabilityType.Type.Class);
        }

        public override async Task<SummaryDetailInfo> GetSummaryDetailInfoAsync()
        {
            SummaryDetailInfo summaryDetailInfo = new SummaryDetailInfo()
            {
                Capability = GetCapabilityType(),
            };

            List<DataModel.Model.Class> classes = await ClassOperation.GetClassesAsync(_organizationID, _context);
            if (FormatValue.NotNull(classes))
            {
                long expiredCount = 0;

                foreach (DataModel.Model.Class classInfo in classes)
                {
                    if (StatusStateType.StringToStatus(classInfo.StatusState) == StatusStateType.Type.Closed ||
                        StatusStateType.StringToStatus(classInfo.StatusState) == StatusStateType.Type.Expired)
                    {
                        expiredCount++;
                    }
                }

                // all classes
                summaryDetailInfo.CreatedCount = classes.Count;

                // expired = closed or expired
                summaryDetailInfo.ExpiredCount = expiredCount;

                // running = open or running
                summaryDetailInfo.RunningCount = classes.Count - expiredCount;
            }

            return summaryDetailInfo;
        }
    }

    public class SubscriptionSummary
    {
        [JsonProperty("campaign_summary")]
        public SummaryDetailInfo CampaignSummary { get; set; } = new SummaryDetailInfo();

        [JsonProperty("store_summary")]
        public SummaryDetailInfo StoreSummary { get; set; } = new SummaryDetailInfo();

        [JsonProperty("event_summary")]
        public SummaryDetailInfo EventSummary { get; set; } = new SummaryDetailInfo();

        [JsonProperty("auction_summary")]
        public SummaryDetailInfo AuctionSummary { get; set; } = new SummaryDetailInfo();
        
        [JsonProperty("raffle_summary")]
        public SummaryDetailInfo RaffleSummary { get; set; } = new SummaryDetailInfo();

        [JsonProperty("class_summary")]
        public SummaryDetailInfo ClassSummary { get; set; } = new SummaryDetailInfo();
    }
}
