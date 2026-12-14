using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.Runtime.Internal.Transform;

using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Processor.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Organization.Model
{
    public class OrganizationOperation : BaseLambdaClass
    {
        public static async Task<string> GetEmailAsync(string organizationID, ILambdaContext context)
        {
            string email = "";

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationProfile profile = await GetProfileAsync(organizationID, context);
                if (FormatValue.NotNull(profile))
                {
                    email = profile.Email;
                }
                else
                {
                    OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                    if (FormatValue.NotNull(dbOrg))
                    {
                        email = dbOrg.Email;

                        if (FormatValue.EmptyValue(email))
                        {
                            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(organizationID, context);
                            if (FormatValue.NotNull(dbAccount))
                            {
                                email = dbAccount.Email;
                            }
                        }
                    }
                }
            }

            return email;
        }

        public static async Task<string> GetBusinessCategoryAsync(string id, ILambdaContext context)
        {
            string category = "";

            OrganizationDb item = await DbCRUD<OrganizationDb>.ReadAsync(id, context);
            if (FormatValue.NotNull(item))
            {
                category = item.BusinessCategory;
            }

            return category;
        }

        public static async Task<string> GetNameAsync(string organizationID, ILambdaContext context)
        {
            string name = "";

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationProfile profile = await GetProfileAsync(organizationID, context);
                if (FormatValue.NotNull(profile))
                {
                    name = profile.Name;
                }
                else
                {
                    OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                    if (FormatValue.NotNull(dbOrg))
                    {
                        name = dbOrg.Name;
                        if (FormatValue.EmptyValue(name))
                        {
                            string runway = GetAlias(context);
                            if ((RunwayType.StringToType(runway) == RunwayType.Type.Dev) || (RunwayType.StringToType(runway) == RunwayType.Type.Development))
                            {
                                await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                                {
                                    Name = name,
                                    LastUpdate = DefaultValue.UtcNow()
                                });
                            }
                        }
                    }
                }
            }

            return name;
        }

        public static OrganizationInfo ConvertToOrgInfo(ProcessorAccountInfo accountInfo)
        {
            OrganizationInfo orgInfo = null;

            if (FormatValue.NotNull(accountInfo))
            {
                if (FormatValue.NotNull(accountInfo.CompanyInfo))
                {
                    Address processorAddress =
                        accountInfo.CompanyInfo.Address;

                    Address locationAddress =
                        processorAddress != null
                            ? new Address()
                            {
                                City = processorAddress.City,
                                CountryCode = processorAddress.CountryCode,
                                PostalCode = processorAddress.PostalCode,
                                State = processorAddress.State,
                                Street1 = processorAddress.Street1,
                                Street2 = processorAddress.Street2
                            }
                            : new Address();

                    OrganizationLocation locationInfo = new OrganizationLocation()
                    {
                        LocationNo = 1,
                        Name = accountInfo.CompanyInfo.Name,
                        Type = MerchantType.TypeToString(MerchantType.Type.NONPROFIT),
                        Url = accountInfo.CompanyInfo.Url,
                        PhoneNumber = FormatValue.RemoveInternationalPrefix(accountInfo.CompanyInfo.Phone),
                        Email = accountInfo.CompanyInfo.Email,
                        Address = locationAddress
                    };

                    orgInfo = new OrganizationInfo()
                    {
                        Email = accountInfo.CompanyInfo.Email,
                        WebsiteUrl = accountInfo.CompanyInfo.Url,
                        BusinessType = accountInfo.BusinessType,
                        Name = accountInfo.CompanyInfo.Name,
                        DisplayName = accountInfo.CompanyInfo.Name,
                        LocationInfo = locationInfo,
                        PhoneNumber = FormatValue.RemoveInternationalPrefix(accountInfo.CompanyInfo.Phone),
                        Onboarded = accountInfo.Onboarded,
                        CareOfs = accountInfo.CompanyInfo.CareOfs
                    };
                }
            }

            return orgInfo;
        }

        public static async Task<OrganizationInfo> GetOrganizationInfoAsync(
            string organizationID,
            ILambdaContext context)
        {
            OrganizationInfo orgInfo = null;

            ProcessorAccountInfo processorAccountInfo =
                await ProcessorOperation.GetCustomOnboardingInfoAsync(
                    organizationID,
                    AccountType.TypeToString(
                        AccountType.Type.Organization),
                    context);

            if (FormatValue.NotNull(processorAccountInfo))
            {
                orgInfo = ConvertToOrgInfo(
                    processorAccountInfo);
            }

            OrganizationDb dbOrg =
                await DbCRUD<OrganizationDb>.ReadAsync(
                    organizationID,
                    context);

            if (FormatValue.NotNull(dbOrg))
            {
                orgInfo ??= new OrganizationInfo();

                orgInfo.TaxExemptVerificationFailed =
                    dbOrg.TaxExemptVerificationFailed;
            }

            return orgInfo;
        }


        public static CareOf FromProfile(Profile profile)
        {
            CareOf careOf = null;

            if (FormatValue.NotNull(profile))
            {
                careOf = new CareOf()
                {
                    Username = profile.Username,
                    Address = profile.Address,
                    Email = profile.Email,
                    Firstname = profile.FirstName,
                    ImageUrl = profile.ImageUrl,
                    Lastname = profile.LastName,
                    PhoneNumber = FormatValue.RemoveInternationalPrefix(profile.Phone)
                };
            }
            return careOf;
        }

        public static async Task<OrganizationProfile> GetProfileAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            // need to take into account that organization id could be staff id.  
            string organizationID = await BaseAccount.ConvertStaffToOrganizationAsync(accountID, context);

            OrganizationProfile orgInfo = null;
            if (useCache)
            {
                orgInfo = MemcachedStore.Get<OrganizationProfile>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PROFILE_FORMAT_KEY, organizationID), context);
            }

            if (FormatValue.IsNull(orgInfo) || string.IsNullOrWhiteSpace(orgInfo.GeoInfo?.TimeZoneName))
            {
                OrganizationDb dbItem = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbItem))
                {
                    Address address = new Address();
                    // get it from location id 
                    if (FormatValue.NotEmptyValue(dbItem.LocationID))
                    {
                        LocationDb dbLocation = await DbCRUD<LocationDb>.ReadAsync(dbItem.LocationID, context);
                        if (FormatValue.NotNull(dbLocation))
                        {
                            if (FormatValue.NotNull(dbLocation.Address))
                            {
                                address = dbLocation.Address;
                            }
                        }
                    }

                    List<CareOf> careOfs = new List<CareOf>();
                    if (await BaseAccount.IsStaffAccountAsync(accountID, context))
                    {
                        OrganizationStaffDb dbStaff = await DbCRUD<OrganizationStaffDb>.ReadAsync(accountID, context);
                        if (FormatValue.NotNull(dbStaff))
                        {
                            CareOf careOf = dbStaff.CareOf;
                            if (FormatValue.IsNull(careOf))
                            {
                                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                                if (FormatValue.NotNull(dbAccount))
                                {
                                    careOf = new CareOf()
                                    {
                                        Username = dbAccount.Username,
                                        Email = dbAccount.Email,
                                        PhoneNumber = FormatValue.RemoveInternationalPrefix(dbAccount.Phone)
                                    };

                                    // update staff db
                                    await DbCRUD<OrganizationStaffDb>.UpdateAsync(accountID, context, put: () => new OrganizationStaffDb
                                    {
                                        CareOf = careOf,
                                        LastUpdate = DefaultValue.UtcNow()
                                    });
                                }
                            }

                            careOfs.Add(careOf);
                        }
                    }
                    else
                    {
                        // there is always at minimal 1 CareOf contact for an organization -- if none, then use the account holder as the defaule
                        if (FormatValue.EmptyValue(dbItem.CareOfs))
                        {
                            // get it from processor account
                            OrganizationInfo info = await GetOrganizationInfoAsync(organizationID, context);
                            if (FormatValue.NotNull(info))
                            {
                                careOfs = info.CareOfs;

                                // update database with info
                                await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                                {
                                    CareOfs = JsonConvert.SerializeObject(careOfs),
                                    LastUpdate = DefaultValue.UtcNow()

                                });
                            }
                        }
                        else
                        {
                            careOfs = JsonConvert.DeserializeObject<List<CareOf>>(dbItem.CareOfs);
                            if (FormatValue.NotNull(careOfs))
                            {
                                if (careOfs.Count == 0)
                                {
                                    // use account holder info
                                    Profile profile = await BaseAccount.GetProfileAsync(organizationID, context);
                                    CareOf careOf = FromProfile(profile);
                                    if (FormatValue.NotNull(careOf))
                                    {
                                        careOfs.Add(careOf);
                                    }

                                    await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                                    {
                                        CareOfs = JsonConvert.SerializeObject(careOfs),
                                        LastUpdate = DefaultValue.UtcNow()

                                    });
                                }
                            }
                        }
                    }

                    GeoInfo geoInfo = null;
                    if (FormatValue.IsNull(dbItem.GeoInfo) || string.IsNullOrWhiteSpace(dbItem.GeoInfo.TimeZoneName))
                    {
                        if (FormatValue.NotNull(address))
                        {
                            // Prefer the saved organization address; fall back to its location.
                            var savedAddress = ReadTimeZoneAddress(dbItem.Address) ?? address;
                            geoInfo = await CreateGeoInfoFromAddressAsync(savedAddress, context);
                            if (!string.IsNullOrWhiteSpace(geoInfo?.TimeZoneName))
                            {
                                await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () =>
                                new OrganizationDb
                                {
                                    GeoInfo = geoInfo,
                                    LastUpdate = DefaultValue.UtcNow()

                                });
                            }
                        }
                    }

                    string contactListShortCode = dbItem.ContactListShortCode;
                    if (FormatValue.EmptyValue(contactListShortCode))
                    {
                        contactListShortCode = await OrganizationOperation.CreateContactListTinyUrlShortCodeAsync(organizationID, context);
                    }

                    string addressStr = "";
                    if (FormatValue.EmptyValue(dbItem.Address))
                    {
                        if (FormatValue.NotNull(address))
                        {
                            addressStr = JsonConvert.SerializeObject(address);
                            await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                            {
                                Address = addressStr,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                            addressStr = address.ToFormattedAddress();
                        }
                    }
                    else
                    {
                        try
                        {
                            addressStr = JsonConvert.DeserializeObject<Address>(dbItem.Address).ToFormattedAddress();
                        }
                        catch (Exception)
                        {
                            if (FormatValue.NotNull(address))
                            {
                                addressStr = JsonConvert.SerializeObject(address);
                                await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                                {
                                    Address = addressStr,
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                                addressStr = address.ToFormattedAddress();
                            }
                            else
                            {
                                await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                                {
                                    Address = "",
                                    LastUpdate = DefaultValue.UtcNow()
                                });
                            }
                        }
                    }

                    string code = dbItem.Code;
                    string slug = dbItem.Slug;

                    if (FormatValue.EmptyValue(dbItem.Slug))
                    {
                        slug = FormatValue.Slugify(dbItem.DisplayName);
                    }

                    if(FormatValue.EmptyValue(dbItem.Code))
                    {
                        code = FormatValue.GetCode("ORG");
                    }

                    if (FormatValue.EmptyValue(dbItem.Code) || FormatValue.EmptyValue(dbItem.Slug))
                    {
                        // backward compatibility
                        await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                        {
                            Slug = slug,
                            Code = code,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                    }

                    orgInfo = new OrganizationProfile()
                    {
                        CareOfs = careOfs,
                        Category = dbItem.BusinessCategory,
                        Industry = dbItem.Industry,
                        Name = dbItem.Name,
                        DisplayName = FormatValue.EmptyValue(dbItem.DisplayName) ? await BaseAccount.GetOrganizationNameAsync(organizationID, context) : dbItem.DisplayName,
                        Type = dbItem.BusinessType,
                        Url = dbItem.WebsiteUrl,
                        IncorporationDate = dbItem.IncorporationDate,
                        RegistrationType = dbItem.RegistrationType,
                        Description = dbItem.Description,
                        EIN = dbItem.EIN,
                        LocationID = dbItem.LocationID,
                        LogoImageUrl = FormatValue.NotEmptyValue(dbItem.LogoUrl) ? dbItem.LogoUrl : "",
                        PrintLogoImageUrl = dbItem.PrintLogoUrl ?? "",
                        EnhancedLogoUrl = dbItem.EnhancedLogo?.StartsWith("https://", StringComparison.Ordinal) == true ? dbItem.EnhancedLogo : "",
                        LogoGenerationStatus = dbItem.EnhancedLogo?.StartsWith("pending:", StringComparison.Ordinal) == true
                            ? "pending" : dbItem.EnhancedLogo == "failed" ? "failed" : "",
                        Address = addressStr,
                        ImageUrl = FormatValue.NotEmptyValue(dbItem.ImageUrl) ? dbItem.ImageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE,
                        VideoUrl = FormatValue.NotEmptyValue(dbItem.VideoUrl) ? dbItem.VideoUrl : "",
                        Email = dbItem.Email,
                        TagLine = dbItem.Tagline,
                        BusinessAddress = address,
                        Phone = FormatValue.RemoveInternationalPrefix(dbItem.PhoneNumber),
                        CreatedOn = dbItem.CreateDate,
                        Types = dbItem.Types,
                        GeoInfo = geoInfo ?? dbItem.GeoInfo,
                        ContactListShortCode = contactListShortCode,
                        CommunityID = FormatValue.NotEmptyValue(dbItem.CommunityID) ? dbItem.CommunityID : "",
                        CustomChannelFees = dbItem.CustomChannelFees,
                        CustomSubscription = dbItem.CustomSubscription,
                        CallToActionButtons = dbItem.CallToActionButtons,
                        Slug = FormatValue.NotEmptyValue(slug) ? slug : dbItem.Slug,
                        Code = FormatValue.NotEmptyValue(code) ? code : dbItem.Code,
                        AIRecommendationID = dbItem.AIRecommendationID
                    };

                    if (useCache)
                    {
                        MemcachedStore.AddOrUpdate<OrganizationProfile>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PROFILE_FORMAT_KEY, organizationID), orgInfo, context);
                    }
                }
            }

            return orgInfo;
        }

        public static async Task UpdateProfileAsync(string accountID, OrganizationProfile profile, ILambdaContext context)
        {
            try
            {
                UpdateOrganizationProfileRequest updateProfile = new UpdateOrganizationProfileRequest()
                {
                    AccountID = accountID,
                    OrganizationProfile = profile
                };

                InvokeResponse response = await InvokeAsync("scanpay_update_organization_profile", JsonConvert.SerializeObject(updateProfile), context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::UpdateProfileAsync", ex, context);
                throw;
            }
        }

        public static async Task<List<OrganizationStaff>> GetStaffsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<OrganizationStaff> staffs = new List<OrganizationStaff>();
            try
            {
                List<OrganizationStaffInfo> staffInfoList = await GetStaffInfoListAsync(organizationID, context, useCache);
                if (FormatValue.NotNull(staffInfoList))
                {
                    foreach (OrganizationStaffInfo staffInfo in staffInfoList)
                    {
                        OrganizationStaff staff = await GetStaffAsync(organizationID, staffInfo.AccountID, context, useCache);
                        if (FormatValue.NotNull(staff))
                        {
                            staffs.Add(staff);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Organization::GetStaffs", ex, context);
                throw;
            }

            return staffs;
        }

        protected static OrganizationStaffInfo StaffInfoFromDb(OrganizationStaffDb dbItem)
        {
            OrganizationStaffInfo staff = null;

            if (FormatValue.NotNull(dbItem))
            {
                staff = new OrganizationStaffInfo()
                {
                    AccountID = dbItem.AccountID,
                    AppName = dbItem.AppName,
                    OrganizationID = dbItem.OrganizationID,
                    OrganizationStaffID = dbItem.OrganizationStaffID,
                    Privilege = dbItem.Privilege,
                    CareOf = dbItem.CareOf,
                    Runway = dbItem.Runway,
                };
            }

            return staff;
        }

        public static async Task<List<OrganizationStaffInfo>> GetStaffInfoListAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<OrganizationStaffInfo> staffs = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        staffs = MemcachedStore.Get<List<OrganizationStaffInfo>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STAFF_LIST_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(staffs))
                    {
                        staffs = new List<OrganizationStaffInfo>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "OrganizationStaff",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<OrganizationStaffDb> staffDbs = DbCRUD<OrganizationStaffDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(staffDbs))
                        {
                            await foreach (OrganizationStaffDb staffDb in staffDbs)
                            {
                                OrganizationStaffInfo staff = StaffInfoFromDb(staffDb);
                                if (FormatValue.NotNull(staff))
                                {
                                    staffs.Add(staff);
                                }
                            }

                            if (useCache)
                            {
                                MemcachedStore.AddOrUpdate<List<OrganizationStaffInfo>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_STAFF_LIST_FORMAT_KEY, organizationID), staffs, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Organization::GetStaffs", ex, context);
                throw;
            }

            return staffs;
        }

        public static async Task<OrganizationStaff> GetStaffAsync(string organizationID, string organizationStaffID, ILambdaContext context, bool useCache = true)
        {
            OrganizationStaff staff = null;

            if (FormatValue.NotEmptyValue(organizationStaffID))
            {
                List<OrganizationStaffInfo> staffInfoList = await GetStaffInfoListAsync(organizationID, context, useCache);
                OrganizationStaffInfo staffInfo = staffInfoList.Find(item => FormatValue.Equals(item.OrganizationStaffID, organizationStaffID));
                if (FormatValue.NotNull(staffInfo))
                {
                    Profile profile = await AccountOperation.GetProfileAsync(staffInfo.AccountID, context, useCache);
                    if (FormatValue.NotNull(profile))
                    {
                        staff = new OrganizationStaff()
                        {
                            AccountID = staffInfo.AccountID,
                            AppName = staffInfo.AppName,
                            OrganizationID = staffInfo.OrganizationID,
                            OrganizationStaffID = staffInfo.OrganizationStaffID,
                            Runway = staffInfo.Runway,
                            Privilege = staffInfo.Privilege,
                            CareOf = staffInfo.CareOf,
                            Email = FormatValue.NotNull(profile) ? profile.Email : "",
                            Firstname = FormatValue.NotNull(profile) ? profile.FirstName : "",
                            Lastname = FormatValue.NotNull(profile) ? profile.LastName : "",
                            Phone = FormatValue.NotNull(profile) ? FormatValue.RemoveInternationalPrefix(profile.Phone) : ""
                        };
                    }
                }
            }

            return staff;
        }

        public static async Task<OrganizationLocation> GetLocationAsync(string organizationID, string locationID, ILambdaContext context)
        {
            OrganizationLocation location = null;
            try
            {
                List<OrganizationLocation> cacheLocations = MemcachedStore.Get<List<OrganizationLocation>>(MemcachedStore.GetCacheKey(
                    MemcachedStore.ORGANIZATION_LOCATIONS_FORMAT_KEY, organizationID), context);

                if (FormatValue.NotNull(cacheLocations))
                {
                    // it's in cached
                    location = cacheLocations.Find(item => item.ID == locationID);
                }
                else
                {
                    if (FormatValue.NotEmptyValue(organizationID))
                    {
                        GetLocationsRequest request = new GetLocationsRequest()
                        {
                            AccountID = organizationID,
                        };

                        InvokeResponse response = await InvokeAsync("scanpay_get_locations", JsonConvert.SerializeObject(request), context);
                        if (FormatValue.NotNull(response))
                        {
                            string responsePayload = MemoryStreamToString(response.Payload);
                            if (FormatValue.NotEmptyValue(responsePayload))
                            {
                                GetLocationsResponse locationResponse = JsonConvert.DeserializeObject<GetLocationsResponse>(responsePayload);
                                if (FormatValue.NotNull(locationResponse))
                                {
                                    List<OrganizationLocation> lstOrgLocations = locationResponse.Locations;
                                    if (FormatValue.NotNull(lstOrgLocations))
                                    {
                                        MemcachedStore.AddOrUpdate<List<OrganizationLocation>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_LOCATIONS_FORMAT_KEY, organizationID), lstOrgLocations, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::GetOrganizationLocationAsync", ex, context);
                throw;
            }

            return location;
        }

        public static async Task<string> GetLocationIDAsync(string organizationID, ILambdaContext context)
        {
            string locationID = "";
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    locationID = dbOrg.LocationID;
                }
            }
            return locationID;
        }

        public static async Task<IntakeRules> GetIntakeRulesAsync(string organizationID, ILambdaContext context)
        {
            IntakeRules rules = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                string accountType = await BaseAccount.GetAccountTypeAsync(organizationID, context);
                if (AccountType.StringToType(accountType) == AccountType.Type.Organization)
                {
                    OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                    if (FormatValue.NotNull(dbOrg))
                    {
                        if (FormatValue.NotEmptyValue(dbOrg.IntakeRules))
                        {
                            rules = JsonConvert.DeserializeObject<IntakeRules>(dbOrg.IntakeRules);
                        }
                    }
                }
            }

            return rules;
        }

        public static async Task RefreshQRInfoCacheAsync(string organizationID, string intakeRules, ILambdaContext context)
        {
            try
            {
                // get a list of organization campaigns 
                GetCampaignInfoList getCampaignInfoList = new GetCampaignInfoList(organizationID, context);
                List<CampaignQRCode> openCampaigns = await getCampaignInfoList.GetOpenCampaignQRCodesAsync(organizationID);
                foreach (CampaignQRCode campaign in openCampaigns)
                {
                    GetQRInfoResponse cachedQRInfoResponse = MemcachedStore.Get<GetQRInfoResponse>(
                        MemcachedStore.GetCacheKey(MemcachedStore.QRCODE_INFO_FORMAT_KEY, campaign.QRCodeID), context);

                    GetQRInfoResponse qrInfoResponse = await GetQRCodeInfo.GetInfoAsync(campaign.QRCodeID, context, false);

                    // if it's in cache, refresh it
                    if (FormatValue.NotNull(cachedQRInfoResponse))
                    {
                        // refresh the cache with updated info. 
                        MemcachedStore.AddOrUpdate<GetQRInfoResponse>(MemcachedStore.GetCacheKey(
                            MemcachedStore.QRCODE_INFO_FORMAT_KEY, campaign.QRCodeID), qrInfoResponse, context);
                    }
                    else
                    {
                        // refresh the cache with updated info. 
                        MemcachedStore.AddOrUpdate<GetQRInfoResponse>(MemcachedStore.GetCacheKey(
                            MemcachedStore.QRCODE_INFO_FORMAT_KEY, campaign.QRCodeID), qrInfoResponse, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"RefreshQRInfoCache", ex, context);
                throw;
            }
        }

        public static async Task UpdateDbAsync(string accountID, string intakeRules, string revenueModel, ILambdaContext context)
        {
            string accountType = await BaseAccount.GetAccountTypeAsync(accountID, context);
            if (AccountType.StringToType(accountType) == AccountType.Type.Organization)
            {
                await DbCRUD<OrganizationDb>.UpdateAsync(accountID, context, put: () =>
                    new OrganizationDb
                    {
                        IntakeRules = intakeRules,
                        RevenueModel = revenueModel,
                        LastUpdate = DefaultValue.UtcNow()

                    });
            }
        }

        public static async Task UpdateIntakeRulesAsync(string accountID, string toRevenueModel, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(accountID) && FormatValue.NotEmptyValue(toRevenueModel))
            {
                IntakeRules rules = await GetIntakeRulesAsync(accountID, context);
                if (FormatValue.NotNull(rules))
                {
                    switch (TransactionRevenueType.StringToType(toRevenueModel))
                    {
                        case TransactionRevenueType.Type.Tipping:
                            // enable tipping
                            rules.RequireTips = true;
                            break;

                        case TransactionRevenueType.Type.PayerCover:
                            // disable tipping
                            rules.RequireTips = false;
                            break;
                        default: break;
                    }

                    string intakeRules = JsonConvert.SerializeObject(rules);

                    // update dbase
                    await UpdateDbAsync(accountID, intakeRules, toRevenueModel, context);

                    // refresh organization cache
                    await RefreshQRInfoCacheAsync(accountID, intakeRules, context);
                }
            }
        }

        public static async Task<OrganizationSettings> GetSettingsAsync(string organizationID, ILambdaContext context)
        {
            OrganizationSettings settings = MemcachedStore.Get<OrganizationSettings>(
                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SETTINGS_FORMAT_KEY, organizationID), context);

            if (FormatValue.IsNull(settings))
            {
                OrganizationDb dbItem = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbItem))
                {
                    if (FormatValue.NotEmptyValue(dbItem.Settings))
                    {
                        settings = JsonConvert.DeserializeObject<OrganizationSettings>(dbItem.Settings);
                        MemcachedStore.AddOrUpdate<OrganizationSettings>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SETTINGS_FORMAT_KEY, organizationID), settings, context);
                    }
                }
            }

            return settings;
        }


        public static async Task UpdateSettingsAsync(string organizationID, OrganizationSettings settings, ILambdaContext context)
        {
            OrganizationDb dbItem = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
            if (FormatValue.NotNull(dbItem))
            {
                string settingsString = JsonConvert.SerializeObject(settings);
                await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                {
                    Settings = settingsString,
                    LastUpdate = DefaultValue.UtcNow()

                });

                // update cache
                MemcachedStore.AddOrUpdate<OrganizationSettings>(MemcachedStore.GetCacheKey(
                    MemcachedStore.ORGANIZATION_SETTINGS_FORMAT_KEY, organizationID), settings, context);
            }
        }


        public static async Task UpdateTransactionRevenueAsync(string organizationID, string revenueModel, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    // use fee settings provided
                    OrganizationSettings settings = await GetSettingsAsync(organizationID, context);
                    if (FormatValue.NotNull(settings))
                    {
                        await UpdateIntakeRulesAsync(organizationID, revenueModel, context);
                    }
                }
            }
        }


        public static async Task SuspendOrganizationAsync(string organizationID, ILambdaContext context)
        {
            await Task.FromResult(0);
#if false
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    await CampaignOperation.SuspendCampaignsAsync(organizationID, context);
                    await StoreOperation.SuspendStoresAsync(organizationID, context);
                    await EventOperation.SuspendEventsAsync(organizationID, EventType.TypeToString(EventType.Type.Ticket), context);
                    await EventOperation.SuspendEventsAsync(organizationID, EventType.TypeToString(EventType.Type.Auction), context);
                    await EventOperation.SuspendEventsAsync(organizationID, EventType.TypeToString(EventType.Type.Raffle), context);

                    await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                    {
                        StatusState = StatusStateType.StatusToString(StatusStateType.Type.Suspended),
                        RequireAction = "Reprocess failed payment.",
                        RequireActionReason = "Failed subscription payment!"
                    });
                }
            }
