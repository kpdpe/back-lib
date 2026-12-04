using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using EventType = ScanPay.DataModel.Model.EventType;

namespace ScanPay.QRCode.Model
{
    public class CampaignOperation : BaseLambdaClass
    {
        private const int RecentRunningCampaignLimit = 25;
        private const string AccountStatusCreateDateIndexName =
            "AccountStatusKey-CreateDateEpochMs-index";
        private static readonly StatusStateType.Type[] DashboardOpenCampaignStatuses =
        {
            StatusStateType.Type.Running,
            StatusStateType.Type.Open,
            StatusStateType.Type.Active,
            StatusStateType.Type.Created
        };

        // invokes lambda funcstion
        public static async Task<CreateCampaignQRCodeResponse> InvokeCreateCampaignAsync(CreateCampaignQRCodeRequest request, ILambdaContext context)
        {
            return await LambdaInvoker.InvokeAsync<CreateCampaignQRCodeRequest,CreateCampaignQRCodeResponse>(
                    functionName: LambdaFunction.CreateCampaign,
                    request: request,
                    alias: GetFullAlias(context),
                    timeout: TimeSpan.FromSeconds(120));
        }

        public static async Task InvokeUpdateCampaignAsync(UpdateCampaignQRCodeRequest request, ILambdaContext context)
        {
            await LambdaInvoker.InvokeAsync<UpdateCampaignQRCodeRequest>(
                functionName: LambdaFunction.UpdateCampaign,
                request: request,
                alias: GetFullAlias(context),
                timeout: TimeSpan.FromSeconds(120));
        }

        public static async Task InvokeUpdateIntakeSettingsAsync(UpdateIntakeSettingsRequest request, ILambdaContext context)
        {
            await LambdaInvoker.InvokeAsync<UpdateIntakeSettingsRequest>(
                functionName: LambdaFunction.UpdateIntakeSettings,
                request: request,
                alias: GetFullAlias(context));
        }

        public static async Task<string> GetCampaignNameAsync(string campaignID, ILambdaContext context, TimeSpan? timeout = null)
        {
            string camapaignName = "";

            if (FormatValue.NotEmptyValue(campaignID))
            {
                CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(campaignID, context);
                if (FormatValue.NotNull(dbCampaign))
                {
                    camapaignName = dbCampaign.CampaignName;
                }
                else
                {
                    OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(campaignID, context);
                    if (FormatValue.NotNull(dbOffering))
                    {
                        camapaignName = "General Fund";
                    }
                }
            }

            return camapaignName;
        }

        public static bool IsCampagnCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.StartsWith(PrefixType.TypeToString(PrefixType.Type.Campaign), StringComparison.OrdinalIgnoreCase);
        }

        public static async Task<string> ConvertToCampaignGuidAsync(string accountID, string campaignID, ILambdaContext context)
        {
            string campaignGuid = "";

            if (FormatValue.NotEmptyValue(campaignID))
            {
                bool isGuid = FormatValue.IsGuid(campaignID);
                if (isGuid) 
                {
                    return campaignID;
                }

                List<CampaignInfo> campaigns = await  GetCampaignsAsync(accountID, context);
                if (FormatValue.NotNull(campaigns) && campaigns.Count>0)
                {
                    if(IsCampagnCode(campaignID))
                    {
                        CampaignInfo campaign = campaigns.Find(item => FormatValue.IsEqual(item.Code, campaignID));
                        if (FormatValue.NotNull(campaign))
                        {
                            campaignGuid = campaign.QRCodeID;
                        }
                    }
                    else if(FormatValue.IsSlug(campaignID))
                    {
                        CampaignInfo campaign = campaigns.Find(item => FormatValue.IsEqual(item.Slug, campaignID));
                        if (FormatValue.NotNull(campaign))
                        {
                            campaignGuid = campaign.QRCodeID;
                        }
                    }
                }
            }

            return campaignGuid;
        }

        public static async Task<string> GetOrganizationAccountIDAsync(string campaignID, ILambdaContext context)
        {
            string organizationAccountID = "";

            if (FormatValue.NotEmptyValue(campaignID))
            {
                CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(campaignID, context);
                if (FormatValue.NotNull(dbCampaign))
                {
                    organizationAccountID = dbCampaign.AccountID;
                }
                else
                {
                    OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(campaignID, context);
                    if (FormatValue.NotNull(dbOffering))
                    {
                        organizationAccountID = dbOffering.AccountID;
                    }
                }
            }

            return organizationAccountID;
        }


        public static async Task<List<CampaignInfo>> GetOpenCampaignsAsync(string accountID, ILambdaContext context)
        {
            GetCampaignInfoList campaignInfoList = new GetCampaignInfoList(accountID, context);

            List<CampaignInfo> campaigns = await campaignInfoList.GetOpenCampaignsAsync(accountID);

            return campaigns;
        }

        public static async Task<long> GetCampaignsCountAsync(string accountID, ILambdaContext context)
        {
            long count = 0;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    List<CampaignInfo> campaigns = await GetCampaignsAsync(accountID, context);
                    count = campaigns.Count;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignsCount", ex, context);
                throw;
            }

