using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{
    public class CampaignResult
    {
        [JsonProperty("collection_result")]
        public CollectionResult CollectionResult { get; set; } = new CollectionResult();

        [JsonProperty("likes")]
        public long Likes { get; set; } = 0;

        [JsonProperty("percent_goal")]
        public int PercentGoal { get; set; } = 0;
    }

    public class GetCampaignInfoList : BaseLambdaClass
    {
        public const string GENERAL_FUND = "General Fund";
        protected string _accountID = "";

        protected GetCampaignInfoList()
        {
        }

        public GetCampaignInfoList(string accountID, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
        }

        public static long GetGiftCount(Dictionary<string, long> dictGiftCount, ILambdaContext context)
        {
            long count = 0;
            string alias = AWSBaseClass.GetAlias(context);

            if (FormatValue.NotNull(dictGiftCount))
            {
                if (dictGiftCount.ContainsKey(alias))
                {
                    count = dictGiftCount[alias];
                }
            }

            return count;
        }

        public static string GetFormattedDate(DateTime? dtTime)
        {
            string dateString = "";

            if (FormatValue.DateDefined(dtTime))
            {
                dateString = FormatValue.Date(dtTime.Value);
            }

            return dateString;
        }

        public static decimal GetCollectedAmount(Dictionary<string, decimal> dictReceivedAmount, ILambdaContext context)
        {
            decimal amount = 0;
            string alias = AWSBaseClass.GetAlias(context);

            if (FormatValue.NotNull(dictReceivedAmount))
            {
                if (dictReceivedAmount.ContainsKey(alias))
                {
                    amount = dictReceivedAmount[alias];
                }
            }

            return amount;
        }

        protected async Task<string> GetOfferingImageUrlAsync(string organizationID)
        {
            string imageUrl = "";
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(organizationID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "Image",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<ImageDb> images = DbCRUD<ImageDb>.QueryAsync(request, _context);
                    if (FormatValue.NotNull(images))
                    {
                        await foreach (ImageDb image in images)
                        {
                            if (await IsOrganizationAsync(organizationID, _context))
                            {
                                imageUrl = FormatValue.NotEmptyValue(image.ImageUrl) ? image.ImageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE;
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"GivingAPIService::GetOfferingImageUrl", ex, _context);
                throw;
            }

            return imageUrl;
        }

        public static async Task<bool> IsOrganizationAsync(string accountID, ILambdaContext context)
        {
            bool isOrganization = false;

            if (FormatValue.NotEmptyValue(accountID))
            {
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    if (AccountType.StringToType(dbAccount.AccountType) == AccountType.Type.Organization)
                    {
                        isOrganization = true;
                    }
                }
            }

            return isOrganization;
        }

        public static async Task<string> GetOwnerNameAsync(string accountID, ILambdaContext context)
        {
            string ownerName = "";

            if (await IsOrganizationAsync(accountID, context))
            {
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    ownerName = dbOrg.Name;
                }
            }
            else
            {
                IndividualDb dbIndividual = await DbCRUD<IndividualDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbIndividual))
                {
                    if (FormatValue.EmptyValue(dbIndividual.Firstname) && FormatValue.EmptyValue(dbIndividual.Lastname))
                    {
                        AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                        if (FormatValue.NotNull(dbAccount))
                        {
                            ownerName = dbAccount.Username;
                        }
                    }
                    else
                    {
                        ownerName = $"{dbIndividual.Firstname} {dbIndividual.Lastname}";
                    }
                }
            }

            return ownerName;
        }

        public static async Task<string> GetOwnerDisplayNameAsync(string accountID, ILambdaContext context)
        {
            string ownerDisplayName = "";

            if (await IsOrganizationAsync(accountID, context))
            {
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    ownerDisplayName = dbOrg.DisplayName;
                }

                // if no display name -> return org name
                if (FormatValue.EmptyValue(ownerDisplayName)) 
                {
                    ownerDisplayName = await GetOwnerNameAsync(accountID, context);
                }
            }
            else
            {
                IndividualDb dbIndividual = await DbCRUD<IndividualDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbIndividual))
                {
                    if (FormatValue.EmptyValue(dbIndividual.Firstname) && FormatValue.EmptyValue(dbIndividual.Lastname))
                    {
                        AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                        if (FormatValue.NotNull(dbAccount))
                        {
                            ownerDisplayName = dbAccount.Username;
                        }
                    }
                    else
                    {
                        ownerDisplayName = $"{dbIndividual.Firstname} {dbIndividual.Lastname}";
                    }
                }
            }

            return ownerDisplayName;
        }



        public async Task<List<CampaignInfo>> GetOpenCampaignInfoListAsync()
        {
            List<CampaignInfo> infoList = new List<CampaignInfo>();
            try
            {
                if (FormatValue.NotEmptyValue(_accountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(_accountID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "Campaign",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<CampaignDb> campaigns = DbCRUD<CampaignDb>.QueryAsync(request, _context);
                    if (FormatValue.NotNull(campaigns))
                    {
                        // Sort the list by date in descending order
                        var sortedCampaigns = campaigns.OrderByDescending(obj => obj.StartDate);
                        await foreach (CampaignDb campaign in sortedCampaigns)
                        {
                            if ((StatusStateType.StringToStatus(campaign.StatusState) == StatusStateType.Type.Open) ||
                                (StatusStateType.StringToStatus(campaign.StatusState) == StatusStateType.Type.Active) ||
                                (StatusStateType.StringToStatus(campaign.StatusState) == StatusStateType.Type.Running) ||
                                (StatusStateType.StringToStatus(campaign.StatusState) == StatusStateType.Type.Created))
                            {
                                if (FormatValue.DateDefined(campaign.EndDate))
                                {
                                    if (campaign.EndDate.Value.Date < DefaultValue.UtcNow().Date)
                                    {
                                        // campaign expired marked it close and don't add to open list
                                        await DbCRUD<CampaignDb>.UpdateAsync(campaign.CampaignID, _context, put: () => new CampaignDb
                                        {
                                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Expired),
                                            AccountStatusKey =
                                                CampaignDb.BuildAccountStatusKey(
                                                    campaign.AccountID,
                                                    StatusStateType.StatusToString(StatusStateType.Type.Expired)),
                                            CreateDateEpochMs =
                                                new DateTimeOffset(
                                                    DateTime.SpecifyKind(
                                                        campaign.CreateDate,
                                                        DateTimeKind.Utc))
                                                    .ToUnixTimeMilliseconds(),
                                            LastUpdate = DefaultValue.UtcNow()
                                        });

                                        CampaignOperation.RemoveCampaignResult(campaign.CampaignID, _context);
                                    }
                                    else
                                    {
                                        CollectionResult collectionResult = CampaignOperation.GetCollectionResult(campaign, _context);
                                        CampaignInfo info = await ToCampaignInfoAsync(campaign, _context);
                                        if (FormatValue.NotNull(collectionResult))
                                        {
                                            infoList.Add(info);

                                            // add it to the cache
                                            CampaignResult campaignResult = new CampaignResult()
                                            {
                                                CollectionResult = collectionResult,
                                                PercentGoal = campaign.GoalAmount > 0 ? (int)(100 * (collectionResult.Amount / campaign.GoalAmount)) : 0,
                                                Likes = campaign.Likes
                                            };

                                            CampaignOperation.UpdateCampaignResultCache(campaign.CampaignID, campaignResult, _context);
                                        }
                                    }
                                }
                                else
                                {
                                    CollectionResult collectionResult = CampaignOperation.GetCollectionResult(campaign, _context);
                                    if (FormatValue.NotNull(collectionResult))
                                    {
                                        CampaignInfo info = await ToCampaignInfoAsync(campaign, _context);
                                        if (FormatValue.NotNull(info))
                                        {
                                            infoList.Add(info);

                                            // add it to the cache
                                            CampaignResult campaignResult = new CampaignResult()
                                            {
                                                CollectionResult = collectionResult,
                                                PercentGoal = campaign.GoalAmount > 0 ? (int)(100 * (collectionResult.Amount / campaign.GoalAmount)) : 0,
                                                Likes = campaign.Likes
                                            };

                                            CampaignOperation.UpdateCampaignResultCache(campaign.CampaignID, campaignResult, _context);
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
                Logger.Error($"GivingAPI::GetOpenCampaignInfoList", ex, _context);
                throw;
            }
            return infoList;
        }

        public static Task<CampaignInfo> GetOfferingInfoAsync(string accountID, ILambdaContext context) =>
            GetOfferingInfoAsync(accountID, context, persistMetadata: true);

        public static async Task<CampaignInfo> GetOfferingInfoAsync(string accountID, ILambdaContext context, bool persistMetadata)
        {
            CampaignInfo info = null;
            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                if (AccountType.StringToType(dbAccount.AccountType) == AccountType.Type.Organization)
                {
                    OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbOrg))
                    {
                        if (FormatValue.NotEmptyValue(dbOrg.LocationID))
                        {
                            OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(dbOrg.LocationID, context);
                            if (FormatValue.NotNull(dbOffering))
                            {
                                CollectionResult collectionResult = CampaignOperation.GetCollectionResult(dbOffering, context);
                                if (FormatValue.NotNull(collectionResult))
                                {
                                    string giveNowUrl = "";
                                    string giveNowTinyUrlShortCode = "";
                                    string tinyUrl = "";
                                    string runway = "";
                                    if (persistMetadata && (FormatValue.EmptyValue(dbOffering.GiveNowUrl) || FormatValue.EmptyValue(dbOffering.GiveNowTinyUrlShortCode) || 
                                        FormatValue.EmptyValue(dbOffering.TinyUrlShortCode) || FormatValue.EmptyValue(dbOffering.Runway)))
                                    {
                                        giveNowUrl = await QRCodeOperation.GetRedirectUrlAsync(dbOffering.OfferingID, context);
                                        giveNowTinyUrlShortCode = await QRCodeOperation.GetRedirectTinyUrlShortCodeAsync(dbOffering.OfferingID, context);
                                        tinyUrl = await CampaignOperation.CreateCampaignTinyUrlAsync(dbOffering.AccountID, dbOffering.OfferingID, context);
                                        runway = GetAlias(context);

                                        // campaign expired marked it close and don't add to open list
                                        await DbCRUD<CampaignDb>.UpdateAsync(dbOffering, context, put: () => new CampaignDb
                                        {
                                            GiveNowUrl = FormatValue.NotEmptyValue(dbOffering.GiveNowUrl) ? dbOffering.GiveNowUrl : giveNowUrl,
                                            GiveNowTinyUrlShortCode = FormatValue.NotEmptyValue(dbOffering.GiveNowTinyUrlShortCode) ? dbOffering.GiveNowTinyUrlShortCode : giveNowTinyUrlShortCode,
                                            TinyUrlShortCode = FormatValue.NotEmptyValue(dbOffering.TinyUrlShortCode) ? dbOffering.TinyUrlShortCode : tinyUrl,
                                            Runway = FormatValue.NotEmptyValue(dbOffering.Runway) ? dbOffering.Runway : runway,
                                            LastUpdate = DefaultValue.UtcNow()
                                        });
                                    }

                                    // Public reads may resolve an existing QR destination, but never
                                    // wait for short-link creation or metadata repair.
                                    if (!persistMetadata && FormatValue.EmptyValue(dbOffering.GiveNowUrl))
                                        giveNowUrl = await QRCodeOperation.GetRedirectUrlAsync(dbOffering.OfferingID, context);
                                    if (!persistMetadata) runway = GetAlias(context);

                                    info = new CampaignInfo()
                                    {
                                        OwnerName = dbOrg.Name,
                                        OwnerDisplayName = FormatValue.NotEmptyValue(dbOrg.DisplayName) ? dbOrg.DisplayName : dbOrg.Name,
                                        OwnerID = dbOrg.AccountID,
                                        Description = dbOrg.Description,
                                        EndDate = GetFormattedDate(DateTime.MinValue),
                                        StartDate = GetFormattedDate(dbOffering.CreateDate),
                                        CreateDate = dbOffering.CreateDate,
                                        Gifts = collectionResult.GiftCount,
                                        ReceivedAmount = collectionResult.Amount,
                                        ImageUrl = FormatValue.NotEmptyValue(dbOffering.ImageUrl) ? dbOffering.ImageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE,
                                        VideoUrl = FormatValue.NotEmptyValue(dbOffering.VideoUrl) ? dbOffering.VideoUrl : "",
                                        PosterUrl = FormatValue.NotEmptyValue(dbOffering.PosterUrl) ? dbOffering.PosterUrl : "",
                                        GoalAmount = 0,
                                        TagLine = dbOrg.Tagline,
                                        Likes = dbOffering.Likes,
                                        QRCodeUrl = dbOffering.QRCodeUrl,
                                        QRCodeID = dbOffering.OfferingID,
                                        Campaign = GENERAL_FUND,
                                        StatusState = dbOffering.StatusState,
                                        ShowCampaign = true,
                                        GiveNowUrl = FormatValue.NotEmptyValue(dbOffering.GiveNowUrl) ? dbOffering.GiveNowUrl : giveNowUrl,
                                        GiveNowTinyUrlShortCode = FormatValue.NotEmptyValue(dbOffering.GiveNowTinyUrlShortCode) ? dbOffering.GiveNowTinyUrlShortCode : giveNowTinyUrlShortCode,
                                        TinyUrlShortCode = FormatValue.NotEmptyValue(dbOffering.TinyUrlShortCode) ? dbOffering.TinyUrlShortCode : tinyUrl,
                                        Runway = FormatValue.NotEmptyValue(dbOffering.Runway) ? dbOffering.Runway : runway,
                                        AllowDonorCreateTeam = dbOffering.AllowDonorCreateTeam,
                                        CallToActionButtons = dbOrg.CallToActionButtons    
                                    };

                                    // add it to the cache
                                    CampaignResult campaignResult = new CampaignResult()
                                    {
                                        CollectionResult = collectionResult,
                                        Likes = dbOffering.Likes
                                    };

                                    CampaignOperation.UpdateCampaignResultCache(dbOrg.LocationID, campaignResult, context);

                                }
                            }
                        }
                    }
                }
            }

            return info;
        }

        protected async Task<List<CampaignInfo>> GetAvailableRunningCampaignsAsync()
        {
            List<CampaignInfo> runningCampaigns = new List<CampaignInfo>();
            var elapsed = Stopwatch.StartNew();
            TraceCampaignDiagnostic(_context, "GetAvailableRunningCampaigns.start");

            try
            {
                // get from cache
                runningCampaigns =
                    await TraceCampaignStepAsync(
                        _context,
                        "GetAvailableRunningCampaigns.running_campaigns",
                        () => CampaignOperation.GetRunningCampaignsAsync(_accountID, _context));

                // not in cache
                if (FormatValue.NotNull(runningCampaigns))
                {
                    // update campaign results
                    int numCampaigns = runningCampaigns.Count;
                    TraceCampaignDiagnostic(
                        _context,
                        $"GetAvailableRunningCampaigns.result_refresh.start count={numCampaigns}");

                    for (int i = 0; i < numCampaigns; i++)
                    {
                        int index = i;

                        CampaignResult campaignResult =
                            TraceCampaignStep(
                                _context,
                                $"GetAvailableRunningCampaigns.result_cache index={index}",
                                () => CampaignOperation.GetCampaignResult(runningCampaigns[index].QRCodeID, _context));

                        if (FormatValue.IsNull(campaignResult))
                        {
                            campaignResult =
                                await TraceCampaignStepAsync(
                                    _context,
                                    $"GetAvailableRunningCampaigns.result_create index={index}",
                                    () => CampaignOperation.CreateCampaignResultAsync(runningCampaigns[index].QRCodeID, _context));
                        }

                        runningCampaigns[i].Gifts = campaignResult.CollectionResult.GiftCount;
                        runningCampaigns[i].ReceivedAmount = campaignResult.CollectionResult.Amount;
                        runningCampaigns[i].Likes = campaignResult.Likes;
                        runningCampaigns[i].PercentGoal = campaignResult.PercentGoal;
                    }

                    TraceCampaignDiagnostic(
                        _context,
                        "GetAvailableRunningCampaigns.result_refresh.end");
                }

                // organization will always have a general fund - add it
                if (await TraceCampaignStepAsync(
                        _context,
                        "GetAvailableRunningCampaigns.is_organization",
                        () => IsOrganizationAsync(_accountID, _context)))
                {
                    GetCampaignInfoList getCampaignInfoList = new GetCampaignInfoList(_accountID, _context);
                    // always the first in the list 
                    CampaignInfo offering =
                        await TraceCampaignStepAsync(
                            _context,
                            "GetAvailableRunningCampaigns.offering_info",
                            () => GetCampaignInfoList.GetOfferingInfoAsync(_accountID, _context, persistMetadata: false));

                    if (FormatValue.NotNull(offering))
                    {
                        runningCampaigns.Insert(0, offering);
                    }
                }

            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"GetCampaignInfoList::GetAvailableOpenCampaigns", ex, _context);
                throw;
            }
            finally
            {
                TraceCampaignDiagnostic(
                    _context,
                    $"GetAvailableRunningCampaigns.end elapsed_ms={elapsed.ElapsedMilliseconds} count={runningCampaigns?.Count ?? 0}");
            }

            return runningCampaigns;
        }

        public async Task<List<CampaignInfo>> GetOpenCampaignsAsync(string organizationID)
        {
            List<CampaignInfo> openCampaigns = null;
            try
            {
                // expire campaigns
                openCampaigns = await GetAvailableRunningCampaignsAsync();
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"GetCampaignInfoList::GetOpenCampaigns", ex, _context);
                throw;
            }

            return openCampaigns;
        }

        private static T TraceCampaignStep<T>(
            ILambdaContext context,
            string step,
            Func<T> action)
        {
            var elapsed = Stopwatch.StartNew();
            TraceCampaignDiagnostic(context, $"{step}.start");

            try
            {
                return action();
            }
            finally
            {
                TraceCampaignDiagnostic(context, $"{step}.end elapsed_ms={elapsed.ElapsedMilliseconds}");
            }
        }

        private static async Task<T> TraceCampaignStepAsync<T>(
            ILambdaContext context,
            string step,
            Func<Task<T>> action)
        {
            var elapsed = Stopwatch.StartNew();
            TraceCampaignDiagnostic(context, $"{step}.start");

            try
            {
                return await action();
            }
            finally
            {
                TraceCampaignDiagnostic(context, $"{step}.end elapsed_ms={elapsed.ElapsedMilliseconds}");
            }
        }

        private static void TraceCampaignDiagnostic(ILambdaContext context, string message)
        {
            LambdaEnvironment.LogBootstrapDiagnostic(
                context,
                $"GetCampaignInfoList.{message}");
        }

        public CampaignInfo UpdateCampaignInfo(CampaignInfo campaignInfo, CampaignQRCode campaignQRCode)
        {
            CampaignInfo infoItem = campaignInfo;

            if (FormatValue.NotNull(campaignQRCode))
            {
                if (FormatValue.IsNull(infoItem))
                {
                    infoItem = new CampaignInfo();
                }

                // map qrcode to info
                infoItem.Campaign = FormatValue.NotEmptyValue(campaignQRCode.Name) ? campaignQRCode.Name : infoItem.Campaign;
                infoItem.Description = FormatValue.NotEmptyValue(campaignQRCode.Description) ? campaignQRCode.Description : infoItem.Description;
                infoItem.StartDate = FormatValue.DateDefined(campaignQRCode.StartDate) ? FormatValue.Date(campaignQRCode.StartDate) : infoItem.StartDate;
                infoItem.EndDate = FormatValue.DateDefined(campaignQRCode.EndDate) ? FormatValue.Date(campaignQRCode.EndDate) : infoItem.EndDate;
                infoItem.ImageUrl = FormatValue.NotEmptyValue(campaignQRCode.ImageUrl) ? campaignQRCode.ImageUrl : infoItem.ImageUrl;
                infoItem.VideoUrl = FormatValue.NotEmptyValue(campaignQRCode.VideoUrl) ? campaignQRCode.VideoUrl : "";
                infoItem.PosterUrl = FormatValue.NotEmptyValue(campaignQRCode.PosterUrl) ? campaignQRCode.PosterUrl : "";
                infoItem.GoalAmount = campaignQRCode.GoalAmount != 0 ? campaignQRCode.GoalAmount : infoItem.GoalAmount;
                infoItem.HasTargetTimeframe = campaignQRCode.HasTargetTimeframe != infoItem.HasTargetTimeframe ? campaignQRCode.HasTargetTimeframe : infoItem.HasTargetTimeframe;
                infoItem.HasTargetGoal = campaignQRCode.HasTargetGoal != infoItem.HasTargetGoal ? campaignQRCode.HasTargetGoal : infoItem.HasTargetGoal;
                infoItem.ShowDetails = campaignQRCode.ShowDetails != infoItem.ShowDetails ? campaignQRCode.ShowDetails : infoItem.ShowDetails;
                infoItem.ShowFullPage = campaignQRCode.ShowFullPage != infoItem.ShowFullPage ? campaignQRCode.ShowFullPage : infoItem.ShowFullPage;
                infoItem.ShowCampaign = campaignQRCode.ShowCampaign != infoItem.ShowCampaign ? campaignQRCode.ShowCampaign : infoItem.ShowCampaign;
                infoItem.SocialMediaSharing = campaignQRCode.SocialMediaSharing ? campaignQRCode.SocialMediaSharing : infoItem.SocialMediaSharing;
                infoItem.TagLine = FormatValue.NotEmptyValue(campaignQRCode.Tagline) ? campaignQRCode.Tagline : "";
                infoItem.StatusState = FormatValue.NotEmptyValue(campaignQRCode.StatusState) ? campaignQRCode.StatusState : "";
                infoItem.AllowDonorCreateTeam = campaignQRCode.AllowDonorCreateTeam != infoItem.AllowDonorCreateTeam ? campaignQRCode.AllowDonorCreateTeam : infoItem.AllowDonorCreateTeam;
                infoItem.CallToActionButtons = FormatValue.NotNull(campaignQRCode.CallToActionButtons) ? campaignQRCode.CallToActionButtons : infoItem.CallToActionButtons;

                // campaign results might have changed -- fetch from cache
                CampaignResult campaignResult = CampaignOperation.GetCampaignResult(infoItem.QRCodeID, _context);
                if (FormatValue.NotNull(campaignResult))
                {
                    infoItem.Gifts = campaignResult.CollectionResult.GiftCount;
                    infoItem.ReceivedAmount = campaignResult.CollectionResult.Amount;
                    infoItem.Likes = campaignResult.Likes;
                    infoItem.PercentGoal = campaignResult.PercentGoal;
                }
            }

            return infoItem;
        }

        // Existing callers retain metadata maintenance; platform reporting explicitly opts out.
        public static Task<CampaignInfo> ToCampaignInfoAsync(CampaignDb dbCampaign, ILambdaContext context) =>
            ToCampaignInfoAsync(dbCampaign, context, persistMetadata: true);

        public static async Task<CampaignInfo> ToCampaignInfoAsync(CampaignDb dbCampaign, ILambdaContext context, bool persistMetadata, string ownerName = null, string ownerDisplayName = null)
        {
            CampaignInfo info = null;
            if (FormatValue.NotNull(dbCampaign))
            {
                bool dashboardIndexNeedsUpdate =
                    FormatValue.EmptyValue(dbCampaign.AccountStatusKey) ||
                    dbCampaign.CreateDateEpochMs <= 0 ||
                    !string.Equals(
                        dbCampaign.AccountStatusKey,
                        CampaignDb.BuildAccountStatusKey(
                            dbCampaign.AccountID,
                            dbCampaign.StatusState),
                        StringComparison.Ordinal);

                if (persistMetadata) dbCampaign.EnsureDashboardIndexFields();

                int percentGoal = 0;
                CollectionResult collectionResult = CampaignOperation.GetCollectionResult(dbCampaign, context);
                if (FormatValue.NotNull(collectionResult))
                {
                    string giveNowUrl = "";
                    string giveNowTinyUrlShortCode = "";
                    string tinyUrlShortCode = "";
                    string runway = "";

                    if (persistMetadata && (FormatValue.EmptyValue(dbCampaign.GiveNowUrl) || FormatValue.EmptyValue(dbCampaign.GiveNowTinyUrlShortCode) 
                        || FormatValue.EmptyValue(dbCampaign.TinyUrlShortCode) || FormatValue.EmptyValue(dbCampaign.Runway)))
                    {
                        giveNowUrl = await QRCodeOperation.GetRedirectUrlAsync(dbCampaign.CampaignID, context);
                        giveNowTinyUrlShortCode = await QRCodeOperation.GetRedirectTinyUrlShortCodeAsync(dbCampaign.CampaignID, context);
                        tinyUrlShortCode = await CampaignOperation.CreateCampaignTinyUrlAsync(dbCampaign.AccountID, dbCampaign.CampaignID, context);
                        runway = GetAlias(context);

                        // campaign expired marked it close and don't add to open list
                        await DbCRUD<CampaignDb>.UpdateAsync(dbCampaign.CampaignID, context, put: () => new CampaignDb
                        {
                            GiveNowUrl = FormatValue.NotEmptyValue(dbCampaign.GiveNowUrl) ? dbCampaign.GiveNowUrl : giveNowUrl,
                            GiveNowTinyUrlShortCode = FormatValue.NotEmptyValue(dbCampaign.GiveNowTinyUrlShortCode) ? dbCampaign.GiveNowTinyUrlShortCode : giveNowTinyUrlShortCode,
                            TinyUrlShortCode = FormatValue.NotEmptyValue(dbCampaign.TinyUrlShortCode) ? dbCampaign.TinyUrlShortCode : tinyUrlShortCode,
                            Runway = FormatValue.NotEmptyValue(dbCampaign.Runway) ? dbCampaign.Runway : runway,
                            AccountStatusKey = dbCampaign.AccountStatusKey,
                            CreateDateEpochMs = dbCampaign.CreateDateEpochMs,
                            LastUpdate = DefaultValue.UtcNow()
                        });

                        dashboardIndexNeedsUpdate = false;
                    }
                    if (!persistMetadata && FormatValue.EmptyValue(dbCampaign.GiveNowUrl))
                        giveNowUrl = await QRCodeOperation.GetRedirectUrlAsync(dbCampaign.CampaignID, context);
                    if (!persistMetadata) runway = GetAlias(context);

                    decimal receivedAmount = collectionResult.Amount;

                    if (dbCampaign.GoalAmount > 0)
                    {
                        percentGoal = (int)Math.Round((receivedAmount / dbCampaign.GoalAmount) * 100);
                    }

                    string slug = dbCampaign.Slug;
                    string code = dbCampaign.Code;

                    if (persistMetadata && FormatValue.EmptyValue(dbCampaign.Slug))
                    {
                        slug = FormatValue.Slugify(dbCampaign.CampaignName);
                    }

                    if (persistMetadata && FormatValue.EmptyValue(dbCampaign.Code))
                    {
                        code = FormatValue.GetCode(PrefixType.TypeToString(PrefixType.Type.Campaign));
                    }

                    if (persistMetadata && (FormatValue.EmptyValue(dbCampaign.Slug) || FormatValue.EmptyValue(dbCampaign.Code)))
                    {
                        // campaign expired marked it close and don't add to open list
                        await DbCRUD<CampaignDb>.UpdateAsync(dbCampaign.CampaignID, context, put: () => new CampaignDb
                        {
                            Slug = slug,
                            Code = code,
                            AccountStatusKey = dbCampaign.AccountStatusKey,
                            CreateDateEpochMs = dbCampaign.CreateDateEpochMs,
                            LastUpdate = DefaultValue.UtcNow()
                        });

                        dashboardIndexNeedsUpdate = false;
                    }

                    if (persistMetadata && dashboardIndexNeedsUpdate)
                    {
                        await DbCRUD<CampaignDb>.UpdateAsync(dbCampaign.CampaignID, context, put: () => new CampaignDb
                        {
                            AccountStatusKey = dbCampaign.AccountStatusKey,
                            CreateDateEpochMs = dbCampaign.CreateDateEpochMs,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                    }

                    info = new CampaignInfo()
                    {
                        OwnerName = ownerName ?? await GetOwnerNameAsync(dbCampaign.AccountID, context),
                        OwnerDisplayName = ownerDisplayName ?? await GetOwnerDisplayNameAsync(dbCampaign.AccountID, context),
                        OwnerID = dbCampaign.AccountID,
                        Campaign = dbCampaign.CampaignName,
                        Description = dbCampaign.Description,
                        EndDate = GetFormattedDate(dbCampaign.EndDate),
                        Gifts = collectionResult.GiftCount,
                        GoalAmount = dbCampaign.GoalAmount,
                        ImageUrl = FormatValue.NotEmptyValue(dbCampaign.ImageUrl) ? dbCampaign.ImageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE,
                        VideoUrl = FormatValue.NotEmptyValue(dbCampaign.VideoUrl) ? dbCampaign.VideoUrl : "",
                        PosterUrl = FormatValue.NotEmptyValue(dbCampaign.PosterUrl) ? dbCampaign.PosterUrl : "",
                        Likes = dbCampaign.Likes,
                        QRCodeUrl = dbCampaign.QRCodeUrl,
                        ReceivedAmount = receivedAmount,
                        StartDate = GetFormattedDate(dbCampaign.StartDate),
                        CreateDate = dbCampaign.CreateDate,
                        TagLine = dbCampaign.Tagline,
                        StatusState = dbCampaign.StatusState,
                        QRCodeID = dbCampaign.CampaignID,
                        PercentGoal = percentGoal,
                        HasTargetGoal = dbCampaign.HasTargetGoal,
                        HasTargetTimeframe = dbCampaign.HasTargetTimeframe,
                        ShowDetails = dbCampaign.ShowDetails,
                        ShowFullPage = dbCampaign.ShowFullPage,
                        ShowCampaign = dbCampaign.ShowCampaign,
                        SocialMediaSharing = dbCampaign.SocialMediaSharing,
                        GiveNowUrl = FormatValue.NotEmptyValue(dbCampaign.GiveNowUrl) ? dbCampaign.GiveNowUrl : giveNowUrl,
                        GiveNowTinyUrlShortCode = FormatValue.NotEmptyValue(dbCampaign.GiveNowTinyUrlShortCode) ? dbCampaign.GiveNowTinyUrlShortCode : giveNowTinyUrlShortCode,
                        TinyUrlShortCode = FormatValue.NotEmptyValue(dbCampaign.TinyUrlShortCode) ? dbCampaign.TinyUrlShortCode : tinyUrlShortCode,
                        Runway = FormatValue.NotEmptyValue(dbCampaign.Runway) ? dbCampaign.Runway : runway,
                        AllowDonorCreateTeam = dbCampaign.AllowDonorCreateTeam,
                        CallToActionButtons = dbCampaign.CallToActionButtons,
                        Slug = slug,
                        Code = code
                    };
                }
            }

            return info;
        }

        public async Task<List<CampaignQRCode>> GetOpenCampaignQRCodesAsync(string organizationID)
        {
            List<CampaignQRCode> openCampaignQRCodes = new List<CampaignQRCode>();

            try
            {
                List<CampaignInfo> openCampaigns = await GetOpenCampaignsAsync(organizationID);

                foreach (CampaignInfo campaign in openCampaigns)
                {
                    CampaignQRCode campaignQRCode = CampaignOperation.ToCampaignQRCode(campaign);
                    if (FormatValue.NotNull(campaignQRCode))
                    {
                        openCampaignQRCodes.Add(campaignQRCode);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"DonationService::GetOpenCampaignQRCodes", ex, _context);
                throw;
            }

            return openCampaignQRCodes;
        }

        public async Task<List<CampaignQRCode>> GetEditableCampaignQRCodesAsync(string organizationID, string statusState)
        {
            // Editable campaigns = no "General Fund" -- remove it.  
            List<CampaignQRCode> openCampaignQRCodes = new List<CampaignQRCode>();

            try
            {
                if (FormatValue.NotEmptyValue(statusState))
                {
                    if (StatusStateType.StringToStatus(statusState) == StatusStateType.Type.Open)
                    {
                        List<CampaignInfo> openCampaigns = await GetOpenCampaignsAsync(organizationID);
                        foreach (CampaignInfo campaign in openCampaigns)
                        {
                            CampaignQRCode campaignQRCode = CampaignOperation.ToCampaignQRCode(campaign);
                            if (FormatValue.NotNull(campaignQRCode))
                            {
                                if (FormatValue.NotEqual(campaignQRCode.Name, GENERAL_FUND))
                                {
                                    openCampaignQRCodes.Add(campaignQRCode);
                                }
                            }
                        }
                    }
                }
                else
                {
                    List<CampaignInfo> openCampaigns = await GetAvailableRunningCampaignsAsync();
                    foreach (CampaignInfo campaign in openCampaigns)
                    {
                        CampaignQRCode campaignQRCode = CampaignOperation.ToCampaignQRCode(campaign);
                        if (FormatValue.NotNull(campaignQRCode))
                        {
                            if (FormatValue.NotEqual(campaignQRCode.Name, GENERAL_FUND))
                            {
                                openCampaignQRCodes.Add(campaignQRCode);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"DonationService::GetEditableCampaignQRCodes", ex, _context);
                throw;
            }

            return openCampaignQRCodes;
        }
    }
}