#endif
        }

        public static async Task UnsuspendOrganizationAsync(string organizationID, ILambdaContext context)
        {
            await Task.FromResult(0);
#if false
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    await CampaignOperation.UnsuspendCampaignsAsync(organizationID, context);
                    await StoreOperation.UnsuspendStoresAsync(organizationID, context);
                    await EventOperation.UnsuspendEventsAsync(organizationID, EventType.TypeToString(EventType.Type.Ticket), context);
                    await EventOperation.UnsuspendEventsAsync(organizationID, EventType.TypeToString(EventType.Type.Auction), context);
                    await EventOperation.UnsuspendEventsAsync(organizationID, EventType.TypeToString(EventType.Type.Raffle), context);

                    await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                    {
                        StatusState = StatusStateType.StatusToString(StatusStateType.Type.Running),
                        RequireAction = "",
                        RequireActionReason = ""
                    });
                }
            }
#endif
        }


        public static async Task<string> GetOrganizationDisplayNameAsync(string organizationID, ILambdaContext context)
        {
            string organizationName = "";

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (FormatValue.Equals(AppConfigSettings.MASTER_ACCOUNT_ID, organizationID))
                {
                    organizationName = "GiveAnywhere";
                }
                else
                {
                    OrganizationProfile profile = await GetProfileAsync(organizationID, context);
                    if (FormatValue.NotNull(profile))
                    {
                        if (FormatValue.NotEmptyValue(profile.DisplayName))
                        {
                            organizationName = profile.DisplayName;
                        }
                        else
                        {
                            organizationName = await GetNameAsync(organizationID, context);
                        }
                    }
                    else
                    {
                        OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                        if (FormatValue.NotNull(dbOrg))
                        {
                            organizationName = FormatValue.NotEmptyValue(dbOrg.DisplayName) ? dbOrg.DisplayName : dbOrg.Name;
                        }
                    }
                }
            }

            return organizationName;
        }

        // Persist an address-derived zone after onboarding; never overwrite an explicit selection.
        public static async Task EnsureOrganizationTimeZoneAsync(string organizationID, ILambdaContext context)
        {
            var organization = await DbCRUD<OrganizationDb>.ReadConsistentAsync(organizationID, context);
            if (organization == null) throw ResponseStatusFactory.BadRequest("Organization profile is required before completing onboarding.");
            if (OrganizationTimeZone.Valid(organization.GeoInfo?.TimeZoneName) == null)
            {
                var account = await DbCRUD<AccountDb>.ReadConsistentAsync(organizationID, context);
                var savedZone = OrganizationTimeZone.Valid(account?.IANATimeZone);
                GeoInfo geography = null;
                if (savedZone != null)
                    geography = new GeoInfo { Latitude = organization.GeoInfo?.Latitude ?? 0, Longitude = organization.GeoInfo?.Longitude ?? 0, TimeZoneName = savedZone };
                else
                {
                    var address = ReadTimeZoneAddress(organization.Address);
                    if (address == null && !string.IsNullOrWhiteSpace(organization.LocationID))
                        address = (await DbCRUD<LocationDb>.ReadAsync(organization.LocationID, context))?.Address;
                    geography = await CreateGeoInfoFromAddressAsync(address, context);
                }
                if (OrganizationTimeZone.Valid(geography?.TimeZoneName) == null)
                    throw ResponseStatusFactory.BadRequest("Select an organization time zone in your organization profile before completing onboarding.");
                bool saved = await DbCRUD<OrganizationDb>.TryPatchAsync(organizationID, organizationID, organization,
                    new Dictionary<string, object> { [nameof(OrganizationDb.GeoInfo)] = geography }, context, ownerField: nameof(OrganizationDb.AccountID));
                if (!saved) throw ResponseStatusFactory.BadRequest("Organization settings changed. Reload and save the time zone again.");
            }
            await OrganizationTimeZone.SynchronizeAsync(organizationID, context, required: true);
            await RefreshProfileCacheAsync(organizationID, context);
        }

        private static Address ReadTimeZoneAddress(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try { return JsonConvert.DeserializeObject<Address>(json); }
            catch (JsonException) { return null; }
        }

        public static async Task<GeoInfo> CreateGeoInfoFromAddressAsync(Address address, ILambdaContext context)
        {
            if (address == null) return null;
            var city = string.IsNullOrWhiteSpace(address.City) ? address.Locality : address.City;
            var state = string.IsNullOrWhiteSpace(address.State) ? address.Province : address.State;
            // State alone is ambiguous where a state spans several time zones.
            if (string.IsNullOrWhiteSpace(address.PostalCode) &&
                (string.IsNullOrWhiteSpace(city) || string.IsNullOrWhiteSpace(state))) return null;
            var query = string.Join(", ", new[] { city, state, address.PostalCode, address.CountryCode }
                .Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()));
            try
            {
                var geography = await DataOperation.GetGeoInfo(query, context);
                if (!string.IsNullOrWhiteSpace(geography?.TimeZoneName)) return geography;
            }
            catch (Exception ex)
            {
                Logger.Error("OrganizationOperation::CreateGeoInfoFromAddressAsync", ex, context);
            }
            // The legacy ZIP provider assumes US postal codes.
            if (string.IsNullOrWhiteSpace(address.CountryCode) ||
                string.Equals(address.CountryCode, "US", StringComparison.OrdinalIgnoreCase))
                return await CreateGeoInfoAsync(address.PostalCode, context);
            return null;
        }

        public static async Task<GeoInfo> CreateGeoInfoAsync(string zipCode, ILambdaContext context)
        {
            GeoInfo geoInfo = null;
            try
            {
                if (FormatValue.NotEmptyValue(zipCode))
                {
                    geoInfo = await DataOperation.GetGeoInfoByZipAsync(zipCode, context);
                }
            }
            catch (Exception)
            {
            }

            return geoInfo;
        }

        public static async Task<List<ExternalBankAccount>> GetExternalBankAccountsAsync(string accountID, ILambdaContext context)
        {
            List<ExternalBankAccount> externalAccounts = new List<ExternalBankAccount>();
            try
            {
                GetExternalBankAccountsRequest getAccounts = new GetExternalBankAccountsRequest()
                {
                    AccountID = accountID
                };

                InvokeResponse response = await InvokeAsync("scanpay_get_external_banks", JsonConvert.SerializeObject(getAccounts), context);
                string accountsJson = MemoryStreamToString(response.Payload);
                if (FormatValue.NotEmptyValue(accountsJson))
                {
                    externalAccounts = JsonConvert.DeserializeObject<List<ExternalBankAccount>>(accountsJson);
                    if (FormatValue.NotNull(externalAccounts))
                    {
                        // when an account is onboarded through stripe - you will be attached to at least one bank for payout. If there is only one, this is the default
                        if (externalAccounts.Count == 1)
                        {
                            externalAccounts[0].Default = true;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::GetPayoutBankAccountsAsync", ex, context);
                throw;
            }

            return externalAccounts;
        }

        public static async Task<ExternalBankAccount> GetDefaultExternalBankAccountAsync(string accountID, ILambdaContext context)
        {
            ExternalBankAccount defaultAccount = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // is it set in the database
                    OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbOrganization))
                    {
                        if (FormatValue.NotNull(dbOrganization.DefaultExternalBankAccount))
                        {
                            defaultAccount = dbOrganization.DefaultExternalBankAccount;
                        }
                        else
                        {
                            List<ExternalBankAccount> externalAccounts = await GetExternalBankAccountsAsync(accountID, context);
                            if (FormatValue.NotNull(externalAccounts))
                            {
                                if (externalAccounts.Count > 0)
                                {
                                    // just take the first for now.... most like the case
                                    defaultAccount = externalAccounts[0];

                                    // updated the database
                                    await DbCRUD<OrganizationDb>.UpdateAsync(accountID, context, put: () => new OrganizationDb
                                    {
                                        DefaultExternalBankAccount = defaultAccount,
                                        LastUpdate = DefaultValue.UtcNow()
                                    });

                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::GetDefaultExternalBankAccountAsync", ex, context);
                throw;
            }
            return defaultAccount;
        }

        public static async Task<bool> IsDefaultExternalBankAccountAsync(string accountID, ExternalBankAccount bankAccount, ILambdaContext context)
        {
            bool isDefault = false;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // is it set in the database
                    OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbOrganization))
                    {
                        if (FormatValue.NotNull(dbOrganization.DefaultExternalBankAccount))
                        {
                            ExternalBankAccount defaultBankAccount = dbOrganization.DefaultExternalBankAccount;
                            if (FormatValue.NotNull(defaultBankAccount))
                            {
                                isDefault = FormatValue.IsEqual(defaultBankAccount.BankAccountID, bankAccount.BankAccountID);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::GetDefaultExternalBankAccountAsync", ex, context);
                throw;
            }

            return isDefault;
        }

        public static async Task<string> CreateContactListTinyUrlShortCodeAsync(string organizationID, ILambdaContext context)
        {
            string url = "";
            string shortCode = "";

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    if (FormatValue.EmptyValue(dbOrganization.ContactListShortCode))
                    {
                        url = FormatValue.ContactListUrl(organizationID, context);
                        shortCode = await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.ContactList), organizationID, context);
                        await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () =>
                        new OrganizationDb
                        {
                            ContactListShortCode = shortCode,
                            LastUpdate = DefaultValue.UtcNow()

                        });

                    }
                    else
                    {
                        shortCode = dbOrganization.ContactListShortCode;
                    }
                }
            }

            return shortCode;
        }

        public static async Task<string> GetGeneralFundIDAsync(string organizationID, ILambdaContext context)
        {
            string generalFundID = "";
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    generalFundID = dbOrganization.LocationID;
                }
            }

            return generalFundID;
        }

        public static BulletinItem VideoLinkToBulletinItem(VideoLink video)
        {
            BulletinItem item = null;

            if(FormatValue.NotNull(video))
            {
                item = new BulletinItem()
                {
                    Type = BulletinType.TypeToString(BulletinType.Type.Video),
                    TypeID = video.VideoLinkID,
                    Data = video.VideoUrl,
                    Name = video.Name,
                    Description = video.Description,
                    OrganizationID = video.AccountID,
                };
            }

            return item;
        }

        public static async Task<List<BulletinItem>> GetOrganizationBulletinVideoItemsAsync(string organizationID, ILambdaContext context)
        {
            List<BulletinItem> items = new List<BulletinItem>();

            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    List<VideoLink> videos = 
                        MemcachedStore.Get<List<VideoLink>>(MemcachedStore.GetCacheKey(MemcachedStore.VIDEO_ITEMS_FORMAT_KEY, organizationID), context);

                    if (FormatValue.IsNull(videos))
                    {
                        videos = new List<VideoLink>();

                        // not in cache - get it from db
                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "VideoLink",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<VideoLinkDb> videoDbs = DbCRUD<VideoLinkDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(videoDbs))
                        {

                            // in db - load it up
                            await foreach (VideoLinkDb videoDb in videoDbs)
                            {
                                if (VideoType.StringToType(videoDb.VideoType) == VideoType.Type.Bulletin)
                                {
                                    VideoLink videoLink = new VideoLink()
                                    {
                                        AccountID = videoDb.AccountID,
                                        Description = videoDb.Description,
                                        Name = videoDb.Name,
                                        VideoLinkID = videoDb.VideoLinkID,
                                        VideoType = videoDb.VideoType,
                                        VideoUrl = videoDb.VideoUrl
                                    };

                                    videos.Add(videoLink);
                                    items.Add(VideoLinkToBulletinItem(videoLink));
                                }
                            }
                        }
                    }
                    else 
                    {
                        foreach (var video in videos)
                        {
                            items.Add(VideoLinkToBulletinItem(video));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::GetOrganizationBulletinVideoItems", ex, context);
                throw;
            }
            return items;
        }

        public static async Task<List<BulletinItem>> GetOrganizationBulletinImageItemsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<BulletinItem> items = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        items = MemcachedStore.Get<List<BulletinItem>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.BULLETIN_ITEMS_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(items))
                    {
                        items = new List<BulletinItem>();

                        // not in cache - get it from db
                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Image",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<ImageDb> images = DbCRUD<ImageDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(images))
                        {
                            // in db - load it up
                            List<string> imageUrls = new List<string>();
                            await foreach (ImageDb image in images)
                            {
                                if (ImageType.StringToType(image.ImageType) == ImageType.Type.Bulletin)
                                {
                                    BulletinItem item = new BulletinItem()
                                    {
                                        Type = BulletinType.TypeToString(BulletinType.Type.Image),
                                        TypeID = image.ImageID,
                                        Data = image.ImageUrl,
                                        Name = image.ImageName,
                                        Description = "",
                                        OrganizationID = image.AccountID,
                                        OrganizationName = await OrganizationOperation.GetOrganizationDisplayNameAsync(organizationID, context)
                                    };

                                    items.Add(item);
                                }
                            }

                            if (useCache)
                            {
                                if (items.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<BulletinItem>>(MemcachedStore.GetCacheKey(MemcachedStore.BULLETIN_ITEMS_FORMAT_KEY, organizationID), items, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::GetOrganizationBulletinItems", ex, context);
                throw;
            }

            return items;
        }

        public static async Task<List<BulletinItem>> GetBulletinItemsAsync(string organizationID, ILambdaContext context, bool includeDefault = true)
        {
            List<BulletinItem> items = new List<BulletinItem>();

            List<BulletinItem> imageItems = await GetOrganizationBulletinImageItemsAsync(organizationID, context);
            if (imageItems.Count == 0)
            {
                if (includeDefault)
                {
                    imageItems = await GetOrganizationBulletinImageItemsAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context);
                }
            }

            if (imageItems.Count > 0)
            {
                items.AddRange(imageItems);
            }

            List<BulletinItem> videoItems = await GetOrganizationBulletinVideoItemsAsync(organizationID, context);
            if (videoItems.Count == 0)
            {
                if (includeDefault)
                {
                    videoItems = await GetOrganizationBulletinVideoItemsAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context);
                }
            }

            if (videoItems.Count > 0)
            {
                items.AddRange(videoItems);
            }

            return items;
        }

        public static async Task<string> CreateContactTinyUrlShortCodeAsync(string organizationID, ILambdaContext context)
        {
            string url = FormatValue.ContactListUrl(organizationID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.ContactList), organizationID, context);
        }

        public static async Task<string> CreateContactQRCodeAsync(string accountID, ILambdaContext context)
        {
            string contactQRCodeUrl = "";
            try
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    if (FormatValue.NotEmptyValue(dbOrganization.ContactQRCodeUrl))
                    {
                        contactQRCodeUrl = dbOrganization.ContactQRCodeUrl;
                    }
                    else
                    {
                        string shortCode = await CreateContactTinyUrlShortCodeAsync(accountID, context);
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
                                Type = ImageType.TypeToString(ImageType.Type.ContactQRCode),
                                TypeID = accountID,
                                Image = base64,
                            };

                            ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                            if (FormatValue.NotNull(attributes))
                            {
                                contactQRCodeUrl = attributes.Url;
                                // save it
                                await DbCRUD<OrganizationDb>.UpdateAsync(accountID, context, put: () => new OrganizationDb
                                {
                                    ContactQRCodeUrl = contactQRCodeUrl,
                                    LastUpdate = DefaultValue.UtcNow()

                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"OrganizationOperation::CreateEventQRCodeAsync", ex, context);
                throw;
            }
            return contactQRCodeUrl;
        }

        public static async Task<string> GetOrganizationNameAsync(string organizationID, ILambdaContext context)
        {
            string organizationName = "";

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    organizationName = dbOrg.Name;

                    if (FormatValue.NotEmptyValue(dbOrg.DisplayName))
                    {
                        // not empty and not equal to organization name, org name = display name
                        if (FormatValue.NotEqual(dbOrg.Name, dbOrg.DisplayName))
                        {
                            organizationName = dbOrg.DisplayName;
                        }
                    }
                }
            }

            return organizationName;
        }


        public static async Task<string> GetOrganizationLogoImageUrlAsync(string organizationID, ILambdaContext context)
        {
            string logoUrl = AppConfigSettings.MASTER_LOGO_URL;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    logoUrl = FormatValue.NotEmptyValue(dbOrg.LogoUrl) ? dbOrg.LogoUrl : "";
                }
            }

            return logoUrl;
        }

        public static async Task<string> GetOrganizationLogoUrlAsync(string organizationID, ILambdaContext context)
        {
            string logoUrl = AppConfigSettings.MASTER_LOGO_URL;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationProfile profile = await GetProfileAsync(organizationID, context);
                if (FormatValue.NotNull(profile))
                {
                    if (FormatValue.NotEmptyValue(profile.LogoImageUrl))
                    {
                        logoUrl = profile.LogoImageUrl;
                    }
                }
            }

            return logoUrl;
        }

        public static async Task<OrganizationPersonalization> GetPersonalizationAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            PersonalizationSettings personalizationSettings = null;
            if (useCache)
            {
                personalizationSettings = MemcachedStore.Get<PersonalizationSettings>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PERSONALIZATION_SETTINGS_FORMAT_KEY, organizationID), context);
            }

            if (FormatValue.IsNull(personalizationSettings))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.IsNull(dbOrganization))
                {
                    throw ResponseStatusFactory.NotFound($"Organization ({organizationID}) does not exist!");
                }

                if (FormatValue.NotNull(dbOrganization.PersonalizationSettings))
                {
                    // populate organization from PersonalizationSettings 
                    personalizationSettings = dbOrganization.PersonalizationSettings;
                }
                else
                {
                    // no personalization - provide default 
                    personalizationSettings = new PersonalizationSettings();
                }

                // personalization has settings here - put in mem cache.
                if (useCache && FormatValue.NotNull(personalizationSettings))
                {
                    MemcachedStore.AddOrUpdate<PersonalizationSettings>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PERSONALIZATION_SETTINGS_FORMAT_KEY, organizationID),
                        personalizationSettings, context);
                }
            }

            // personalization from application settings
            ApplicationSettings appSettings  = AppConfigSettings.GetApplicationSettings(context);
            if (FormatValue.IsNull(appSettings)) 
            {
                throw ResponseStatusFactory.Failed($"Application is not found in runway {GetAlias(context)}!!!");
            }

            OrganizationPersonalization orgPersonalization = appSettings.Personalization;
            // merge default personalization settings with organization specific to get organization profile
            if (FormatValue.NotNull(personalizationSettings))
            {
                // set the organization specific personalization settings
                // set the Brand Theme based on the selected theme -- platform or custom. 
                // check platform first.  
                if (FormatValue.IsNull(personalizationSettings.SelectedTheme)) 
                {
                    // not set so use the default
                    if (orgPersonalization.PlatformThemes.ContainsKey("Default"))
                    {
                        personalizationSettings.SelectedTheme = orgPersonalization.PlatformThemes["Default"];
                    }
                }

                // set personalization settings here
                orgPersonalization.PersonalizationSettings = personalizationSettings;
            }

            return orgPersonalization;
        }

        public static async Task UpdatePersonalizationAsync(string organizationID, PersonalizationSettings personalizationSettings, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(organizationID))
            {
                throw ResponseStatusFactory.BadRequest("Organization ID is required");
            }

            if (FormatValue.NotNull(personalizationSettings))
            {
                // need to update the database 
                await DbCRUD<OrganizationDb>.UpdateAsync(organizationID, context, put: () => new OrganizationDb
                {
                    PersonalizationSettings = personalizationSettings,
                    LastUpdate = DefaultValue.UtcNow()
                });

                // refresh cache with the new settings
                MemcachedStore.AddOrUpdate<PersonalizationSettings>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PERSONALIZATION_SETTINGS_FORMAT_KEY, organizationID),
                    personalizationSettings, context);
            }

        }

        public static async Task<CustomizeNotificationEmail> GetCustomNotificationEmailAsync(string organizationID, string templateName, ILambdaContext context)
        {
            string normalizedTemplateName = FormatValue.StripExtension(templateName);

            CustomizeNotificationEmail notificationEmail = null;
            if (FormatValue.NotEmptyValue(organizationID))
            {
                Dictionary<string, CustomizeNotificationEmail> notificationEmails = await GetCustomNotificationEmailsAsync(organizationID, context);
                if (FormatValue.NotNull(notificationEmails) && notificationEmails.ContainsKey(normalizedTemplateName))
                {
                    notificationEmail = notificationEmails[normalizedTemplateName];
                }
            }

            return notificationEmail;
        }

        public static async Task<Dictionary<string, CustomizeNotificationEmail>> GetCustomNotificationEmailsAsync(string organizationID, ILambdaContext context)
        {
            Dictionary<string, CustomizeNotificationEmail> notificationEmails = new Dictionary<string, CustomizeNotificationEmail>();
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationPersonalization orgOersonalization = await GetPersonalizationAsync(organizationID, context);
                if (FormatValue.NotNull(orgOersonalization) && FormatValue.NotNull(orgOersonalization.PersonalizationSettings) &&
                   FormatValue.NotNull(orgOersonalization.PersonalizationSettings.CustomNotificationEmails))
                {
                    // return organization specific custom notification emails
                    notificationEmails = orgOersonalization.PersonalizationSettings.CustomNotificationEmails;
                }
            }

            return notificationEmails;
        }

        public static NotificationEmail GetNotificationEmail(string templateName, ILambdaContext context)
        {
            string normalizedTemplateName = FormatValue.StripExtension(templateName);
            NotificationEmail notificationEmail = null;

            ApplicationSettings applicationSettings = AppConfigSettings.GetApplicationSettings(context);
            if(FormatValue.NotNull(applicationSettings) && FormatValue.NotNull(applicationSettings.Personalization))
            {
                // Use applicationSettings as needed
                Dictionary<string, NotificationEmail> notificationEmails = applicationSettings.Personalization.NotificationEmails;
                if (FormatValue.NotNull(notificationEmails) && notificationEmails.ContainsKey(normalizedTemplateName))
                {
                    notificationEmail = notificationEmails[normalizedTemplateName];
                }
            }

            return notificationEmail;
        }

