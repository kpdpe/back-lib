using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Geocoding;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Address = ScanPay.DataModel.Model.Address;

namespace ScanPay.Organization.Model
{
    public class Poster : BaseLambdaClass
    {
        public static string GetDefaultPosterImageUrl(ILambdaContext context)
        {
            string url = "";
            PlatformSettings settings = AppConfigSettings.GetPlatformSettings(context);
            if (FormatValue.NotNull(settings))
            {
                url = settings.DefaultPosterImageUrl;
            }

            return url;
        }

        protected static async Task<CampaignDetail> GetDetailAsync(string qrcodeType, string qrcodeID, ILambdaContext context)
        {
            string campaignTagline = "Thank you for giving.";
            string defaultImageUrl = GetDefaultPosterImageUrl(context);

            CampaignDetail campaignDetail = null;

            CampaignDb campaignDbItem = await DbCRUD<CampaignDb>.ReadAsync(qrcodeID, context);
            if (FormatValue.NotNull(campaignDbItem))
            {

                if (FormatValue.NotNull(campaignDbItem))
                {
                    campaignDetail = new CampaignDetail()
                    {
                        ImageUrl = FormatValue.NotEmptyValue(campaignDbItem.ImageUrl) ? campaignDbItem.ImageUrl : defaultImageUrl,
                        OwnerAccountID = campaignDbItem.AccountID,
                        Description = campaignDbItem.Description,
                        PosterUrl = FormatValue.NotEmptyValue(campaignDbItem.PosterUrl) ? campaignDbItem.PosterUrl : "",
                        QRCodeUrl = campaignDbItem.QRCodeUrl,
                        Name = campaignDbItem.CampaignName,
                        Tagline = FormatValue.NotEmptyValue(campaignDbItem.Tagline) ? campaignDbItem.Tagline : campaignTagline,
                    };
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"No campaign with ID {qrcodeID} encountered.");
                }
            }
            else
            {
                OfferingDb offeringDbItem = await DbCRUD<OfferingDb>.ReadAsync(qrcodeID, context);
                if (FormatValue.NotNull(offeringDbItem))
                {
                    campaignDetail = new CampaignDetail()
                    {
                        OwnerAccountID = offeringDbItem.AccountID,
                        Name = "General Fund",
                        ImageUrl = FormatValue.NotEmptyValue(offeringDbItem.ImageUrl) ? offeringDbItem.ImageUrl : defaultImageUrl,
                        PosterUrl = FormatValue.NotEmptyValue(offeringDbItem.PosterUrl) ? offeringDbItem.PosterUrl : "",
                        QRCodeUrl = offeringDbItem.QRCodeUrl,
                        Description = FormatValue.NotEmptyValue(offeringDbItem.Description) ? offeringDbItem.Description : "",
                        Tagline = FormatValue.NotEmptyValue(offeringDbItem.Tagline) ? offeringDbItem.Tagline : campaignTagline,
                    };
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"No general fund with ID {qrcodeID} encountered.");
                }
            }