            return count;
        }

        public static async Task<long> GetCampaignReferenceCountAsync(string campaignID, ILambdaContext context)
        {
            long count = 0;
            if (FormatValue.NotEmptyValue(campaignID))
            {
                CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(campaignID, context);
                if (FormatValue.NotNull(dbCampaign))
                {
                    count = dbCampaign.ReferenceCount;
                }
            }

            return count;
        }

        public static async Task AddCampaignReferenceAsync(string campaignID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(campaignID))
            {
                CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(campaignID, context);
                if (FormatValue.NotNull(dbCampaign))
                {
                    await DbCRUD<CampaignDb>.UpdateAsync(campaignID, context, put: () =>
                        new CampaignDb
                        {
                            ReferenceCount = dbCampaign.ReferenceCount + 1,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }
        }

        public static async Task DecrementCampaignReferenceAsync(string campaignID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(campaignID))
            {
                CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(campaignID, context);
                if (FormatValue.NotNull(dbCampaign))
                {
                    await DbCRUD<CampaignDb>.UpdateAsync(campaignID, context, put: () =>
                        new CampaignDb
                        {
                            ReferenceCount = dbCampaign.ReferenceCount - 1,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }
        }

        public static async Task<bool> CampaignExistsAsync(string organizationID, string campaignName, ILambdaContext context)
        {
            List<CampaignInfo> campaigns = await GetCampaignsAsync(organizationID, context);
            CampaignInfo campaign = campaigns.Find(item => FormatValue.IsEqual(item.Campaign, campaignName));
            return FormatValue.NotNull(campaign);
        }

        public static async Task<CampaignInfo> CampaignInfoFromDbAsync(CampaignDb dbCampaign, ILambdaContext context)
        {
            return await GetCampaignInfoList.ToCampaignInfoAsync(dbCampaign, context);
        }

        public static async Task<List<CampaignInfo>> GetCampaignsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<CampaignInfo> campaigns = null;
            var elapsed = Stopwatch.StartNew();
            TraceCampaignOperationDiagnostic(
                context,
                $"GetCampaignsAsync.start use_cache={useCache}");

            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        TraceCampaignOperationDiagnostic(
                            context,
                            "GetCampaignsAsync.cache_get.start");

                        campaigns = MemcachedStore.Get<List<CampaignInfo>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_INFO_LIST_FORMAT_KEY, organizationID), context);

                        // Refresh list snapshots written before creation dates were included.
                        if (campaigns != null && campaigns.Exists(campaign => !campaign.CreateDate.HasValue))
                            campaigns = null;

                        TraceCampaignOperationDiagnostic(
                            context,
                            $"GetCampaignsAsync.cache_get.end hit={FormatValue.NotNull(campaigns)} count={campaigns?.Count ?? 0}");
                    }

                    if (FormatValue.IsNull(campaigns))
                    {
                        campaigns = new List<CampaignInfo>();
                        TraceCampaignOperationDiagnostic(
                            context,
                            "GetCampaignsAsync.query.start");

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Campaign",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<CampaignDb> campaignDbs = DbCRUD<CampaignDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(campaignDbs))
                        {
                            int index = 0;
                            await foreach (CampaignDb campaignDb in campaignDbs)
                            {
                                int currentIndex = index++;
                                CampaignInfo campaignInfo =
                                    await TraceCampaignOperationStepAsync(
                                        context,
                                        $"GetCampaignsAsync.to_info index={currentIndex}",
                                        () => CampaignInfoFromDbAsync(campaignDb, context));

                                campaigns.Add(campaignInfo);
                            }

                            TraceCampaignOperationDiagnostic(
                                context,
                                $"GetCampaignsAsync.query.end count={campaigns.Count}");

                            if (useCache)
                            {
                                if (FormatValue.NotNull(campaigns))
                                {
                                    if (campaigns.Count > 0)
                                    {
                                        TraceCampaignOperationDiagnostic(
                                            context,
                                            $"GetCampaignsAsync.cache_store.start count={campaigns.Count}");

                                        MemcachedStore.AddOrUpdate<List<CampaignInfo>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.CAMPAIGN_INFO_LIST_FORMAT_KEY, organizationID), campaigns, context);

                                        TraceCampaignOperationDiagnostic(
                                            context,
                                            "GetCampaignsAsync.cache_store.end");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignsAsync", ex, context);
                throw;
            }
            finally
            {
                TraceCampaignOperationDiagnostic(
                    context,
                    $"GetCampaignsAsync.end elapsed_ms={elapsed.ElapsedMilliseconds} count={campaigns?.Count ?? 0}");
            }

            return campaigns;
        }

        // within an org
        public static async Task<List<CampaignInfo>> GetCampaignsByStatusAsync(string organizationID, string statusState, ILambdaContext context, bool useCache = true)
        {
            List<CampaignInfo> statusCampaigns = new List<CampaignInfo>();
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    List<CampaignInfo> campaigns = await GetCampaignsAsync(organizationID, context, useCache);
                    if (FormatValue.EmptyValue(statusState))
                    {
                        if (FormatValue.NotNull(campaigns))
                        {
                            statusCampaigns = campaigns;
                        }
                    }
                    else
                    {
                        if (FormatValue.NotNull(campaigns))
                        {
                            foreach (CampaignInfo campaign in campaigns)
                            {
                                if (FormatValue.IsEqual(campaign.StatusState, statusState))
                                {
                                    statusCampaigns.Add(campaign);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignsByStatusAsync", ex, context);
                throw;
            }

            return statusCampaigns;
        }

        public static Task<CampaignInfo> GetCampaignAsync(string organizationID, string campaignID, ILambdaContext context, bool useCache = true)
        {
            if (string.IsNullOrWhiteSpace(organizationID))
                return Task.FromResult<CampaignInfo>(null);

            return ReadSelectedCampaignAsync(organizationID, campaignID, context);
        }

        public static Task<CampaignInfo> GetCampaignByIDAsync(string campaignID, ILambdaContext context, bool useCache = true)
        {
            return ReadSelectedCampaignAsync(null, campaignID, context);
        }

        private static Task<CampaignInfo> ReadSelectedCampaignAsync(string organizationID, string campaignID, ILambdaContext context)
        {
            // Keep useCache on the public signatures for existing callers. Single-record reads
            // deliberately bypass the organization-wide list cache and its bulk hydration.
            return SelectedCampaignLookup.ReadAsync(
                organizationID,
                campaignID,
                id => DbCRUD<CampaignDb>.ReadAsync(id, context),
                id => DbCRUD<OfferingDb>.ReadAsync(id, context),
                campaign => GetCampaignInfoList.ToCampaignInfoAsync(campaign, context),
                owner => GetCampaignInfoList.GetOfferingInfoAsync(owner, context));
        }

        public static async Task RefreshCampaignCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<CampaignInfo> campaigns = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    campaigns = MemcachedStore.Get<List<CampaignInfo>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_INFO_LIST_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.NotNull(campaigns) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    campaigns = await GetCampaignsAsync(organizationID, context, false);

                    if (campaigns.Count > 0)
                    {
                        MemcachedStore.AddOrUpdate<List<CampaignInfo>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.CAMPAIGN_INFO_LIST_FORMAT_KEY, organizationID), campaigns, context);
                    }
                }
            }
        }


        public static async Task RemoveCampaignAsync(string organizationID, string campaignID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(campaignID, context);
                    if (FormatValue.NotNull(dbCampaign))
                    {
                        List<TransactionAmount> campaignDonations = await DataOperation.GetTransactionDataAsync(campaignID, context);
                        if (campaignDonations.Count > 0)
                        {
                            throw ResponseStatusFactory.Conflict($"Can not delete a campaign that has donations!");                            
                        }
                        else
                        {
                            // delete campaign - no associated donations
                            await DbCRUD<CampaignDb>.DeleteAsync(campaignID, context);
                            await RemoveIntakeSettingsAsync(campaignID, context);
                        }

                        await RefreshCampaignCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::RemoveCampaign", ex, context);
                throw;
            }
        }

        public static CampaignResult GetCampaignResult(string campaignID, ILambdaContext context)
        {
            CampaignResult result = null;

            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    result = MemcachedStore.Get<CampaignResult>(
                        MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_RESULT_FORMAT_KEY, campaignID), context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignResult", ex, context);
                throw;
            }

            return result;
        }

        public static async Task<CampaignResult> CreateCampaignResultAsync(string campaignID, ILambdaContext context)
        {
            CampaignResult campaignResult = new CampaignResult();
            var elapsed = Stopwatch.StartNew();
            TraceCampaignOperationDiagnostic(
                context,
                "CreateCampaignResultAsync.start");

            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {

                    CampaignDb dbCampaign =
                        await TraceCampaignOperationStepAsync(
                            context,
                            "CreateCampaignResultAsync.campaign.read",
                            () => DbCRUD<CampaignDb>.ReadAsync(campaignID, context));

                    if (FormatValue.NotNull(dbCampaign))
                    {
                        // camapign
                        CollectionResult collectionResult =
                            TraceCampaignOperationStep(
                                context,
                                "CreateCampaignResultAsync.campaign.collection",
                                () => CampaignOperation.GetCollectionResult(dbCampaign, context));

                        if (FormatValue.NotNull(collectionResult))
                        {
                            campaignResult.CollectionResult = collectionResult;
                            if (dbCampaign.GoalAmount > 0)
                            {
                                campaignResult.PercentGoal = dbCampaign.GoalAmount > 0 ? (int)Math.Round((collectionResult.Amount / dbCampaign.GoalAmount) * 100) : 0;
                            }

                            TraceCampaignOperationStep(
                                context,
                                "CreateCampaignResultAsync.campaign.cache_update",
                                () =>
                                {
                                    UpdateCampaignResultCache(campaignID, campaignResult, context);
                                    return true;
                                });
                        }

                    }
                    else
                    {
                        // offering - general fund
                        OfferingDb dbOffering =
                            await TraceCampaignOperationStepAsync(
                                context,
                                "CreateCampaignResultAsync.offering.read",
                                () => DbCRUD<OfferingDb>.ReadAsync(campaignID, context));

                        if (FormatValue.NotNull(dbOffering))
                        {
                            CollectionResult collectionResult =
                                TraceCampaignOperationStep(
                                    context,
                                    "CreateCampaignResultAsync.offering.collection",
                                    () => CampaignOperation.GetCollectionResult(dbOffering, context));

                            if (FormatValue.NotNull(collectionResult))
                            {
                                campaignResult.CollectionResult = collectionResult;
                                TraceCampaignOperationStep(
                                    context,
                                    "CreateCampaignResultAsync.offering.cache_update",
                                    () =>
                                    {
                                        UpdateCampaignResultCache(campaignID, campaignResult, context);
                                        return true;
                                    });
                            }
                        }
                    }
                }                
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::CreateCampaignResultAsync", ex, context);
                throw;
            }
            finally
            {
                TraceCampaignOperationDiagnostic(
                    context,
                    $"CreateCampaignResultAsync.end elapsed_ms={elapsed.ElapsedMilliseconds}");
            }

            return campaignResult;
        }

        public static void RemoveCampaignResult(string campaignID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    CampaignResult cachedResult = MemcachedStore.Get<CampaignResult>(
                        MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_RESULT_FORMAT_KEY, campaignID), context);

                    if (FormatValue.NotNull(cachedResult))
                    {
                        // update
                        MemcachedStore.Delete(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_RESULT_FORMAT_KEY, campaignID), context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignResult", ex, context);
                throw;
            }
        }

        public static void UpdateCampaignResultCache(string campaignID, CampaignResult campaignResult, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    CampaignResult cachedResult = MemcachedStore.Get<CampaignResult>(
                        MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_RESULT_FORMAT_KEY, campaignID), context);

                    if (FormatValue.IsNull(cachedResult))
                    {
                        // add 
                        MemcachedStore.AddOrUpdate<CampaignResult>(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_RESULT_FORMAT_KEY, campaignID), campaignResult, context);
                    }
                    else
                    {
                        // update
                        MemcachedStore.AddOrUpdate<CampaignResult>(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_RESULT_FORMAT_KEY, campaignID), campaignResult, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignResult", ex, context);
                throw;
            }
        }

        public static async Task<List<CampaignInfo>> GetRunningCampaignsAsync(string organizationID, ILambdaContext context)
        {
            List<CampaignInfo> runningCampaigns = new List<CampaignInfo>();
            var elapsed = Stopwatch.StartNew();
            TraceCampaignOperationDiagnostic(
                context,
                "GetRunningCampaignsAsync.start");

            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    runningCampaigns =
                        await GetRecentRunningCampaignsFromDashboardIndexAsync(
                            organizationID,
                            context,
                            RecentRunningCampaignLimit);
                }