#if false
        public static async Task<NotificationEmail> GetNotificationEmailAsync(string organizationID, string templateName, ILambdaContext context)
        {
            string normalizedTemplateName = FormatValue.StripExtension(templateName);
            NotificationEmail notificationEmail = null;
            if (FormatValue.NotEmptyValue(organizationID))
            {
                Dictionary<string, NotificationEmail> notificationEmails = await GetNotificationEmailsAsync(organizationID, context);
                if (FormatValue.NotNull(notificationEmails) && notificationEmails.ContainsKey(normalizedTemplateName))
                {
                    notificationEmail = notificationEmails[normalizedTemplateName];
                }
            }

            return notificationEmail;
        }

        public static async Task<Dictionary<string, NotificationEmail>> GetNotificationEmailsAsync(string organizationID, ILambdaContext context)
        {
            Dictionary<string, NotificationEmail> notificationEmails = new Dictionary<string, NotificationEmail>();
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationPersonalization orgOersonalization = await GetPersonalizationAsync(organizationID, context);
                if (FormatValue.NotNull(orgOersonalization))
                {
                    // return organization specific custom notification emails
                    notificationEmails = orgOersonalization.NotificationEmails;
                }
            }

            return notificationEmails;
        }
#endif

        public static async Task RefreshProfileCacheAsync(string organizationID, ILambdaContext context)
        {
            // update cache
            OrganizationProfile profile = MemcachedStore.Get<OrganizationProfile>(
                MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PROFILE_FORMAT_KEY, organizationID), context);

            if (FormatValue.NotNull(profile))
            {
                // cache exists, refresh it
                profile = await OrganizationOperation.GetProfileAsync(organizationID, context, false);

                if (FormatValue.NotNull(profile))
                {
                    MemcachedStore.AddOrUpdate<OrganizationProfile>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PROFILE_FORMAT_KEY, organizationID),
                        profile, context);
                }
            }
        }

        public static async Task<Dictionary<string, object>> AddBrandingTokensAsync(string organizationID, Dictionary<string, object> tokens, ILambdaContext context)
        {
            Dictionary<string, object> augmentedTokens = tokens;

            // personalize it for the organization if organizationID is provided
            OrganizationPersonalization personalization = await OrganizationOperation.GetPersonalizationAsync(organizationID, context);
            if (FormatValue.NotNull(personalization))
            {
                BrandTheme theme = null;
                if (FormatValue.NotNull(personalization.PersonalizationSettings))
                {
                    theme = personalization.PersonalizationSettings.SelectedTheme;
                }
                else
                {
                    // default branding
                    theme = personalization.PlatformThemes["Default"];
                }

                if (FormatValue.NotNull(theme))
                {
                    augmentedTokens.Add(ContentToken.TypeToToken(ContentToken.Type.PrimaryTextColor), theme.ActiveButtonTextColor);
                    augmentedTokens.Add(ContentToken.TypeToToken(ContentToken.Type.PrimaryColor), theme.HeaderBackgroundColor);
                    augmentedTokens.Add(ContentToken.TypeToToken(ContentToken.Type.AccentColor), theme.AccentBackgroundColor);
                    augmentedTokens.Add(ContentToken.TypeToToken(ContentToken.Type.LightPrimaryColor), FormatValue.GetLightColor(theme.HeaderBackgroundColor));
                }
            }

            return augmentedTokens;
        }

        public static async Task<string> GetOrganizationImageUrlAsync(string organizationID, ILambdaContext context)
        {
            string url = "";

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    url = dbOrganization.ImageUrl;
                }
            }

            if (FormatValue.EmptyValue(url))
            {
                url = Poster.GetDefaultPosterImageUrl(context);
            }

            return url;
        }

        public static async Task<string> GetOrganizationDescriptionAsync(string organizationID, ILambdaContext context)
        {
            string description = "";
            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    description = dbOrganization.Description;
                }
            }

            return description;
        }
    }
}