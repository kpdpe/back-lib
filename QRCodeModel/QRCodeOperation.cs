using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.QRCode.Model
{
    public class QRCodeOperation : BaseLambdaClass
    {
        public static async Task<IntakeRules> GetIntakeRulesAsync(string organizationID, ILambdaContext context)
        {
            IntakeRules intakeRules = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    string rulesJson = dbOrg.IntakeRules;
                    if (FormatValue.NotEmptyValue(rulesJson))
                    {
                        intakeRules = JsonConvert.DeserializeObject<IntakeRules>(rulesJson);
                        if (FormatValue.NotNull(intakeRules)) 
                        {
#if true
                            if (intakeRules.RequireTips)
                            {
                                intakeRules.RequireTips = false;
                            }
#endif
                        }
                    }
                }
            }

            return intakeRules;
        }

        public static async Task<string> GetIntakeLogoPathAsync(string organizationID, ILambdaContext context)
        {
            string logoUrl = AppConfigSettings.MASTER_LOGO_URL;

            if(FormatValue.NotEmptyValue(organizationID)) 
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization)) 
                {
                    if (FormatValue.NotEmptyValue(dbOrganization.LogoUrl)) 
                    { 
                        logoUrl = dbOrganization.LogoUrl;


                    }

                }
            }

            return logoUrl;
        }

        public static async Task<string> GenerateQRCodeAsync(GenerateQRCodeRequest request, ILambdaContext context)
        {
            string base64QRCode = "";

            try
            {
                var response = await InvokeAsync("scanpay_generate_qrcode", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(response))
                {
                    base64QRCode = MemoryStreamToString(response.Payload);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("QRCodeOperation::GenerateQRCodeAsync", ex, context);
                throw;
            }

            return base64QRCode;
        }

        public static async Task<GetQRInfoResponse> GetQRCodeInfoAsync(string qrcodeID, ILambdaContext context)
        {
            GetQRInfoResponse qrInfoResponse = null;

            try
            {
                GetQRInfoRequest request = new GetQRInfoRequest()
                {
                    QRCodeID = qrcodeID
                };

                string responsePayload = "";
                InvokeResponse response = await InvokeAsync("scanpay_get_qrcode_info", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(qrcodeID))
                {
                    responsePayload = MemoryStreamToString(response.Payload, false);
                    if (FormatValue.NotEmptyValue(responsePayload))
                    {
                        qrInfoResponse = JsonConvert.DeserializeObject<GetQRInfoResponse>(responsePayload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("QRCodeOperation::InvokeGetQRCodeInfoAsync", ex, context);
                throw;
            }

            return qrInfoResponse;
        }

        public static async Task<Tuple<string, string, string, string>> GetQRInfoAsync(string qrcodeID, ILambdaContext context)
        {
            string orgName = "";
            string campaignName = "";
            string orgID = "";
            string qrType = "";

            try
            {
                GetQRInfoResponse qrInfo = MemcachedStore.Get<GetQRInfoResponse>(
                        MemcachedStore.GetCacheKey(MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrcodeID), context);

                if (FormatValue.IsNull(qrInfo))
                {
                    GetQRInfoRequest qrCodeInfoRequest = new GetQRInfoRequest()
                    {
                        QRCodeID = qrcodeID
                    };

                    InvokeResponse response = await InvokeAsync("scanpay_get_qrcode_info", JsonConvert.SerializeObject(qrCodeInfoRequest), context);
                    if (FormatValue.NotNull(response))
                    {
                        string getResponseJson = MemoryStreamToString(response.Payload, false);
                        if (FormatValue.NotEmptyValue(getResponseJson))
                        {
                            qrInfo = JsonConvert.DeserializeObject<GetQRInfoResponse>(getResponseJson);

                            if (FormatValue.NotNull(qrInfo))
                            {
                                MemcachedStore.AddOrUpdate<GetQRInfoResponse>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrcodeID), qrInfo, context);
                            }

                        }
                    }
                }

                if (FormatValue.NotNull(qrInfo))
                {
                    if ((int)QRCodeTypes.Type.Campaign == qrInfo.SourceType)
                    {
                        if (FormatValue.NotEmptyValue(qrInfo.QRInfo))
                        {
                            QRDonateInfo campaignInfo = JsonConvert.DeserializeObject<QRDonateInfo>(qrInfo.QRInfo);
                            if (FormatValue.NotNull(campaignInfo))
                            {
                                orgName = campaignInfo.Owner;
                                orgID = campaignInfo.OwnerID;
                                campaignName = campaignInfo.Campaign;
                                qrType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, context);
                            }
                        }
                    }
                    else if ((int)QRCodeTypes.Type.Offering == qrInfo.SourceType)
                    {
                        if (FormatValue.NotEmptyValue(qrInfo.QRInfo))
                        {
                            QROfferingInfo offeringInfo = JsonConvert.DeserializeObject<QRDonateInfo>(qrInfo.QRInfo);
                            if (FormatValue.NotNull(offeringInfo))
                            {
                                orgName = offeringInfo.Owner;
                                orgID = offeringInfo.OwnerID;
                                campaignName = "General Fund";
                                qrType = QRCodeTypes.TypeToString(QRCodeTypes.Type.Offering, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("QRCodeOperation::GetQRInfo", ex, context);
                throw;
            }

            return new Tuple<string, string, string, string>(orgName, campaignName, orgID, qrType);
        }

        public static async Task<Tuple<string, string, string, string>> GetQRCodeInfoAsync(QRCodeTypes.Type qrType, string qrCodeID, ILambdaContext context)
        {
            Tuple<string, string, string, string> tplInfo = null;
            try
            {
                GetQRInfoResponse qrInfoResponse = MemcachedStore.Get<GetQRInfoResponse>(MemcachedStore.GetCacheKey(
                        MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrCodeID), context);

                // check memcache 
                if (FormatValue.IsNull(qrInfoResponse))
                {
                    // no in cache - get it and add to cache
                    qrInfoResponse = await QRCodeOperation.GetQRCodeInfoAsync(qrCodeID, context);
                    if (FormatValue.NotNull(qrInfoResponse))
                    {
                        MemcachedStore.AddOrUpdate<GetQRInfoResponse>(MemcachedStore.GetCacheKey(
                            MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrCodeID), qrInfoResponse, context);
                    }
                }

                switch (qrType)
                {
                    case QRCodeTypes.Type.Campaign:
                        {
                            QRDonateInfo info = JsonConvert.DeserializeObject<QRDonateInfo>(qrInfoResponse.QRInfo);
                            if (FormatValue.NotNull(info))
                            {
                                tplInfo = new Tuple<string, string, string, string>(info.OwnerID, info.Owner, info.Campaign, info.Location);
                            }
                        }
                        break;

                    case QRCodeTypes.Type.Offering:
                    default:
                        {
                            QROfferingInfo info = JsonConvert.DeserializeObject<QROfferingInfo>(qrInfoResponse.QRInfo);
                            if (FormatValue.NotNull(info))
                            {
                                tplInfo = new Tuple<string, string, string, string>(info.OwnerID, info.Owner, "General Fund", info.Location);
                            }
                        }
                        break;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("QRCodeOperation::GetQRCodeInfoAsync", ex, context);
                throw;
            }

            return tplInfo;
        }

        public static async Task<string> GetRedirectUrlAsync(string qrCodeID, ILambdaContext context, bool iframe=false)
        {
            string redirectUrl = "";
            try
            {
                if (FormatValue.NotEmptyValue(qrCodeID))
                {
                    QRCodeDb dbItem = await DbCRUD<QRCodeDb>.ReadAsync(qrCodeID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        redirectUrl = GetQRCodeEmbededData(dbItem.Data, "", context, iframe);

                        string alias = AWSBaseClass.GetAlias(context);
                        if (RunwayType.StringToType(alias) != RunwayType.Type.Prod)
                        {
                            // url doesn't have stage need to add stage
                            int index = redirectUrl.IndexOf("stage.");
                            if (index == -1)
                            {

                                string[] parts = redirectUrl.Split("https://");
                                if (parts.Length > 1)
                                {
                                    redirectUrl = $"https://stage.{parts[1]}";
                                }
                            }
                        }
                        else
                        {
                            // make sure if there is stage.  - remove it
                            redirectUrl = redirectUrl.Replace("stage.", "");
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            return redirectUrl;
        }

        public static async Task<string> GetRedirectTinyUrlShortCodeAsync(string qrCodeID, ILambdaContext context)
        {
            string shortCode = "";
            try
            {
                if (FormatValue.NotEmptyValue(qrCodeID))
                {
                    string url = await GetRedirectUrlAsync(qrCodeID, context);
                    shortCode = await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Give), qrCodeID, context);
                }
            }
            catch (Exception)
            {
            }

            return shortCode;
        }

        public static string GetQRCodeEmbededData(string data, string key, ILambdaContext context, bool iframe=false)
        {
            string embededData = "";

            try
            {
                PlatformSettings settings = AppConfigSettings.GetPlatformSettings(context);
                if (FormatValue.NotNull(settings))
                {
                    string dataFormat = settings.QRCodeDataFormat;
                    if (FormatValue.NotEmptyValue(dataFormat))
                    {
                        embededData = string.Format(dataFormat, data, key, iframe ? 1 : 0 );
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("GetQRGetQRCodeEmbededData", ex, context);
                throw;
            }

            return embededData;
        }

        public static async Task<CreateAccountQRCodeResponse> CreateAccountQRCodeAsync(string accountID, ILambdaContext context)
        {
            CreateAccountQRCodeResponse responseMake = new CreateAccountQRCodeResponse();

            try
            {
                CreateAccountQRCodeRequest request = new CreateAccountQRCodeRequest()
                {
                    AccountID = accountID
                };

                var response = await InvokeAsync("scanpay_create_account_qrcode", JsonConvert.SerializeObject(request), context);
                string result = MemoryStreamToString(response.Payload);

                if (FormatValue.NotEmptyValue(result))
                {
                    responseMake = JsonConvert.DeserializeObject<CreateAccountQRCodeResponse>(result);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Account::CreateAccountQRCode", ex, context);
                throw;
            }

            return responseMake;
        }

        public static async Task PutCreatePosterOnQueueAsync(CreatePosterRequest createRequest, ILambdaContext context, string tagID = "")
        {
            if (FormatValue.NotNull(createRequest) && FormatValue.NotEmptyValue(tagID))
            { 
                createRequest.TagID = tagID;
            }

            QueuePayload payload = new QueuePayload()
            {
                QueueName = QueueName.NameToString(QueueName.Name.Processing),
                AppName = AWSBaseClass.GetAliasApp(context),
                Runway = AWSBaseClass.GetAlias(context),
                Data = JsonConvert.SerializeObject(createRequest),
                Type = PayloadType.TypeToString(PayloadType.Type.CreatePoster)
            };

            await QueueHandling.PutOnQueueAsync(QueueName.Name.Processing, payload, context);
        }

        public static async Task<CreateCampaignSponsorQRCodeResponse> CreateSponsoredCampaignQRCodeAsync(CreateCampaignSponsorQRCodeRequest request, ILambdaContext context)
        {
            CreateCampaignSponsorQRCodeResponse createResponse = new CreateCampaignSponsorQRCodeResponse();

            try
            {
                if(FormatValue.IsNull(request))
                {
                    throw ResponseStatusFactory.BadRequest($"Request cannot be null");
                }

                var response = await InvokeAsync("scanpay_create_campaign_sponsor_qrcode", JsonConvert.SerializeObject(request), context);
                string result = MemoryStreamToString(response.Payload);

                if (FormatValue.NotEmptyValue(result))
                {
                    createResponse = JsonConvert.DeserializeObject<CreateCampaignSponsorQRCodeResponse>(result);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("QRCodeOperation::CreateSponsoredCampaignQRCodeAsync", ex, context);
                throw;
            }

            return createResponse;
        }
    }
}