            return campaignDetail;
        }

        protected static async Task<CampaignDetail> GetCampaignDetailAsync(CreatePosterRequest request, ILambdaContext context)
        {
            string accountID = request.AccountID;
            string qrcodeType = request.QRCodeType;
            string qrcodeUrl = request.QRCodeUrl;

            if (FormatValue.EmptyValue(qrcodeUrl))
            {
                // get type and url from db
                QRCodeDb dbQRCode = await DbCRUD<QRCodeDb>.ReadAsync(request.QRCodeID, context);
                if (FormatValue.NotNull(dbQRCode))
                {
                    qrcodeType = dbQRCode.Type;
                    accountID = dbQRCode.SourceID;
                }
            }

            return await GetDetailAsync(qrcodeType, request.QRCodeID, context);
        }

        protected static async Task<CampaignDetail> GetSponsorCampaignDetailAsync(CreatePosterRequest request, ILambdaContext context)
        {
            string accountID = request.AccountID;
            string qrcodeType = request.QRCodeType;

            string sponsoredQRCodeID = $"{request.AccountID}-{request.QRCodeID}";

            QRCodeDb dbSponsoredQRCode = await DbCRUD<QRCodeDb>.ReadAsync(sponsoredQRCodeID, context);
            if (FormatValue.NotNull(dbSponsoredQRCode))
            {
                sponsoredQRCodeID = dbSponsoredQRCode.SourceID;
                if (FormatValue.NotEmptyValue(sponsoredQRCodeID))
                {
                    QRCodeDb dbQRCode = await DbCRUD<QRCodeDb>.ReadAsync(sponsoredQRCodeID, context);
                    if (FormatValue.NotNull(dbQRCode))
                    {
                        qrcodeType = dbQRCode.Type;
                        accountID = dbQRCode.SourceID;
                    }
                }
            }

            return await GetDetailAsync(qrcodeType, request.QRCodeID, context);
        }

        protected static async Task<Dictionary<string, object>> GetPosterTokensAsync(CreatePosterRequest request, ILambdaContext context)
        {
            Dictionary<string, object> htblTokens = new Dictionary<string, object>();
            try
            {
                string accountID = request.AccountID;
                string qrcodeType = request.QRCodeType;
                string qrcodeUrl = request.QRCodeUrl;

                string campaign = "";
                string campaignTagline = "Through your generosity in giving.";

                CampaignDetail campaignDetail = null;

                if (request.Sponsored)
                {
                    campaignDetail = await GetSponsorCampaignDetailAsync(request, context);
                }
                else
                {
                    campaignDetail = await GetCampaignDetailAsync(request, context);
                }

                if (FormatValue.NotNull(campaignDetail))
                {
                    accountID = campaignDetail.OwnerAccountID;
                    campaign = campaignDetail.Name;
                    qrcodeUrl = FormatValue.NotEmptyValue(campaignDetail.QRCodeUrl) ? campaignDetail.QRCodeUrl : qrcodeUrl;
                    campaignTagline = campaignDetail.Tagline;

                    // what is the account type? not organization or individual
                    string accountType = AccountType.TypeToString(AccountType.Type.Organization);
                    AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        accountType = dbItem.AccountType;
                    }

                    if (AccountType.StringToType(accountType) != AccountType.Type.Organization)
                    {
                        throw ResponseStatusFactory.BadRequest("Must be for an organization!");
                    }

                    OrganizationDb dbOrgItem = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbOrgItem))
                    {
                        int numDescriptionChars = FormatValue.EmptyValue(request.Message) ? 1000 : 600;

                        // use default poster image for general fund 
                        string campaignImageUrl = FormatValue.NotEmptyValue(campaignDetail.ImageUrl)
                            ? campaignDetail.ImageUrl
                            : GetDefaultPosterImageUrl(context);

                        string aboutUs = "";
                        string description = "";
                        string orgName = await OrganizationOperation.GetOrganizationDisplayNameAsync(accountID, context);

                        if (QRCodeTypes.StringToType(qrcodeType, context) == QRCodeTypes.Type.Offering || QRCodeTypes.StringToType(qrcodeType, context) == QRCodeTypes.Type.Campaign)
                        {

                            // is a General Fund or Campaign?
                            CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(request.QRCodeID, context);
                            if (FormatValue.NotNull(dbCampaign))
                            {
                                description = FormatValue.FixedString(campaignDetail.Description, numDescriptionChars);
                            }
                            else
                            {
                                description = FormatValue.FixedString(dbOrgItem.Description, numDescriptionChars);
                            }

                            string addressString = dbOrgItem.Address;
                            if (FormatValue.IsJson(dbOrgItem.Address))
                            {
                                Address address = JsonConvert.DeserializeObject<Address>(addressString);
                                if (FormatValue.NotNull(address))
                                {
                                    addressString = address.ToFormattedAddress();
                                }
                            }

                            aboutUs = $"Organization: {orgName}<br>EIN: {dbOrgItem.EINFormatted}<br>Address: {addressString}<br>Website: {dbOrgItem.WebsiteUrl}";
                        }

                        htblTokens = new Dictionary<string, object>()
                        {
                            {ContentToken.TypeToToken(ContentToken.Type.AboutUs), aboutUs},
                            {ContentToken.TypeToToken(ContentToken.Type.Organization),orgName},
                            {ContentToken.TypeToToken(ContentToken.Type.OrganizationTagline), dbOrgItem.Tagline},
                            {ContentToken.TypeToToken(ContentToken.Type.CampaignImageUrl), campaignImageUrl},
                            {ContentToken.TypeToToken(ContentToken.Type.Campaign), campaign},
                            {ContentToken.TypeToToken(ContentToken.Type.CampaignDescription), description},
                            {ContentToken.TypeToToken(ContentToken.Type.OrganizationImageUrl),
                                await OrganizationOperation.GetOrganizationImageUrlAsync(campaignDetail.OwnerAccountID, context)},
                            {ContentToken.TypeToToken(ContentToken.Type.OrganizationLogoImageUrl),
                                await OrganizationOperation.GetOrganizationLogoImageUrlAsync(campaignDetail.OwnerAccountID, context)},
                            {ContentToken.TypeToToken(ContentToken.Type.CampaignTagline), campaignTagline},
                            {ContentToken.TypeToToken(ContentToken.Type.QRCodeUrl), qrcodeUrl},
                            {ContentToken.TypeToToken(ContentToken.Type.SponsorMessage), FormatValue.FixedString(request.Message, 400)}
                        };

                        htblTokens = await OrganizationOperation.AddBrandingTokensAsync(accountID, htblTokens, context);
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"No organization with ID {request.AccountID} encountered.");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PosterMaker::GetPosterTokensAsync", ex, context);
                throw;
            }

            return htblTokens;
        }

        public static async Task<string> GetHtmlAsync(string organizationID, string qrCodeID, string qrCodeType, ILambdaContext context, string message = "", bool useGeneralFundTemplate = true)
        {
            string posterHtml = "";
            try
            {
                var posterType = QRCodeTypes.StringToType(qrCodeType, context);
                if (useGeneralFundTemplate && FormatValue.EmptyValue(message) &&
                    (posterType == QRCodeTypes.Type.Offering || posterType == QRCodeTypes.Type.Campaign))
                {
                    bool isCampaign = posterType == QRCodeTypes.Type.Campaign;
                    CampaignDb campaign = isCampaign ? await DbCRUD<CampaignDb>.ReadAsync(qrCodeID, context) : null;
                    OfferingDb offering = isCampaign ? null : await DbCRUD<OfferingDb>.ReadAsync(qrCodeID, context);
                    string owner = isCampaign ? campaign?.AccountID : offering?.AccountID;
                    if (!FormatValue.IsEqual(owner, organizationID))
                        throw ResponseStatusFactory.BadRequest("Fundraising record is not available in this organization.");
                    OrganizationProfile profile = await OrganizationOperation.GetProfileAsync(organizationID, context);
                    if (profile == null) throw ResponseStatusFactory.BadRequest("Organization profile is unavailable.");
                    string donationUrl = isCampaign ? campaign.GiveNowUrl : offering.GiveNowUrl;
                    string code = isCampaign ? campaign.GiveNowTinyUrlShortCode : offering.GiveNowTinyUrlShortCode;
                    if (FormatValue.EmptyValue(code)) code = isCampaign ? campaign.TinyUrlShortCode : offering.TinyUrlShortCode;
                    if (System.Text.RegularExpressions.Regex.IsMatch(code ?? "", @"^[A-Za-z0-9_-]+$"))
                        donationUrl = "https://tinyurl.gogiveanywhere.com/" + code;
                    if (!Uri.TryCreate(donationUrl, UriKind.Absolute, out var destination) || destination.Scheme != "https" || !string.IsNullOrEmpty(destination.UserInfo))
                        throw ResponseStatusFactory.BadRequest("A saved donation URL is required.");
                    // Reuse the platform QR service, with no logo and medium correction on white.
                    string qrPayload = await QRCodeOperation.GenerateQRCodeAsync(new GenerateQRCodeRequest
                    {
                        Data = donationUrl, Width = 800, Height = 800, Logo = "", HexColor = "#000000", ECCLevel = 1
                    }, context);
                    string qrBase64 = qrPayload?.Trim() ?? "";
                    if (qrBase64.StartsWith("\"")) qrBase64 = JsonConvert.DeserializeObject<string>(qrBase64);
                    string qrImage = "data:image/png;base64," + qrBase64;
                    string image = isCampaign ? campaign.ImageUrl : offering.ImageUrl;
                    if (FormatValue.EmptyValue(image)) image = GetDefaultPosterImageUrl(context);
                    string description = isCampaign ? campaign.Description :
                        (FormatValue.NotEmptyValue(offering.Description) ? offering.Description : profile.Description);
                    string address = profile.Address;
                    if (FormatValue.IsJson(address)) address = JsonConvert.DeserializeObject<Address>(address)?.ToFormattedAddress() ?? "";
                    string deadline = "";
                    if (isCampaign && campaign.HasTargetTimeframe && campaign.EndDate.HasValue)
                    {
                        // Campaign dates are date-only in the existing CampaignInfo contract.
                        deadline = GetCampaignInfoList.GetFormattedDate(campaign.EndDate);
                    }
                    // Versioned template names avoid stale legacy cache entries. Both use the same renderer.
                    string templateName = isCampaign ? "campaign-specific-cause-goal-v2.html" : "general-fund-mission-impact-v2.html";
                    AccountCredentials templateCredentials = AppConfigSettings.GetDevOpsSettings(context);
                    if (templateCredentials == null) throw new InvalidOperationException("Template storage configuration is unavailable.");
                    var storage = new S3CloudStorage(templateCredentials.Key,
                        await DataOperation.DecryptDataAsync(templateCredentials.Secret, "", context), context);
                    string templateHtml = await storage.GetTemplateContentAsync(templateName);
                    if (string.IsNullOrWhiteSpace(templateHtml))
                        throw new InvalidOperationException("Upload the fundraising template for this environment before generating posters: " + templateName);
                    return FundraisingPosterTemplate.Render(isCampaign, profile.DisplayName, profile.Name, profile.EIN,
                        address, profile.LogoImageUrl, image, qrImage, donationUrl,
                        isCampaign ? campaign.CampaignName : GetCampaignInfoList.GENERAL_FUND,
                        isCampaign ? campaign.Tagline : (FormatValue.NotEmptyValue(offering.Tagline) ? offering.Tagline : profile.TagLine), description,
                        isCampaign && campaign.HasTargetGoal && campaign.GoalAmount > 0 ? campaign.GoalAmount : null,
                        isCampaign ? CampaignOperation.GetCollectionResult(campaign, context).Amount : null, deadline, templateHtml);
                }
                CreatePosterRequest createRequest = new CreatePosterRequest()
                {
                    AccountID = organizationID,
                    QRCodeID = qrCodeID,
                    QRCodeType = qrCodeType,
                    Message = message
                };
                Dictionary<string, object> htblTokens = await GetPosterTokensAsync(createRequest, context);

                if (FormatValue.NotEmptyValue(message))
                {
                    posterHtml = await GetPosterContentAsync(MessageTemplate.NameToString(MessageTemplate.Name.QRCodeMessagePoster), htblTokens, context);
                }
                else
                {
                    posterHtml = await GetPosterContentAsync(MessageTemplate.NameToString(MessageTemplate.Name.QRCodePoster), htblTokens, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Poster::GetHtmlAsync", ex, context);
                throw;
            }

            return posterHtml;
        }

        public static async Task<string> RefreshAsync(string organizationID, string qrCodeID, string qrCodeType, ILambdaContext context, bool sponsorship = false)
        {
            string posterUrl = "";
            try
            {
                if (FormatValue.EmptyValue(organizationID))
                {
                    throw ResponseStatusFactory.BadRequest($"Organization id is required!");
                }

                if (FormatValue.EmptyValue(qrCodeID))
                {
                    throw ResponseStatusFactory.BadRequest($"QR code id is required!");
                }
                string bucketHtmlFile = "";
                string keyHtmlFile = "";

                if (sponsorship)
                {
                    SponsorPosterHtmlFileLocation s3Location = new SponsorPosterHtmlFileLocation(organizationID, qrCodeID, context);
                    bucketHtmlFile = s3Location.GetBucket();
                    keyHtmlFile = s3Location.GetKey();
                }
                else
                {
                    PosterHtmlFileLocation s3Location = new PosterHtmlFileLocation(organizationID, qrCodeID, context);
                    bucketHtmlFile = s3Location.GetBucket();
                    keyHtmlFile = s3Location.GetKey();
                }

                CreatePosterRequest createRequest = new CreatePosterRequest()
                {
                    AccountID = organizationID,
                    QRCodeID = qrCodeID,
                    QRCodeType = qrCodeType
                };

                // format the key to match document uploading so it can reuse to move html to the targeted bucket.
                UploadFileRequest request = new UploadFileRequest()
                {
                    Bucket = bucketHtmlFile,
                    Key = keyHtmlFile,
                    FileContent = await Poster.GetHtmlAsync(organizationID, qrCodeID, qrCodeType, context, useGeneralFundTemplate: !sponsorship),
                };

                InvokeResponse response = await InvokeAsync("scanpay_upload_file", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        UploadFileResponse uploadResponse = JsonConvert.DeserializeObject<UploadFileResponse>(payload);
                        if (FormatValue.NotNull(uploadResponse))
                        {
                            if (sponsorship)
                            {
                                SponsorPosterFileLocation sponsorPosterLocation = new SponsorPosterFileLocation(organizationID, qrCodeID, context);
                                posterUrl = sponsorPosterLocation.GetUrl();
                            }
                            else
                            {
                                PosterFileLocation posterLocation = new PosterFileLocation(organizationID, qrCodeID, context);
                                posterUrl = posterLocation.GetUrl();
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Poster::RefreshAsync", ex, context);
                throw;
            }
            return posterUrl;
        }

        public static async Task<string> GetPosterContentAsync(string template, Dictionary<string, object> htblTokens, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(template))
            {
                throw ResponseStatusFactory.BadRequest("No template specified.");
            }

            string contentTemplate = MemcachedStore.Get<string>(
                    MemcachedStore.GetCacheKey(MemcachedStore.CONTENT_TEMPLATE_FORMAT_KEY, template), context);

            if (contentTemplate == null)
            {
                // load the template
                AccountCredentials devopsCredentials = AppConfigSettings.GetDevOpsSettings(context);
                if (FormatValue.NotNull(devopsCredentials))
                {
                    // download the accounts.json file
                    S3CloudStorage storage = new S3CloudStorage(devopsCredentials.Key,
                        await DataOperation.DecryptDataAsync(devopsCredentials.Secret, "", context), context);
                    if (FormatValue.NotNull(storage))
                    {
                        contentTemplate = await storage.GetTemplateContentAsync(template);
                        if (FormatValue.NotEmptyValue(contentTemplate))
                        {
                            MemcachedStore.AddOrUpdate<string>(
                                MemcachedStore.GetCacheKey(MemcachedStore.CONTENT_TEMPLATE_FORMAT_KEY, template), contentTemplate, context);
                        }
                    }
                }
            }

            if (FormatValue.EmptyValue(contentTemplate))
            {
                throw ResponseStatusFactory.NotFound($"Unable to find template - {template}!");
            }

            return FormatValue.ReplaceContentToken(contentTemplate, htblTokens);
        }
    }
}
