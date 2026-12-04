using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Spotlight.Model
{
    public class SpotlightOperation : BaseLambdaClass
    {
        public static async Task RefreshSpotlightItemsCacheAsync(string communityID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<SpotlightItem> causes = null;

            if (FormatValue.NotEmptyValue(communityID))
            {
                if (checkCacheExists)
                {
                    causes = MemcachedStore.Get<List<SpotlightItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.NotNull(causes) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    causes = await GetSpotlightItemsAsync(communityID, context, false);

                    if (causes.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<SpotlightItem>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), causes, context);
                    }
                }
            }
        }

        public static SpotlightItem SpotlightItemFromDb(SpotlightItemDb dbSpotlineItem, ILambdaContext context)
        {
            SpotlightItem item = null;
            if (FormatValue.NotNull(dbSpotlineItem))
            {
                item = new SpotlightItem()
                {
                    Description = dbSpotlineItem.Description,
                    CampaignID = dbSpotlineItem.CampaignID,
                    DonateNowUrl = dbSpotlineItem.DonateNowUrl,
                    Type = dbSpotlineItem.Type,
                    ImageUrl = dbSpotlineItem.ImageUrl,
                    LearnMoreUrl = dbSpotlineItem.LearnMoreUrl,
                    SpotlightItemID = dbSpotlineItem.SpotlightItemID,
                    StatusState = dbSpotlineItem.StatusState,
                    VideoUrl = dbSpotlineItem.VideoUrl,
                    HeadlineMessage = dbSpotlineItem.HeadlineMessage,
                    Runway = dbSpotlineItem.Runway,
                    CampaignName = dbSpotlineItem.CampaignName,
                    CommunityID = dbSpotlineItem.CommunityID,
                    CommunityType = dbSpotlineItem.CommunityType,
                    OrganizationName = dbSpotlineItem.OrganizationName,
                    QRCodeUrl = dbSpotlineItem.QRCodeUrl,
                    OrganizationID = dbSpotlineItem.OrganizationID,
                    Mission = dbSpotlineItem.Mission,
                    Summary = dbSpotlineItem.Summary,
                    Category = dbSpotlineItem.Category,
                    Stage = dbSpotlineItem.Stage,
                    Location = dbSpotlineItem.Location,
                    LogoUrl = dbSpotlineItem.LogoUrl,
                    FeaturedCampaignID = dbSpotlineItem.FeaturedCampaignID,
                    ImpactHighlights = dbSpotlineItem.ImpactHighlights ?? new List<string>(),
                    Featured = dbSpotlineItem.Featured,
                    SortOrder = dbSpotlineItem.SortOrder
                };
            }

            return item;
        }

        public static async Task<List<SpotlightItem>> GetSpotlightItemsByStatusAsync(string communityID, string statusState, ILambdaContext context, bool useCache = true)
        {
            List<SpotlightItem> items = null;

            try
            {
                items = await GetSpotlightItemsAsync(communityID, context, useCache);
                if (FormatValue.NotNull(items))
                {
                    // filter by status
                    items = items.FindAll(item => FormatValue.IsEqual(item.StatusState, statusState));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SpotlightOperation::GetSpotlightItemsByStatusAsync", ex, context);
                throw;
            }

            return items;
        }

        public static async Task<List<SpotlightItem>> GetSpotlightItemsAsync(string communityID, ILambdaContext context, bool useCache = true)
        {
            List<SpotlightItem> items = null;

            try
            {
                if (useCache)
                {
                    items = MemcachedStore.Get<List<SpotlightItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.IsNull(items))
                {
                    items = new List<SpotlightItem>();
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_CommunityID", new AttributeValue(communityID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SpotlightItem",
                        IndexName = "CommunityID-index",
                        KeyConditionExpression = "CommunityID = :v_CommunityID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SpotlightItemDb> itemDbs = DbCRUD<SpotlightItemDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(itemDbs))
                    {
                        await foreach (SpotlightItemDb itemDb in itemDbs)
                        {
                            var item = SpotlightItemFromDb(itemDb, context);
                            if (FormatValue.NotNull(item))
                            {
                                items.Add(item);
                            }
                        }

                        if (useCache)
                        {
                            if (FormatValue.NotNull(items))
                            {
                                if (items.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<SpotlightItem>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), items, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SpotlightOperation::GetSpotlightItemsAsync", ex, context);
                throw;
            }

            return items;
        }

        public static async Task<SpotlightItem> GetSpotlightItemAsync(string communityID, string spotlightItemID, ILambdaContext context, bool useCache = true)
        {
            SpotlightItem spotlightItem = null;
            try
            {
                if (FormatValue.NotEmptyValue(spotlightItemID))
                {
                    List<SpotlightItem> items = await GetSpotlightItemsAsync(communityID, context, useCache);
                    if (FormatValue.NotNull(items))
                    {
                        spotlightItem = items.Find(item => FormatValue.IsEqual(item.SpotlightItemID, spotlightItemID));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SpotlightOperation::GetSpotlightItemAsync", ex, context);
                throw;
            }

            return spotlightItem;
        }

        public static async Task UpdateSpotlightItemAsync(string communityID, string spotlightItemID, string statusState, string headline, ILambdaContext context, string qrcodeUrl = "")
        {
            try
            {
                if (FormatValue.NotEmptyValue(spotlightItemID))
                {
                    // does the default store exists?
                    SpotlightItemDb dbItem = await DbCRUD<SpotlightItemDb>.ReadAsync(spotlightItemID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<SpotlightItemDb>.UpdateAsync(spotlightItemID, context, put: () =>
                            new SpotlightItemDb
                            {
                                QRCodeUrl = FormatValue.NotEmptyValue(qrcodeUrl) ? qrcodeUrl : dbItem.QRCodeUrl,
                                HeadlineMessage = FormatValue.NotEmptyValue(headline) ? headline : dbItem.HeadlineMessage,
                                StatusState = FormatValue.NotEmptyValue(statusState) ? statusState : dbItem.StatusState,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshSpotlightItemsCacheAsync(communityID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SpotlightOperation::UpdateSpotlightItem", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateSpotlightItemAsync(string communityID, string campaignID, string type, string statusState, string headlineMessage, ILambdaContext context, string qrcodeUrl="")
        {
            string spotlightItemID = "";
            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    string donateNowShortCode = "";
                    string videoUrl = "";
                    string learnMoreUrl = "";
                    string imageUrl = "";
                    string description = "";
                    string campaignName = "";
                    string organizationID = "";
                    string organizationName = "";

                    spotlightItemID = FormatValue.NewID();

                    // check if the campaign exists
                    CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(campaignID, context);
                    if (FormatValue.IsNull(dbCampaign))
                    {
                        // organization
                        type = SpotlightItemType.TypeToString(SpotlightItemType.Type.Organization);

                        OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(campaignID, context);
                        if (FormatValue.IsNull(dbOffering))
                        {
                            // doesn't exist - create new
                            throw ResponseStatusFactory.BadRequest($"CampaignID {campaignID} does not exist!");
                        }
                        else
                        {
                            if (FormatValue.EmptyValue(dbOffering.GiveNowTinyUrlShortCode))
                            {
                                // create a new one
                                dbOffering.GiveNowTinyUrlShortCode = await DataOperation.CreateTinyUrlAsync(dbOffering.GiveNowUrl, EventType.TypeToString(EventType.Type.Give), campaignID, context);
                                await DbCRUD<OfferingDb>.UpdateAsync(dbOffering.OfferingID, context, put: () => new OfferingDb
                                {
                                    GiveNowTinyUrlShortCode = dbOffering.GiveNowTinyUrlShortCode,
                                    LastUpdate = DefaultValue.UtcNow()

                                });
                            }

                            if (FormatValue.EmptyValue(dbOffering.TinyUrlShortCode))
                            {
                                // create a new one
                                dbOffering.TinyUrlShortCode = await CampaignOperation.CreateCampaignTinyUrlAsync(dbOffering.AccountID, campaignID, context);
                                await DbCRUD<OfferingDb>.UpdateAsync(dbOffering.OfferingID, context, put: () => new OfferingDb
                                {
                                    TinyUrlShortCode = dbOffering.TinyUrlShortCode,
                                    LastUpdate = DefaultValue.UtcNow()
                                });
                            }

                            // spotlight item - learn more redirects to white label campaign for the organization
                            // description - organization description
                            OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(dbOffering.AccountID, context);
                            if (FormatValue.NotNull(dbOrg))
                            {
                                description = dbOrg.Description;
                                organizationName = dbOrg.DisplayName;
                                campaignName = "General Fund";
                                organizationID = dbOrg.AccountID;
                            }

                            donateNowShortCode = dbOffering.GiveNowTinyUrlShortCode;
                            videoUrl = dbOffering.VideoUrl;
                            learnMoreUrl = FormatValue.SponsorUrl(organizationID, spotlightItemID, context);
                            imageUrl = dbOffering.ImageUrl;
                            description = dbOffering.Description;
                        }
                    }
                    else
                    {
                        // cause - is it a headline cause or a spotlight cause?
                        if (SpotlightItemType.StringToType(type) != SpotlightItemType.Type.Headline)
                        {
                            // campaign
                            type = SpotlightItemType.TypeToString(SpotlightItemType.Type.Cause);
                        }

                        if (FormatValue.EmptyValue(dbCampaign.GiveNowTinyUrlShortCode))
                        {
                            // create a new one
                            dbCampaign.GiveNowTinyUrlShortCode = await DataOperation.CreateTinyUrlAsync(dbCampaign.GiveNowUrl, EventType.TypeToString(EventType.Type.Give), campaignID, context);
                            await DbCRUD<CampaignDb>.UpdateAsync(dbCampaign.CampaignID, context, put: () => new CampaignDb
                            {
                                GiveNowTinyUrlShortCode = dbCampaign.GiveNowTinyUrlShortCode,
                                LastUpdate = DefaultValue.UtcNow()

                            });
                        }

                        if (FormatValue.EmptyValue(dbCampaign.TinyUrlShortCode))
                        {
                            // create a new one
                            dbCampaign.TinyUrlShortCode = await CampaignOperation.CreateCampaignTinyUrlAsync(dbCampaign.AccountID, campaignID, context);
                            await DbCRUD<CampaignDb>.UpdateAsync(dbCampaign.CampaignID, context, put: () => new CampaignDb
                            {
                                TinyUrlShortCode = dbCampaign.TinyUrlShortCode,
                                LastUpdate = DefaultValue.UtcNow()
                            });
                        }

                        OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(dbCampaign.AccountID, context);
                        if (FormatValue.NotNull(dbOrg))
                        {
                            organizationName = dbOrg.DisplayName;
                        }

                        // spotlight item - learn more redirects to white label campaign for spotlight -- [RUNWAY]campaign.gogiveanywhere.com/spotlight?spotlight_id={campaignID}
                        donateNowShortCode = dbCampaign.GiveNowTinyUrlShortCode;
                        videoUrl = dbCampaign.VideoUrl;
                        learnMoreUrl = FormatValue.SponsorUrl(organizationID, spotlightItemID, context);
                        imageUrl = dbCampaign.ImageUrl;
                        description = dbCampaign.Description;
                        campaignName = dbCampaign.CampaignName;
                    }

                    string learnMoreTinyUrl = learnMoreUrl;
                    if (FormatValue.NotEmptyValue(learnMoreUrl))
                    {
                        // remove any special characters from the campaign name
                        string learnMoreTinyUrlShortCode = await DataOperation.CreateTinyUrlAsync(learnMoreUrl, EventType.TypeToString(EventType.Type.Spotlight), spotlightItemID, context);
                        if (FormatValue.NotEmptyValue(learnMoreTinyUrlShortCode))
                        {
                            learnMoreTinyUrl = FormatValue.TinyUrl(learnMoreTinyUrlShortCode);
                        }
                    }
                    string modifedDonateNowShowCode = "";
                    string donateNowUrl = await DataOperation.TinyUrlLookup(donateNowShortCode, context);
                    if (FormatValue.NotEmptyValue(donateNowUrl))
                    {
                        // need to append the spotlight item id to the donate now url so it can return to spotlight page after donation - exclude organization
                        if (FormatValue.NotEqual(type, SpotlightItemType.TypeToString(SpotlightItemType.Type.Organization)))
                        {
                            modifedDonateNowShowCode = await DataOperation.CreateTinyUrlAsync($"{donateNowUrl}&spotlightid={spotlightItemID}", EventType.TypeToString(EventType.Type.Spotlight), spotlightItemID, context);
                        }
                    }

                    SpotlightItemDb item = new SpotlightItemDb
                    {
                        SpotlightItemID = spotlightItemID,
                        CampaignID = campaignID,
                        Description = description,
                        DonateNowUrl = FormatValue.NotEmptyValue(modifedDonateNowShowCode) ? FormatValue.TinyUrl(modifedDonateNowShowCode) : FormatValue.TinyUrl(donateNowShortCode),
                        HeadlineMessage = headlineMessage,
                        ImageUrl = imageUrl,
                        LearnMoreUrl = learnMoreTinyUrl,
                        StatusState = statusState,
                        Type = type,
                        VideoUrl = videoUrl,
                        CampaignName = campaignName,
                        LastUpdate = DefaultValue.UtcNow(),
                        Runway = AWSBaseClass.GetAlias(context), 
                        OrganizationName = organizationName,
                        CommunityID = communityID,
                        CommunityType = DataModel.Model.CommunityType.TypeToString(DataModel.Model.CommunityType.Type.Platform),
                        QRCodeUrl = qrcodeUrl,
                        OrganizationID = organizationID,
                        Mission = description,
                        Summary = description,
                        FeaturedCampaignID = campaignID,
                    };

                    await DbCRUD<SpotlightItemDb>.CreateAsync(item, context);
                    await RefreshSpotlightItemsCacheAsync(communityID, context, false);
                }
                else
                {
                    throw ResponseStatusFactory.Forbidden($"CampaignID is empty! Cannot create a spotlight without a associated id!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SpotlightOperation::CreateSpotlightItemAsync", ex, context);
                throw;
            }
            return spotlightItemID;
        }

        public static async Task<string> GetSpotlightUrlAsync(string spotlightID, string organizationID, ILambdaContext context)
        {
            string url = FormatValue.SpotlightUrl(spotlightID, organizationID, context);
            string shortCode = await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Spotlight), spotlightID, context);
            return FormatValue.TinyUrl(shortCode);
        }

        public static async Task RemoveSpotlightItemAsync(string communityID, string spotlightID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(spotlightID))
                {
                    SpotlightItemDb dbItem = await DbCRUD<SpotlightItemDb>.ReadAsync(spotlightID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        // don't remove - just tag it as expired
                        await DbCRUD<SpotlightItemDb>.UpdateAsync(spotlightID, context, put: () => new SpotlightItemDb
                        {
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Expired),
                            LastUpdate = DefaultValue.UtcNow()

                        });
                        await RefreshSpotlightItemsCacheAsync(communityID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SpotlightOperation::RemoveSpotlightItemAsync", ex, context);
                throw;
            }

        }
    }
}