#if false
                await CheckPosterRefreshAsync(runningCampaigns, context);
#endif
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetRunningCampaignsAsync", ex, context);
                throw;
            }
            finally
            {
                TraceCampaignOperationDiagnostic(
                    context,
                    $"GetRunningCampaignsAsync.end elapsed_ms={elapsed.ElapsedMilliseconds} count={runningCampaigns.Count}");
            }

            return runningCampaigns;
        }

        private static async Task<List<CampaignInfo>> GetRecentRunningCampaignsFromDashboardIndexAsync(
            string organizationID,
            ILambdaContext context,
            int limit)
        {
            try
            {
                List<CampaignInfo> indexedCampaigns =
                    await QueryRecentRunningCampaignsAsync(
                    organizationID,
                    context,
                    limit);

                if (indexedCampaigns.Count >= limit)
                {
                    return indexedCampaigns;
                }

                List<CampaignInfo> fallbackCampaigns =
                    await QueryRecentRunningCampaignsFallbackAsync(
                        organizationID,
                        context,
                        limit);

                return fallbackCampaigns.Count > indexedCampaigns.Count
                    ? fallbackCampaigns
                    : indexedCampaigns;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                TraceCampaignOperationDiagnostic(
                    context,
                    $"GetRunningCampaignsAsync.dashboard_index.unavailable error={ex.GetType().Name}");

                return await QueryRecentRunningCampaignsFallbackAsync(
                    organizationID,
                    context,
                    limit);
            }
        }

        private static async Task<List<CampaignInfo>> QueryRecentRunningCampaignsAsync(
            string organizationID,
            ILambdaContext context,
            int limit)
        {
            List<CampaignDb> campaignDbs = new List<CampaignDb>();

            TraceCampaignOperationDiagnostic(
                context,
                $"GetRunningCampaignsAsync.dashboard_index.query.start limit={limit}");

            foreach (StatusStateType.Type status in DashboardOpenCampaignStatuses)
            {
                string statusState = StatusStateType.StatusToString(status);
                var attrValues = new Dictionary<string, AttributeValue>
                {
                    {
                        ":v_AccountStatusKey",
                        new AttributeValue(
                            CampaignDb.BuildAccountStatusKey(
                                organizationID,
                                statusState))
                    }
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Campaign",
                    IndexName = AccountStatusCreateDateIndexName,
                    KeyConditionExpression = "AccountStatusKey = :v_AccountStatusKey",
                    ExpressionAttributeValues = attrValues,
                    ScanIndexForward = false,
                    Limit = limit
                };

                IAsyncEnumerable<CampaignDb> queryResults =
                    DbCRUD<CampaignDb>.QueryAsync(
                        request,
                        context);

                if (FormatValue.NotNull(queryResults))
                {
                    await foreach (CampaignDb campaignDb in queryResults)
                    {
                        if (IsDashboardCampaignForOrganization(campaignDb, organizationID)) campaignDbs.Add(campaignDb);
                    }
                }
            }

            List<CampaignInfo> runningCampaigns =
                await ToRecentOpenCampaignInfosAsync(
                    campaignDbs,
                    context,
                    limit,
                    "dashboard_index");

            TraceCampaignOperationDiagnostic(
                context,
                $"GetRunningCampaignsAsync.dashboard_index.query.end count={runningCampaigns.Count}");

            return runningCampaigns;
        }

        private static async Task<List<CampaignInfo>> QueryRecentRunningCampaignsFallbackAsync(
            string organizationID,
            ILambdaContext context,
            int limit)
        {
            List<CampaignInfo> runningCampaigns = new List<CampaignInfo>();
            List<CampaignDb> campaignDbs = new List<CampaignDb>();

            var attrValues = new Dictionary<string, AttributeValue>
            {
                { ":v_AccountID", new AttributeValue(organizationID) }
            };

            QueryRequest request = new QueryRequest()
            {
                TableName = "Campaign",
                IndexName = "AccountID-index",
                KeyConditionExpression = "AccountID = :v_AccountID",
                ExpressionAttributeValues = attrValues
            };

            TraceCampaignOperationDiagnostic(
                context,
                $"GetRunningCampaignsAsync.fallback.query.start limit={limit}");

            IAsyncEnumerable<CampaignDb> queryResults =
                DbCRUD<CampaignDb>.QueryAsync(
                    request,
                    context);

            if (FormatValue.NotNull(queryResults))
            {
                await foreach (CampaignDb campaignDb in queryResults)
                {
                    if (IsDashboardCampaignForOrganization(campaignDb, organizationID)) campaignDbs.Add(campaignDb);
                }
            }

            TraceCampaignOperationDiagnostic(
                context,
                $"GetRunningCampaignsAsync.fallback.query.end raw_count={campaignDbs.Count}");

            runningCampaigns =
                await ToRecentOpenCampaignInfosAsync(
                    campaignDbs,
                    context,
                    limit,
                    "fallback");

            TraceCampaignOperationDiagnostic(
                context,
                $"GetRunningCampaignsAsync.fallback.end count={runningCampaigns.Count}");

            return runningCampaigns;
        }

        private static async Task<List<CampaignInfo>> ToRecentOpenCampaignInfosAsync(
            IEnumerable<CampaignDb> campaignDbs,
            ILambdaContext context,
            int limit,
            string traceSource)
        {
            List<CampaignInfo> campaignInfos = new List<CampaignInfo>();
            IEnumerable<CampaignDb> recentCampaigns =
                campaignDbs
                    .Where(IsDashboardOpenCampaign)
                    .OrderByDescending(GetCampaignSortDate)
                    .Take(limit);

            // Resolve each owner once per request, rather than four or more
            // DynamoDB reads for every campaign belonging to the same owner.
            var owners = new Dictionary<string, (string Name, string DisplayName)>();
            var records = recentCampaigns.ToList();
            foreach (string owner in records.Select(c => c.AccountID).Distinct())
            {
                string name = await GetCampaignInfoList.GetOwnerNameAsync(owner, context);
                string displayName = await GetCampaignInfoList.GetOwnerDisplayNameAsync(owner, context);
                owners[owner] = (name, displayName);
            }

            var results = await DashboardReadBatch.MapAsync(records, 4, async (campaignDb, index) =>
            {
                var owner = owners[campaignDb.AccountID];
                return await TraceCampaignOperationStepAsync(
                    context,
                    $"GetRunningCampaignsAsync.{traceSource}.to_info index={index} campaign={campaignDb.CampaignID}",
                    () => GetCampaignInfoList.ToCampaignInfoAsync(campaignDb, context,
                        persistMetadata: false, ownerName: owner.Name, ownerDisplayName: owner.DisplayName));
            });
            campaignInfos.AddRange(results.Where(info => info != null));

            return campaignInfos;
        }

        // Index entries can outlive or misrepresent their owning record. Verify the
        // record identity before exposing it as a selectable campaign.
        public static bool IsDashboardCampaignForOrganization(CampaignDb campaign, string organizationID)
        {
            return campaign != null &&
                !string.IsNullOrWhiteSpace(organizationID) &&
                string.Equals(campaign.AccountID, organizationID, StringComparison.Ordinal) &&
                !string.IsNullOrWhiteSpace(campaign.CampaignID) &&
                !string.Equals(campaign.CampaignID, typeof(CampaignDb).FullName, StringComparison.Ordinal);
        }
        private static bool IsDashboardOpenCampaign(CampaignDb campaign)
        {
            if (campaign == null)
            {
                return false;
            }

            if (FormatValue.DateDefined(campaign.EndDate) &&
                campaign.EndDate.Value.Date < DefaultValue.UtcNow().Date)
            {
                return false;
            }

            StatusStateType.Type status = StatusStateType.StringToStatus(campaign.StatusState);
            return DashboardOpenCampaignStatuses.Contains(status);
        }

        private static DateTime GetCampaignSortDate(CampaignDb campaign)
        {
            if (campaign == null)
            {
                return DateTime.MinValue;
            }

            if (FormatValue.DateDefined(campaign.StartDate))
            {
                return campaign.StartDate.Value;
            }

            return campaign.CreateDate;
        }

        public static CollectionResult GetCollectionResult(CampaignDb dbCampaign, ILambdaContext context)
        {
            CollectionResult collectionResult = new CollectionResult();
            if (FormatValue.NotNull(dbCampaign))
            {
                // exist - assign and return 
                collectionResult.GiftCount = dbCampaign.CollectedCount;
                collectionResult.Amount = dbCampaign.AmountCollected;
            }

            return collectionResult;
        }

        public static CollectionResult GetCollectionResult(OfferingDb dbOffering, ILambdaContext context)
        {
            CollectionResult collectionResult = new CollectionResult();
            if (FormatValue.NotNull(dbOffering))
            {
                // exist - assign and return 
                collectionResult.GiftCount = dbOffering.CollectedCount;
                collectionResult.Amount = dbOffering.AmountCollected;
            }

            return collectionResult;
        }

        public static async Task UpdateCollectionResultAsync(OfferingDb dbOffering, CollectionResult collectionResult, ILambdaContext context)
        {
            if (FormatValue.NotNull(dbOffering))
            {
                if (FormatValue.NotNull(collectionResult))
                {
                    if (FormatValue.NotNull(dbOffering))
                    {
                        // update database
                        await DbCRUD<OfferingDb>.UpdateAsync(dbOffering.OfferingID, context, put: () => new OfferingDb
                        {
                            CollectedCount = collectionResult.GiftCount,
                            AmountCollected = collectionResult.Amount,
                            LastUpdate = DefaultValue.UtcNow()
                        });

                        // refresh cache
                        CampaignResult campaignResult = new CampaignResult()
                        {
                            CollectionResult = collectionResult
                        };

                        UpdateCampaignResultCache(dbOffering.OfferingID, campaignResult, context);
                    }
                }
            }
        }

        public static async Task UpdateCollectionResultAsync(CampaignDb dbCampaign, CollectionResult collectionResult, ILambdaContext context)
        {
            if (FormatValue.NotNull(collectionResult))
            {
                if (FormatValue.NotNull(dbCampaign))
                {

                    // update database
                    await DbCRUD<CampaignDb>.UpdateAsync(dbCampaign.CampaignID, context, put: () => new CampaignDb
                    {
                        CollectedCount = collectionResult.GiftCount,
                        AmountCollected = collectionResult.Amount,
                        LastUpdate = DefaultValue.UtcNow()
                    });

                    // refresh cache
                    CampaignResult campaignResult = new CampaignResult()
                    {
                        CollectionResult = collectionResult,
                        PercentGoal = dbCampaign.GoalAmount > 0 ? (int)Math.Round((collectionResult.Amount / dbCampaign.GoalAmount) * 100) : 0
                    };

                    UpdateCampaignResultCache(dbCampaign.CampaignID, campaignResult, context);
                }
            }
        }

        public static async Task SuspendCampaignsAsync(string accountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // get all stores 
                    List<CampaignInfo> campaigns = await GetCampaignsAsync(accountID, context);
                    foreach (CampaignInfo campaign in campaigns)
                    {
                        if ((StatusStateType.StringToStatus(campaign.StatusState) == StatusStateType.Type.Open) ||
                            (StatusStateType.StringToStatus(campaign.StatusState) == StatusStateType.Type.Running))
                        {
                            await DbCRUD<CampaignDb>.UpdateAsync(campaign.QRCodeID, context, put: () =>
                              new CampaignDb
                              {
                                  StatusState = StatusStateType.StatusToString(StatusStateType.Type.Suspended),
                                  AccountStatusKey =
                                      CampaignDb.BuildAccountStatusKey(
                                          campaign.OwnerID,
                                          StatusStateType.StatusToString(StatusStateType.Type.Suspended)),
                                  LastUpdate = DefaultValue.UtcNow()
                              });
                        }
                    }

                    await RefreshCampaignCacheAsync(accountID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampiagnAPI::SuspendStores", ex, context);
                throw;
            }
        }

        public static async Task UnsuspendCampaignsAsync(string accountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // get all stores 
                    List<CampaignInfo> campaigns = await GetCampaignsAsync(accountID, context);
                    foreach (CampaignInfo campaign in campaigns)
                    {
                        if (StatusStateType.StringToStatus(campaign.StatusState) == StatusStateType.Type.Suspended)
                        {
                            await DbCRUD<CampaignDb>.UpdateAsync(campaign.QRCodeID, context, put: () =>
                              new CampaignDb
                              {
                                  StatusState = StatusStateType.StatusToString(StatusStateType.Type.Running),
                                  AccountStatusKey =
                                      CampaignDb.BuildAccountStatusKey(
                                          campaign.OwnerID,
                                          StatusStateType.StatusToString(StatusStateType.Type.Running)),
                                  LastUpdate = DefaultValue.UtcNow()
                              });
                        }
                    }

                    await RefreshCampaignCacheAsync(accountID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignAPI::UnsuspendCampaigns", ex, context);
                throw;
            }
        }

        public static async Task<IntakeSettings> IntakeSettingsFromDbAsync(IntakeSettingsDb dbIntakeSettings, ILambdaContext context)
        {
            IntakeSettings settings = null;
            if (FormatValue.NotNull(dbIntakeSettings))
            {
                string organizationID = dbIntakeSettings.OrganizationID;
                if (FormatValue.EmptyValue(organizationID))
                {
                    organizationID = await GetOrganizationAccountIDAsync(dbIntakeSettings.IntakeSettingsID, context);
                    await DbCRUD<IntakeSettingsDb>.UpdateAsync(dbIntakeSettings.IntakeSettingsID, context, put: () =>
                      new IntakeSettingsDb
                      {
                          OrganizationID = organizationID,
                          LastUpdate = DefaultValue.UtcNow()
                      });
                }

                settings = new IntakeSettings()
                {
                    Optimization = dbIntakeSettings.Optimization,
                    AllowCurrencies = dbIntakeSettings.AllowCurrencies,
                    AllowCustomDonation = dbIntakeSettings.AllowCustomDonation,
                    ButtonColor = dbIntakeSettings.ButtonColor,
                    ButtonLabel = dbIntakeSettings.ButtonLabel,
                    ButtonTextColor = dbIntakeSettings.ButtonTextColor,
                    CallToAction = dbIntakeSettings.CallToAction,
                    DisplayCurrencyCode = dbIntakeSettings.DisplayCurrencyCode,
                    DisplayImage = dbIntakeSettings.DisplayImage,
                    UseOrganizationBranding = dbIntakeSettings.UseOrganizationBranding,
                                PrimaryColor = dbIntakeSettings.PrimaryColor,
                    BackgroundColor = dbIntakeSettings.BackgroundColor,
                    MinimumDonationAmount = dbIntakeSettings.MinimumDonationAmount,
                    PayerCoverFee = dbIntakeSettings.PayerCoverFee,
                    PredefinedAmounts = dbIntakeSettings.PredefinedAmounts,
                    RecommededFrequency = dbIntakeSettings.RecommededFrequency,
                    RecurringFrequencies = dbIntakeSettings.RecurringFrequencies,
                    AllowSwiftPayments = dbIntakeSettings.AllowSwiftPayments,
                    AdditionalInformation = dbIntakeSettings.AdditionalInformation,
                    AllowTrackingCode = dbIntakeSettings.AllowTrackingCode,
                    DefaultFrequency = dbIntakeSettings.DefaultFrequency,
                    AllowTipping = dbIntakeSettings.AllowTipping,
                    OrganizationID = organizationID,
                    TrackingCode = dbIntakeSettings.TrackingCode,
                    DesignatedBankAccount = dbIntakeSettings.DesignatedBankAccount,
                    AllowAchPayment = dbIntakeSettings.AllowAchPayment,
                    AllowCryptoPayment = dbIntakeSettings.AllowCryptoPayment,
                    AllowVenmoPayment = dbIntakeSettings.AllowVenmoPayment,
                    AllowPayPalPayment = dbIntakeSettings.AllowPayPalPayment,
                    AllowPayPalCommercePayPalPayment = dbIntakeSettings.AllowPayPalCommercePayPalPayment,
                    AllowPayPalCommerceVenmoPayment = dbIntakeSettings.AllowPayPalCommerceVenmoPayment
                };
            }

            return settings;
        }

        public static async Task<IntakeSettings> GetIntakeSettingsAsync(string campaignID, ILambdaContext context, bool useCache = true)
        {
            IntakeSettings settings = null;
            try
            {
                string organizationID = await GetOrganizationAccountIDAsync(campaignID, context);

                if (FormatValue.NotEmptyValue(campaignID))
                {
                    if (useCache)
                    {
                        settings = MemcachedStore.Get<IntakeSettings>(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_INTAKE_SETTINGS_FORMAT_KEY, campaignID), context);
                    }

                    if (FormatValue.IsNull(settings))
                    {
                        // read and store in cache - intakesettingid=campaignid=offeringid
                        IntakeSettingsDb dbIntakeSettings = await DbCRUD<IntakeSettingsDb>.ReadAsync(campaignID, context);
                        if (FormatValue.IsNull(dbIntakeSettings))
                        {
                            // doesn't exist - create new
                            // create default and update database
                            settings = new IntakeSettings();
                            settings.IntakeSettingsID = campaignID;

                            // assign default values 
                            dbIntakeSettings = new IntakeSettingsDb()
                            {
                                IntakeSettingsID = campaignID,
                                DisplayCurrencyCode = settings.DisplayCurrencyCode ?? false,
                                AllowCurrencies = settings.AllowCurrencies,
                                AllowCustomDonation = settings.AllowCustomDonation ?? true,
                                ButtonColor = settings.ButtonColor,
                                ButtonLabel = settings.ButtonLabel,
                                ButtonTextColor = settings.ButtonTextColor,
                                CallToAction = settings.CallToAction,
                                DisplayImage = settings.DisplayImage ?? false,
                                UseOrganizationBranding = settings.UseOrganizationBranding,
                                PrimaryColor = settings.PrimaryColor,
                                BackgroundColor = settings.BackgroundColor,
                                MinimumDonationAmount = settings.MinimumDonationAmount,
                                PayerCoverFee = settings.PayerCoverFee ?? true,
                                PredefinedAmounts = settings.PredefinedAmounts,
                                RecommededFrequency = settings.RecommededFrequency,
                                RecurringFrequencies = settings.RecurringFrequencies,
                                AllowTrackingCode = settings.AllowTrackingCode ?? false,
                                DefaultFrequency = settings.DefaultFrequency,
                                AllowTipping = settings.AllowTipping ?? false,
                                OrganizationID = organizationID,
                                TrackingCode = settings.TrackingCode,
                                DesignatedBankAccount = settings.DesignatedBankAccount,
                                AllowSwiftPayments = settings.AllowSwiftPayments ?? false,
                                AllowAchPayment = settings.AllowAchPayment ?? false,
                                AllowCryptoPayment = settings.AllowCryptoPayment ?? false,
                                AllowVenmoPayment = settings.AllowVenmoPayment ?? false,
                                AllowPayPalPayment = settings.AllowPayPalPayment ?? false,
                                AllowPayPalCommercePayPalPayment = settings.AllowPayPalCommercePayPalPayment ?? false,
                                AllowPayPalCommerceVenmoPayment = settings.AllowPayPalCommerceVenmoPayment ?? false,
                                Runway = GetAlias(context)
                            };

                            // add it to the table
                            if (!await DbCRUD<IntakeSettingsDb>.TryCreateAsync(dbIntakeSettings, context))
                                settings = await IntakeSettingsFromDbAsync(
                                    await DbCRUD<IntakeSettingsDb>.ReadConsistentAsync(campaignID, context), context);

                            // add it to cache
                            MemcachedStore.AddOrUpdate<IntakeSettings>(
                                MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_INTAKE_SETTINGS_FORMAT_KEY, campaignID), settings, context);
                        }
                        else
                        {
                            // exists
                            settings = await IntakeSettingsFromDbAsync(dbIntakeSettings, context);
                        }
                    }

                    if (FormatValue.NotNull(settings))
                    {
                        // Consent is always read fresh, including when presentation settings came from cache.
                        settings.Optimization = (await DbCRUD<IntakeSettingsDb>.ReadConsistentAsync(campaignID, context))?.Optimization ?? false;
                        // set the logo url.  
                        OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                        if (FormatValue.NotNull(dbOrganization))
                        {
                            settings.OrganizationLogoUrl = dbOrganization.LogoUrl;
                        }
                    }
                }
            }

            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignsAsync", ex, context);
                throw;
            }
            return settings;
        }

        public static async Task<IntakeSettings> ResetIntakeSettingsAsync(string campaignID, ILambdaContext context, bool useCache = true)
        {
            IntakeSettings settings = null;
            try
            {
                string organizationID = await GetOrganizationAccountIDAsync(campaignID, context);

                if (FormatValue.NotEmptyValue(campaignID))
                {
                    // read and store in cache - intakesettingid=campaignid=offeringid
                    IntakeSettingsDb dbIntakeSettings = await DbCRUD<IntakeSettingsDb>.ReadAsync(campaignID, context);
                    if (FormatValue.NotNull(dbIntakeSettings))
                    {
                        // campaign exist - reset setting to default
                        settings = new IntakeSettings();
                        if (dbIntakeSettings.AdditionalInformation != null) settings.AdditionalInformation = new CampaignIntakeConfiguration();
                        settings.IntakeSettingsID = campaignID;
                        await UpdateIntakeSettingsAsync(campaignID, settings, context, false);
                    }
                    else
                    {
                        // exists
                        settings = await GetIntakeSettingsAsync(campaignID, context);
                    }                    
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::ResetIntakeSettingsAsync", ex, context);
                throw;
            }
            return settings;
        }

        // Used for a flag-only PATCH through the existing update endpoint. Never default other intake fields.
        public static async Task UpdateIntakeOptimizationAsync(string campaignID, bool optimization, ILambdaContext context)
        {
            var stored = await DbCRUD<IntakeSettingsDb>.ReadConsistentAsync(campaignID, context);
            if (stored == null)
                throw ResponseStatusFactory.BadRequest("Load intake settings before changing measurement.");
            await DbCRUD<IntakeSettingsDb>.UpdateAsync(campaignID, context,
                put: () => new IntakeSettingsDb { Optimization = optimization });
            // GetIntakeSettingsAsync overlays consent with a consistent read; stale cache cannot override it.
        }

        public static async Task UpdateIntakeSettingsAsync(string campaignID, IntakeSettings settings, ILambdaContext context, bool useCache = true)
        {
            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    IntakeSettingsDb dbSettings = await DbCRUD<IntakeSettingsDb>.ReadAsync(campaignID, context);
                    settings.AdditionalInformation = settings.AdditionalInformation == null
                        ? dbSettings?.AdditionalInformation
                        : await DataOperation.PublishCampaignIntakeAsync(campaignID, settings.AdditionalInformation, context);
                    if (FormatValue.NotNull(dbSettings))
                    {
                        string organizationID = dbSettings.OrganizationID;
                        if (FormatValue.EmptyValue(organizationID))
                        {
                            organizationID = await GetOrganizationAccountIDAsync(campaignID, context);
                        }

                        await DbCRUD<IntakeSettingsDb>.UpdateAsync(campaignID, context, put: () =>
                        new IntakeSettingsDb
                        {
                            AdditionalInformation = settings.AdditionalInformation,
                            DisplayCurrencyCode = FormatValue.NotNull(settings.DisplayCurrencyCode) ? settings.DisplayCurrencyCode.Value : dbSettings.DisplayCurrencyCode,
                            AllowCurrencies = settings.AllowCurrencies,
                            AllowCustomDonation = FormatValue.NotNull(settings.AllowCustomDonation) ? settings.AllowCustomDonation.Value : dbSettings.AllowCustomDonation,
                            ButtonColor = settings.ButtonColor,
                            ButtonLabel = settings.ButtonLabel,
                            ButtonTextColor = settings.ButtonTextColor,
                            CallToAction = settings.CallToAction,
                            DisplayImage = FormatValue.NotNull(settings.DisplayImage) ? settings.DisplayImage.Value : dbSettings.DisplayImage,
                            UseOrganizationBranding = settings.UseOrganizationBranding,
                                PrimaryColor = settings.PrimaryColor,
                            BackgroundColor = settings.BackgroundColor,
                            MinimumDonationAmount = settings.MinimumDonationAmount,
                            PayerCoverFee = FormatValue.NotNull(settings.PayerCoverFee) ? settings.PayerCoverFee.Value : dbSettings.PayerCoverFee,
                            AllowTipping = FormatValue.NotNull(settings.AllowTipping) ? settings.AllowTipping.Value : dbSettings.AllowTipping,
                            AllowSwiftPayments = FormatValue.NotNull(settings.AllowSwiftPayments) ? settings.AllowSwiftPayments.Value : dbSettings.AllowSwiftPayments,
                            AllowAchPayment = FormatValue.NotNull(settings.AllowAchPayment) ? settings.AllowAchPayment.Value : dbSettings.AllowAchPayment,
                            AllowCryptoPayment = FormatValue.NotNull(settings.AllowCryptoPayment) ? settings.AllowCryptoPayment.Value : dbSettings.AllowCryptoPayment,
                            AllowVenmoPayment = FormatValue.NotNull(settings.AllowVenmoPayment) ? settings.AllowVenmoPayment.Value : dbSettings.AllowVenmoPayment,
                            AllowPayPalPayment = FormatValue.NotNull(settings.AllowPayPalPayment) ? settings.AllowPayPalPayment.Value : dbSettings.AllowPayPalPayment,
                            AllowPayPalCommercePayPalPayment = FormatValue.NotNull(settings.AllowPayPalCommercePayPalPayment) ? settings.AllowPayPalCommercePayPalPayment.Value : dbSettings.AllowPayPalCommercePayPalPayment,
                            AllowPayPalCommerceVenmoPayment = FormatValue.NotNull(settings.AllowPayPalCommerceVenmoPayment) ? settings.AllowPayPalCommerceVenmoPayment.Value : dbSettings.AllowPayPalCommerceVenmoPayment,
                            PredefinedAmounts = settings.PredefinedAmounts,
                            RecommededFrequency = settings.RecommededFrequency,
                            RecurringFrequencies = settings.RecurringFrequencies,
                            AllowTrackingCode = FormatValue.NotNull(settings.AllowTrackingCode) ? settings.AllowTrackingCode.Value : dbSettings.AllowTrackingCode,
                            LastUpdate = DefaultValue.UtcNow(),
                            DefaultFrequency = settings.DefaultFrequency,
                            OrganizationID = organizationID,
                            TrackingCode = settings.TrackingCode,
                            DesignatedBankAccount = settings.DesignatedBankAccount
                        });

                        // Omitted/null consent never appears in the update expression, even after a concurrent save.
                        if (settings.Optimization.HasValue)
                            await DbCRUD<IntakeSettingsDb>.UpdateAsync(campaignID, context,
                                put: () => new IntakeSettingsDb { Optimization = settings.Optimization.Value });

                        // update cache with latest changes
                        MemcachedStore.AddOrUpdate<IntakeSettings>(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_INTAKE_SETTINGS_FORMAT_KEY, campaignID), settings, context);
                    }
                    else
                    {
                        string organizationID = settings.OrganizationID;

                        if (FormatValue.EmptyValue(organizationID))
                        {
                            organizationID =
                                await GetOrganizationAccountIDAsync(
                                    campaignID,
                                    context);
                        }

                        IntakeSettingsDb newSettings =
                            new IntakeSettingsDb
                            {
                                IntakeSettingsID = campaignID,
                                Optimization = settings.Optimization ?? false,
                                OrganizationID = organizationID,

                                AdditionalInformation = settings.AdditionalInformation,
                            DisplayCurrencyCode = settings.DisplayCurrencyCode ?? false,
                                AllowCurrencies = settings.AllowCurrencies?.Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                                    ?? new List<string> { "USD" },

                                AllowCustomDonation = settings.AllowCustomDonation ?? true,
                                ButtonColor = settings.ButtonColor,
                                ButtonLabel = settings.ButtonLabel,
                                ButtonTextColor = settings.ButtonTextColor,
                                CallToAction = settings.CallToAction,
                                DisplayImage = settings.DisplayImage ?? false,
                                UseOrganizationBranding = settings.UseOrganizationBranding,
                                PrimaryColor = settings.PrimaryColor,
                                BackgroundColor = settings.BackgroundColor,
                                MinimumDonationAmount = settings.MinimumDonationAmount,

                                PayerCoverFee = settings.PayerCoverFee ?? false,
                                AllowTipping = settings.AllowTipping ?? false,
                                AllowSwiftPayments = settings.AllowSwiftPayments ?? false,
                                AllowAchPayment = settings.AllowAchPayment ?? false,
                                AllowCryptoPayment = settings.AllowCryptoPayment ?? false,
                                AllowVenmoPayment = settings.AllowVenmoPayment ?? false,
                                AllowPayPalPayment = settings.AllowPayPalPayment ?? false,
                                AllowPayPalCommercePayPalPayment = settings.AllowPayPalCommercePayPalPayment ?? false,
                                AllowPayPalCommerceVenmoPayment = settings.AllowPayPalCommerceVenmoPayment ?? false,

                                PredefinedAmounts = settings.PredefinedAmounts,
                                RecommededFrequency = settings.RecommededFrequency,
                                RecurringFrequencies = settings.RecurringFrequencies,
                                AllowTrackingCode = settings.AllowTrackingCode ?? false,
                                DefaultFrequency = settings.DefaultFrequency,
                                TrackingCode = settings.TrackingCode,
                                DesignatedBankAccount = settings.DesignatedBankAccount,

                                LastUpdate = DefaultValue.UtcNow()
                            };

                        // Never replace a row created concurrently (including its consent).
                        if (!await DbCRUD<IntakeSettingsDb>.TryCreateAsync(newSettings, context))
                            throw ResponseStatusException.ResponseStatusFactory.BadRequest("Intake settings changed. Reload and retry.");

                        MemcachedStore.AddOrUpdate<IntakeSettings>(
                            MemcachedStore.GetCacheKey(
                                MemcachedStore.CAMPAIGN_INTAKE_SETTINGS_FORMAT_KEY,
                                campaignID),
                            settings,
                            context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetCampaignsAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveIntakeSettingsAsync(string campaignID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    IntakeSettingsDb dbSettings = await DbCRUD<IntakeSettingsDb>.ReadAsync(campaignID, context);
                    if (FormatValue.NotNull(dbSettings))
                    {
                        // remove from database
                        await DbCRUD<IntakeSettingsDb>.DeleteAsync(campaignID, context);

                        // remove from cache.
                        MemcachedStore.Delete(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_INTAKE_SETTINGS_FORMAT_KEY, campaignID), context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::RemoveIntakeSettingsAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateCampaignTinyUrlAsync(string organizationID, string campaignID, ILambdaContext context)
        {
            string url = FormatValue.CampaignUrl(organizationID, campaignID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Campaign), campaignID, context);
        }

        public static async Task<bool> UseDefaultBankAccountAsync(string campaignID, ILambdaContext context)
        {
            bool useDefault = true;

            IntakeSettings intakeSettings = await CampaignOperation.GetIntakeSettingsAsync(campaignID, context);
            if (FormatValue.NotNull(intakeSettings))
            {
                if (FormatValue.NotNull(intakeSettings.DesignatedBankAccount))
                {
                    if (FormatValue.NotEmptyValue(intakeSettings.OrganizationID))
                    {
                        OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(intakeSettings.OrganizationID, context);
                        if (FormatValue.NotNull(dbOrg))
                        {
                            ExternalBankAccount defaultBankAccount = dbOrg.DefaultExternalBankAccount;
                            ExternalBankAccount externalBankAccount = intakeSettings.DesignatedBankAccount;

                            if ((FormatValue.NotNull(defaultBankAccount)) && (FormatValue.NotNull(externalBankAccount)))
                            {
                                useDefault = FormatValue.IsEqual(defaultBankAccount.BankAccountID, externalBankAccount.BankAccountID);
                            }
                        }
                    }
                }
            }

            return useDefault;
        }

        public static async Task<List<CampaignInfo>> GetAllCampaignsByStatusAsync(string statusState, ILambdaContext context)
        {
            List<CampaignInfo> campaigns = new List<CampaignInfo>();

            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_StatusState", new AttributeValue(statusState));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Campaign",
                    IndexName = "StatusState-index",
                    KeyConditionExpression = "StatusState = :v_StatusState",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<CampaignDb> campaignDbs = DbCRUD<CampaignDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(campaignDbs))
                {
                    await foreach (CampaignDb campaignDb in campaignDbs)
                    {
                        campaigns.Add(await CampaignInfoFromDbAsync(campaignDb, context));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::GetAllCampaignsByStatusAsync", ex, context);
                throw;
            }

            return campaigns;
        }

        public static async Task CloseCampaignAsync(CampaignInfo campaignInfo, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(campaignInfo))
                {
                    // Check if the campaign is expired
                    DateTime currentTime = DefaultValue.UtcNow();

                    if (FormatValue.NotEmptyValue(campaignInfo.EndDate))
                    {
                        DateTime? endDate = DateTime.Parse(campaignInfo.EndDate);
                        if (FormatValue.DateDefined(endDate))
                        {
                            if (currentTime > endDate)
                            {
                                // set campaign expired
                                await DbCRUD<CampaignDb>.UpdateAsync(campaignInfo.QRCodeID, context, put: () => new CampaignDb
                                {
                                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Closed),
                                    AccountStatusKey =
                                        CampaignDb.BuildAccountStatusKey(
                                            campaignInfo.OwnerID,
                                            StatusStateType.StatusToString(StatusStateType.Type.Closed)),
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                                await NotificationOperation.TriggerCRMEventAsync(campaignInfo.OwnerID,
                                    CRMTriggerType.TypeToString(CRMTriggerType.Type.CloseCampaign), EventType.TypeToString(EventType.Type.Campaign), campaignInfo.QRCodeID, context);

                                // refresh organization campaign cache
                                await RefreshCampaignCacheAsync(campaignInfo.OwnerID, context, false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("CampaignOperation::CloseCampaignAsync", ex, context);
                throw;
            }
        }

        public static CampaignQRCode ToCampaignQRCode(CampaignInfo campaignInfo)
        {
            CampaignQRCode campaignQRCode = null;
            if (FormatValue.NotNull(campaignInfo))
            {
                campaignQRCode = new CampaignQRCode()
                {
                    CreateDate = campaignInfo.CreateDate,
                    Description = campaignInfo.Description,
                    EndDate = FormatValue.DateFromFormattedString(campaignInfo.EndDate),
                    GoalAmount = campaignInfo.GoalAmount,
                    Name = campaignInfo.Campaign,
                    AccountID = campaignInfo.OwnerID,
                    QRCodeID = campaignInfo.QRCodeID,
                    Url = campaignInfo.QRCodeUrl,
                    StartDate = FormatValue.DateFromFormattedString(campaignInfo.StartDate),
                    ImageUrl = FormatValue.NotEmptyValue(campaignInfo.ImageUrl) ? campaignInfo.ImageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE,
                    VideoUrl = FormatValue.NotEmptyValue(campaignInfo.VideoUrl) ? campaignInfo.VideoUrl : "",
                    PosterUrl = FormatValue.NotEmptyValue(campaignInfo.PosterUrl) ? campaignInfo.PosterUrl : "",
                    HasTargetGoal = campaignInfo.HasTargetGoal,
                    HasTargetTimeframe = campaignInfo.HasTargetTimeframe,
                    ShowDetails = campaignInfo.ShowDetails,
                    ShowFullPage = campaignInfo.ShowFullPage,
                    ShowCampaign = campaignInfo.ShowCampaign,
                    SocialMediaSharing = campaignInfo.SocialMediaSharing,
                    Tagline = campaignInfo.TagLine,
                    StatusState = campaignInfo.StatusState,
                    CallToActionButtons = campaignInfo.CallToActionButtons,
                    AllowDonorCreateTeam = campaignInfo.AllowDonorCreateTeam,
                    Slug = campaignInfo.Slug,
                    Code = campaignInfo.Code
                };
            }

            return campaignQRCode;
        }

        private static T TraceCampaignOperationStep<T>(
            ILambdaContext context,
            string step,
            Func<T> action)
        {
            var elapsed = Stopwatch.StartNew();
            TraceCampaignOperationDiagnostic(context, $"{step}.start");

            try
            {
                return action();
            }
            finally
            {
                TraceCampaignOperationDiagnostic(
                    context,
                    $"{step}.end elapsed_ms={elapsed.ElapsedMilliseconds}");
            }
        }

        private static async Task<T> TraceCampaignOperationStepAsync<T>(
            ILambdaContext context,
            string step,
            Func<Task<T>> action)
        {
            var elapsed = Stopwatch.StartNew();
            TraceCampaignOperationDiagnostic(context, $"{step}.start");

            try
            {
                return await action();
            }
            finally
            {
                TraceCampaignOperationDiagnostic(
                    context,
                    $"{step}.end elapsed_ms={elapsed.ElapsedMilliseconds}");
            }
        }

        private static void TraceCampaignOperationDiagnostic(
            ILambdaContext context,
            string message)
        {
            LambdaEnvironment.LogBootstrapDiagnostic(
                context,
                $"CampaignOperation.{message}");
        }

    }
}
