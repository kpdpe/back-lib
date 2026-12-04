using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.CRM.Model;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Organization.Model;
using ScanPay.QRCode.Model;
using ScanPay.Spotlight.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Community.Model
{
    public class CommunityOperation : BaseLambdaClass
    {
        public static async Task<string> CreateCommunityAsync(string accountID, DataModel.Model.Community community, ILambdaContext context)
        {
            string communityID = "";
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // is it set in the database
                    OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                    if (FormatValue.IsNull(dbOrganization))
                    {
                        throw ResponseStatusFactory.NotFound($"Organization with ID {accountID} does not exists!");
                    }

                    if (FormatValue.IsNull(community))
                    {
                        throw ResponseStatusFactory.BadRequest($"Please specify a community object!");
                    }

                    communityID = FormatValue.NewID();
                    string imageUrl = "";
                    if (FormatValue.NotEmptyValue(community.base64Image))
                    {
                        UploadImageRequest uploadRequest = new UploadImageRequest()
                        {
                            AccountID = accountID,
                            Image = community.base64Image,
                            TypeID = communityID,
                            Type = ImageType.TypeToString(ImageType.Type.Community)
                        };

                        // upload the image
                        ImageFileAttributes attributes = await FileOperation.UploadImageAsync(uploadRequest, context);
                        if (FormatValue.NotNull(attributes))
                        {
                            imageUrl = attributes.Url;
                        }
                    }
                    else
                    {
                        // no image -- use campaign image as a default
                        imageUrl = S3FileLocation.DEFAULT_COMMUNITY_IMAGE;
                    }

                    string logoUrl = "";
                    if (FormatValue.NotEmptyValue(community.base64Logo))
                    {
                        UploadImageRequest uploadRequest = new UploadImageRequest()
                        {
                            AccountID = accountID,
                            Image = community.base64Logo,
                            TypeID = accountID,
                            Type = ImageType.TypeToString(ImageType.Type.Community)
                        };

                        // upload the image
                        ImageFileAttributes attributes = await FileOperation.UploadImageAsync(uploadRequest, context);
                        if (FormatValue.NotNull(attributes))
                        {
                            logoUrl = attributes.Url;
                        }
                    }


                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.IsNull(dbCommunity))
                    {
                        // create the community
                        CommunityDb newCommunity = new CommunityDb
                        {          
                            AccountID = accountID,
                            CommunityID = communityID,
                            Name = community.Name,
                            Description = community.Description,
                            CreateDate = DefaultValue.UtcNow(),
                            LastUpdateDate = DefaultValue.UtcNow(),
                            Runway = GetAlias(context),
                            ImageUrl = imageUrl,
                            VideoUrl = FormatValue.NotEmptyValue(community.VideoUrl) ? community.VideoUrl : dbOrganization.VideoUrl,
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Active),
                            LogoUrl = logoUrl,
                            Tagline = community.Tagline,
                            EIN = dbOrganization.EIN,
                            Organization = dbOrganization.DisplayName,
                            PrivacyState = community.PrivacyState, 
                            Slug = FormatValue.Slugify(community.Name),
                            Code  = FormatValue.GetCode(PrefixType.TypeToString(PrefixType.Type.Community))
                        };

                        DbCRUD<CommunityDb>.Create(newCommunity, context);

                        // create a donor contact group for the community
                        DonorContactGroup donorContactGroup = new DonorContactGroup
                        {
                            Name = "Community",
                            Description = community.Description,
                            CreateDate = DefaultValue.UtcNow(),
                            LastUpdateDate = DefaultValue.UtcNow(),
                            OrganizationID = accountID
                        };

                        await CRMOperation.CreateDonorContactGroupAsync(accountID, donorContactGroup, context);
                    }
                    else
                    {
                        throw ResponseStatusFactory.Conflict($"Community with ID {accountID} already exists!");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::CreateCommunityAsync", ex, context);
                throw;
            }

            return communityID;
        }

        public static async Task UpdateCommunityAsync(string communityID, DataModel.Model.Community community, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(communityID))
                {
                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.NotNull(dbCommunity))
                    {
                        string imageUrl = "";
                        if (FormatValue.NotEmptyValue(community.base64Image))
                        {
                            UploadImageRequest uploadRequest = new UploadImageRequest()
                            {
                                AccountID = dbCommunity.AccountID,
                                Image = community.base64Image,
                                TypeID = communityID,
                                Type = ImageType.TypeToString(ImageType.Type.Community)
                            };

                            // upload the image
                            ImageFileAttributes attributes = await FileOperation.UploadImageAsync(uploadRequest, context);
                            if (FormatValue.NotNull(attributes))
                            {
                                imageUrl = attributes.Url;
                            }
                        }
                        else
                        {
                            // no image -- use campaign image as a default
                            imageUrl = FormatValue.NotEmptyValue(community.ImageUrl) ? community.ImageUrl : S3FileLocation.DEFAULT_COMMUNITY_IMAGE;
                        }

                        string logoUrl = "";
                        if (FormatValue.NotEmptyValue(community.base64Logo))
                        {
                            UploadImageRequest uploadRequest = new UploadImageRequest()
                            {
                                AccountID = dbCommunity.AccountID,
                                Image = community.base64Logo,
                                TypeID = dbCommunity.AccountID,
                                Type = ImageType.TypeToString(ImageType.Type.Community)
                            };

                            // upload the image
                            ImageFileAttributes attributes = await FileOperation.UploadImageAsync(uploadRequest, context);
                            if (FormatValue.NotNull(attributes))
                            {
                                logoUrl = attributes.Url;
                            }
                        }

                        await DbCRUD<CommunityDb>.UpdateAsync(communityID, context, put: () => new CommunityDb
                        {
                            LastUpdateDate = DefaultValue.UtcNow(),
                            Description = community.Description,
                            Name = community.Name,
                            Slug = FormatValue.NotEmptyValue(community.Name) ? FormatValue.Slugify(community.Name) : community.Name,
                            ImageUrl = imageUrl,
                            LogoUrl = logoUrl,
                            VideoUrl = community.VideoUrl,
                            Tagline = community.Tagline,  
                            StatusState = FormatValue.NotEmptyValue(community.StatusState) ? community.StatusState : dbCommunity.StatusState,
                            PrivacyState = FormatValue.NotEmptyValue(community.PrivacyState) ? community.PrivacyState : dbCommunity.PrivacyState,
                        });
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"There is no community with {communityID}!");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::UpdateCommunityAsync", ex, context);
                throw;
            }
        }

        public static async Task SuspendCommunityAsync(string communityID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(communityID))
                {
                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.NotNull(dbCommunity))
                    {
                        DataModel.Model.Community community = new DataModel.Model.Community
                        {
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Inactive),
                        };

                        await UpdateCommunityAsync(communityID, community, context);
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"There is no community with {communityID}!");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::SuspendCommunityAsync", ex, context);
                throw;
            }
        }

        public static async Task ActivateCommunityAsync(string communityID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(communityID))
                {
                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.NotNull(dbCommunity))
                    {
                        DataModel.Model.Community community = new DataModel.Model.Community
                        {
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Active),
                        };

                        await UpdateCommunityAsync(communityID, community, context);
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"There is no community with {communityID}!");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::ActivateCommunityAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> GetCommunityNameAsync(string communityID, ILambdaContext context)
        {
            string communityName = "";
            try
            {
                if (FormatValue.NotEmptyValue(communityID))
                {
                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.NotNull(dbCommunity))
                    {
                        communityName = dbCommunity.Name;
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"There is no community with {communityID}!");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunityNameAsync", ex, context);
                throw;
            }

            return communityName;
        }

        public static async Task<DataModel.Model.Community> CommunityFromDbAsync(CommunityDb dbCommunity, ILambdaContext context)
        {
            DataModel.Model.Community community = null;
            if (FormatValue.NotNull(dbCommunity))
            {
                string code = dbCommunity.Code;
                string slug = dbCommunity.Slug;

                bool needToUpdate = false;
                if (FormatValue.EmptyValue(dbCommunity.Slug))
                {
                    slug = FormatValue.Slugify(dbCommunity.Name);
                    needToUpdate = true;
                }

                if (FormatValue.EmptyValue(dbCommunity.Code))
                {
                    code = FormatValue.GetCode(PrefixType.TypeToString(PrefixType.Type.Community));
                    needToUpdate = true;
                }

                // backward compatible
                if (needToUpdate)
                {
                    await DbCRUD<CommunityDb>.UpdateAsync(dbCommunity.CommunityID, context, put: () =>
                        new CommunityDb
                        {
                            Slug = slug,
                            Code = code,
                            LastUpdateDate = DefaultValue.UtcNow()
                        });
                }

                string ein = dbCommunity.EIN;
                string org = dbCommunity.Organization;

                if(FormatValue.EmptyValue(org) || FormatValue.EmptyValue(ein))
                {
                    OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(dbCommunity.AccountID, context);
                    if(FormatValue.NotNull(dbOrg))
                    {
                        org = dbOrg.DisplayName;
                        ein = dbOrg.EIN;

                        await DbCRUD<CommunityDb>.UpdateAsync(dbCommunity.CommunityID, context, put: () => new CommunityDb
                        {
                            Organization = org,
                            EIN = ein,
                            LastUpdateDate = DefaultValue.UtcNow()
                        });

                    }
                }

                community = new DataModel.Model.Community()
                {
                    AccountID = dbCommunity.AccountID,
                    CommunityID = dbCommunity.CommunityID,
                    Name = dbCommunity.Name,
                    Description = dbCommunity.Description,
                    CreateDate = dbCommunity.CreateDate,
                    LastUpdateDate = dbCommunity.LastUpdateDate,
                    ImageUrl = dbCommunity.ImageUrl,
                    VideoUrl = dbCommunity.VideoUrl,
                    StatusState = dbCommunity.StatusState,
                    Runway = dbCommunity.Runway,
                    LogoUrl = dbCommunity.LogoUrl,
                    Tagline = dbCommunity.Tagline,
                    Organization = org,
                    EIN = ein,
                    PrivacyState = dbCommunity.PrivacyState,
                    Slug = FormatValue.NotEmptyValue(slug) ? slug : dbCommunity.Slug,
                    Code = FormatValue.NotEmptyValue(code) ? code : dbCommunity.Code,
                };
            }
            return community;
        }

        public static async Task<DataModel.Model.Community> GetCommunityAsync(string communityID, ILambdaContext context)
        {
            DataModel.Model.Community community = null;
            try
            {
                if (FormatValue.NotEmptyValue(communityID))
                {
                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.NotNull(dbCommunity))
                    {
                        community = await CommunityFromDbAsync(dbCommunity, context);
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"There is no community with ID {communityID}!");
                   }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunityAsync", ex, context);
                throw;
            }
            return community;
        }

        public static async Task<List<DataModel.Model.Community>> GetCommunitiesByStatusAsync(string statusState, ILambdaContext context)
        {
            List<DataModel.Model.Community> statusCommunities = new List<DataModel.Model.Community>();
            try
            {
                if (FormatValue.NotEmptyValue(statusState))
                {
                    List<DataModel.Model.Community> communities = await GetCommunitiesAsync(context);
                    foreach (DataModel.Model.Community community in communities)
                    {
                        if (FormatValue.IsEqual(community.StatusState, statusState))
                        {
                            // add to the list
                            statusCommunities.Add(community);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunitiesByStatusAsync", ex, context);
                throw;
            }

            return statusCommunities;
        }

        public static async Task<List<DataModel.Model.Community>> GetCommunitiesAsync(string accountID, ILambdaContext context)
        {
            List<DataModel.Model.Community> communities = new List<DataModel.Model.Community>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "Community",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<CommunityDb> itemDbs = DbCRUD<CommunityDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(itemDbs))
                    {
                        await foreach (CommunityDb itemDb in itemDbs)
                        {
                            communities.Add(await CommunityFromDbAsync(itemDb, context));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunitiesAsync", ex, context);
                throw;
            }

            return communities;
        }

        public static async Task RemoveCommunityAsync(string communityID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(communityID))
                {
                    // remove the community
                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.NotNull(dbCommunity))
                    {
                        // remove community members
                        List<CommunityMember> members = await GetCommunityMembersAsync(communityID, context, false);
                        if (FormatValue.NotNull(members) && members.Count > 0)
                        {
                            foreach (CommunityMember member in members)
                            {
                                await DbCRUD<CommunityMemberDb>.DeleteAsync(member.CommunityMemberID, context);
                            }

                            await RefreshCommunityMembersCacheAsync(communityID, context, false);
                        }

                        // remove spotlight items
                        List<SpotlightItem> spotlightItems = await SpotlightOperation.GetSpotlightItemsAsync(communityID, context, false);
                        if (FormatValue.NotNull(spotlightItems) && spotlightItems.Count > 0)
                        {
                            foreach (SpotlightItem item in spotlightItems)
                            {
                                await DbCRUD<SpotlightItemDb>.DeleteAsync(item.SpotlightItemID, context);
                            }
                            await SpotlightOperation.RefreshSpotlightItemsCacheAsync(communityID, context, false);
                        }

                        // remove the community
                        await DbCRUD<CommunityDb>.DeleteAsync(communityID, context);
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"There is no community with ID {communityID}!");
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Please specify a community ID!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunityAsync", ex, context);
                throw;
            }
        }

        public static async Task<bool> CommunityExistsAsync(string communityID, ILambdaContext context)
        {
            bool hasCommunity = false;
            try
            {
                if (FormatValue.NotEmptyValue(communityID))
                {
                    // is it set in the database
                    CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                    if (FormatValue.NotNull(dbCommunity))
                    {
                        hasCommunity = true;
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest("Community ID cannot be empty.");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::CommunityExistsAsync", ex, context);
                throw;
            }
            return hasCommunity;
        }

        public static async Task<string> AddCommunityMemberAsync(string communityOwnerID, string communityID, string organizationID, ILambdaContext context)
        {
            string memberID = "";
            try
            {
                // communityID = organizationid 
                if (FormatValue.NotEmptyValue(communityID))
                {
                    List<CommunityMember> members = await GetCommunityMembersAsync(communityID, context);
                    if (FormatValue.NotNull(members) && members.Count > 0)
                    {
                        // see if organization is already a member of the community
                        CommunityMember member = members.Find(item => FormatValue.IsEqual(item.OrganizationID, organizationID));
                        if (FormatValue.NotNull(member))
                        {
                            return member.CommunityMemberID;
                        }
                    }

                    // check if organization exists 
                    OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                    if (FormatValue.NotNull(dbOrganization))
                    {
                        string tinyUrl = "";

                        // create tiny url for the organization - url to organization's white label site
                        if (FormatValue.NotEmptyValue(dbOrganization.LocationID))
                        {
                            // create tiny url for the organization
                            OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(dbOrganization.LocationID, context);
                            if (FormatValue.NotNull(dbOffering))
                            {
                                tinyUrl = FormatValue.TinyUrl(dbOffering.TinyUrlShortCode);
                            }
                        }
                        else 
                        {
                            throw ResponseStatusFactory.NotFound($"General Fund for the organization does not exists!");
                        }

                        // is it set in the database
                        CommunityDb dbCommunity = await DbCRUD<CommunityDb>.ReadAsync(communityID, context);
                        if (FormatValue.NotNull(dbCommunity))
                        {
                            Address orgAddress = null;

                            if (FormatValue.EmptyValue(dbOrganization.LocationID))
                            {
                                throw ResponseStatusFactory.BadRequest($"Location is not set for the organization!");
                            }
                            else
                            {
                                LocationDb dbLocation = await DbCRUD<LocationDb>.ReadAsync(dbOrganization.LocationID, context);
                                if (FormatValue.NotNull(dbLocation))
                                {
                                    orgAddress = dbLocation.Address;
                                }
                            }

                                GeoInfo geoInfo = null;
                            // add geo info for organization location 
                            if (FormatValue.IsNull(dbOrganization.GeoInfo))
                            {
                                // get geo info for the organization address
                                geoInfo = await DataOperation.GetGeoInfoAsync(orgAddress, context);

                                // update organization with geo info
                                if (FormatValue.NotNull(geoInfo))
                                {
                                    // update organization with geo info
                                    await DbCRUD<OrganizationDb>.UpdateAsync(dbOrganization.AccountID, context, put: () => new OrganizationDb
                                    {
                                        GeoInfo = geoInfo,
                                        LastUpdate = DefaultValue.UtcNow()
                                    });
                                }
                            }

                            // create a new community member
                            memberID = FormatValue.NewID();
                            CommunityMemberDb dbCommunityMember = new CommunityMemberDb
                            {
                                CommunityMemberID = memberID,
                                CommunityID = communityID,
                                OrganizationID = organizationID,
                                OrganizationName = dbOrganization.DisplayName,
                                Location = orgAddress,
                                Tagline = dbOrganization.Tagline,
                                TinyUrl = tinyUrl,
                                Runway = GetAlias(context),
                                GeoInfo = geoInfo,
                                EIN = dbOrganization.EIN,
                                CommunityOwnerID = communityOwnerID
                            };

                            DbCRUD<CommunityMemberDb>.Create(dbCommunityMember, context);
                            await RefreshCommunityMembersCacheAsync(communityID, context, false);
                            await RefreshMemberCommunitiesCacheAsync(organizationID, context, false);

                            List<DonorContactGroup> groups = await CRMOperation.GetDonorContactGroupsAsync(communityOwnerID, context);
                            if(FormatValue.NotNull(groups) && groups.Count > 0)
                            {
                                string existingContactID = await CRMOperation.ContactExistsAsync(communityOwnerID, dbOrganization.Email, context);
                                if (FormatValue.EmptyValue(existingContactID))
                                {
                                    // add member to donor contact group
                                    DonorContact donorContact = new DonorContact
                                    {
                                        DonorContactID = memberID,
                                        Email = dbOrganization.Email,
                                        Runway = GetAlias(context),
                                    };

                                    string contactID = await CRMOperation.AddDonorContactAsync(communityOwnerID, donorContact, context);

                                    // find the community group
                                    DonorContactGroup communityGroup = groups.Find(item => FormatValue.IsEqual(item.Name, "Community"));
                                    if (FormatValue.NotNull(communityGroup))
                                    {
                                        List<string> contactIDs = new List<string>();
                                        contactIDs.Add(contactID);

                                        // add contact to the group
                                        await CRMOperation.AddContactsToGroupAsync(communityOwnerID, communityGroup.DonorContactGroupID, contactIDs, context);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        throw ResponseStatusFactory.NotFound($"Organization with ID {organizationID} does not exists!");
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Community ID cannot be empty.");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::AddCommunityMemberAsync", ex, context);
                throw;
            }
            return memberID;
        }

        public static async Task RemoveCommunityMemberAsync(string communityID, string communityMemberID, ILambdaContext context)
        {
            try
            {
                // communityID = organizationid 
                if (FormatValue.NotEmptyValue(communityID))
                {
                    // see if organization is a member of the community
                    List<CommunityMember> members = await GetCommunityMembersAsync(communityID, context, false);
                    if (FormatValue.NotNull(members) && members.Count > 0)
                    {
                        CommunityMember member = members.Find(item => FormatValue.IsEqual(item.CommunityMemberID, communityMemberID));
                        if (FormatValue.NotNull(member))
                        {
                            await DbCRUD<CommunityMemberDb>.DeleteAsync(member.CommunityMemberID, context);
                            await RefreshCommunityMembersCacheAsync(communityID, context, false);
                            await RefreshMemberCommunitiesCacheAsync(communityMemberID, context, false);
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest("Community ID cannot be empty.");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::RemoveCommunityMemberAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveCommunityMembersAsync(string communityID, List<string> communityMemberIDs, ILambdaContext context)
        {
            try
            {
                // communityID = organizationid 
                if (FormatValue.NotEmptyValue(communityID))
                {
                    if (FormatValue.NotNull(communityMemberIDs)) 
                    {
                        if(communityMemberIDs.Count > 0)
                        {
                            foreach(string memberID in communityMemberIDs)
                            {
                                await RemoveCommunityMemberAsync(communityID, memberID, context);
                            }

                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest("Community ID cannot be empty.");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::RemoveCommunityMembersAsync", ex, context);
                throw;
            }
        }

        public static async Task<CommunityMember> CommunityMemberFromDbAsync(CommunityMemberDb dbCommunityMember, ILambdaContext context)
        {
            CommunityMember member = null;

            if (FormatValue.NotNull(dbCommunityMember))
            {
                string ein = dbCommunityMember.EIN;
                if (FormatValue.EmptyValue(ein))
                {
                    OrganizationDb organizationDb = await DbCRUD<OrganizationDb>.ReadAsync(dbCommunityMember.OrganizationID, context);
                    if(FormatValue.NotNull(organizationDb))
                    {
                        ein = organizationDb.EIN;

                        // update community member with EIN 
                        await DbCRUD<CommunityMemberDb>.UpdateAsync(dbCommunityMember.CommunityMemberID, context, put: () => new CommunityMemberDb
                        {
                            EIN = ein,
                            LastUpdate = DefaultValue.UtcNow()

                        });
                    }
                }

                member = new CommunityMember()
                {
                    CommunityID = dbCommunityMember.CommunityID,
                    CommunityMemberID = dbCommunityMember.CommunityMemberID,
                    CreateDate = dbCommunityMember.CreateDate,
                    LastUpdate = dbCommunityMember.LastUpdate,
                    OrganizationID = dbCommunityMember.OrganizationID,
                    Location = dbCommunityMember.Location,
                    Tagline = dbCommunityMember.Tagline,
                    TinyUrl = dbCommunityMember.TinyUrl,
                    GeoInfo = dbCommunityMember.GeoInfo,
                    OrganizationName = dbCommunityMember.OrganizationName,
                    EIN = ein,
                    CommunityOwnerID = dbCommunityMember.CommunityOwnerID,
                    PrivacyState = dbCommunityMember.PrivacyState
                };
            }

            return member;
        }

        public static async Task<CommunityMember> GetCommunityMemberAsync(string communityID, string memberID, ILambdaContext context, bool useCache = true)
        {
            CommunityMember member = null;
            try
            {
                if (FormatValue.NotEmptyValue(communityID) && FormatValue.NotEmptyValue(memberID))
                {
                    List<CommunityMember> members = await GetCommunityMembersAsync(communityID, context, useCache);
                    if(FormatValue.NotNull(members) && members.Count > 0)
                    {
                        member = members.Find(item => FormatValue.IsEqual(item.CommunityMemberID, memberID));
                        if (FormatValue.IsNull(member))
                        {
                            // see if we can find it by organization ID
                            member = members.Find(item => FormatValue.IsEqual(item.CommunityMemberID, memberID));
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest("Community ID or Member ID cannot be empty.");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunityMemberAsync", ex, context);
                throw;
            }
            return member;
        }


        public static async Task<List<CommunityMember>> GetCommunityMembersAsync(string communityID, ILambdaContext context, bool useCache = true)
        {
            List<CommunityMember> members = null;
            try
            {
                if (useCache)
                {
                    members = MemcachedStore.Get<List<CommunityMember>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.COMMUNITY_MEMBERS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.IsNull(members))
                {
                    members = new List<CommunityMember>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_CommunityID", new AttributeValue(communityID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "CommunityMember",
                        IndexName = "CommunityID-index",
                        KeyConditionExpression = "CommunityID = :v_CommunityID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<CommunityMemberDb> membersDbs = DbCRUD<CommunityMemberDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(membersDbs))
                    {
                        await foreach (CommunityMemberDb memberDb in membersDbs)
                        {
                            CommunityMember member = await CommunityMemberFromDbAsync(memberDb, context);
                            if (FormatValue.NotNull(member))
                            {
                                members.Add(member);
                            }
                        }

                        if (useCache)
                        {
                            if (members.Count > 0)
                            {
                                MemcachedStore.AddOrUpdate<List<CommunityMember>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.COMMUNITY_MEMBERS_FORMAT_KEY, communityID), members, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunityMembersAsync", ex, context);
                throw;
            }
            return members;
        }

        public static async Task RefreshCommunityMembersCacheAsync(string communityID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<CommunityMember> members = null;

            if (FormatValue.NotEmptyValue(communityID))
            {
                if (checkCacheExists)
                {
                    members = MemcachedStore.Get<List<CommunityMember>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.COMMUNITY_MEMBERS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.NotNull(members) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    members = await GetCommunityMembersAsync(communityID, context, false);

                    if (members.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<CommunityMember>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.COMMUNITY_MEMBERS_FORMAT_KEY, communityID), members, context);
                    }
                }
            }
        }

        public static async Task RefreshMemberCommunitiesCacheAsync(string memberID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DataModel.Model.Community> communities = null;

            if (FormatValue.NotEmptyValue(memberID))
            {
                if (checkCacheExists)
                {
                    communities = MemcachedStore.Get<List<DataModel.Model.Community>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.MEMBER_COMMUNITIES_FORMAT_KEY, memberID), context);
                }

                if (FormatValue.NotNull(communities) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    communities = await GetMemberCommunitiesAsync(memberID, context, false);

                    if (communities.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DataModel.Model.Community>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.MEMBER_COMMUNITIES_FORMAT_KEY, memberID), communities, context);
                    }
                }
            }
        }

        public static Artifact ArtifactFromDb(CommunityArtifactDb dbArtifact, ILambdaContext context)
        {
            Artifact artifact = null;
            if (FormatValue.NotNull(dbArtifact))
            {
                artifact = new Artifact()
                {
                    ArtifactID = dbArtifact.ArtifactID,
                    ArtifactType = dbArtifact.ArtifactType,
                    ArtifactUrl = dbArtifact.ArtifactUrl,
                    CommunityArtifactID = dbArtifact.CommunityArtifactID,
                    CommunityID = dbArtifact.CommunityID,
                    Description = dbArtifact.Description,
                    Name = dbArtifact.Name,
                    OrganizationID = dbArtifact.OrganizationID,
                    OrganizationName = dbArtifact.OrganizationName
                };
            }
            return artifact;
        }

        public static async Task<List<Artifact>> GetMemberArtifactsAsync(List<string> communityMemberIDs, string artifactType, ILambdaContext context)
        {
            List<Artifact> artifacts = new List<Artifact>();

            if (FormatValue.NotNull(communityMemberIDs))
            {
                if (communityMemberIDs.Count > 0)
                {
                    foreach (string memberID in communityMemberIDs) 
                    {
                        OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(memberID, context);
                        if (FormatValue.NotNull(dbOrg))
                        {
                            string orgID = FormatValue.NotEmptyValue(dbOrg.AccountID) ? dbOrg.AccountID : memberID;
                            string orgName = FormatValue.NotEmptyValue(orgID) ?
                                await OrganizationOperation.GetOrganizationDisplayNameAsync(orgID, context) : "";

                            if (ArtifactType.StringToType(artifactType) == ArtifactType.Type.BulletinImage)
                            {
                                List<BulletinItem> memberItems = await OrganizationOperation.GetOrganizationBulletinImageItemsAsync(memberID, context);
                                if (FormatValue.NotNull(memberItems) && memberItems.Count > 0)
                                {
                                    foreach (var item in memberItems)
                                    { 
                                        Artifact artifact = new Artifact()
                                        {
                                            ArtifactType = ArtifactType.TypeToString(ArtifactType.Type.BulletinImage),
                                            ArtifactID = item.TypeID,
                                            ArtifactUrl = item.Data,
                                            CommunityID = memberID,
                                            OrganizationID = orgID,
                                            Description = item.Description,
                                            Name = item.Name,
                                            OrganizationName = orgName,
                                        };

                                        artifacts.Add(artifact);
                                    }
                                }
                            }
                            else if (ArtifactType.StringToType(artifactType) == ArtifactType.Type.BulletinVideo)
                            {
                                List<BulletinItem> memberItems = await OrganizationOperation.GetOrganizationBulletinVideoItemsAsync(memberID, context);
                                if (FormatValue.NotNull(memberItems) && memberItems.Count > 0)
                                {
                                    foreach (var item in memberItems)
                                    {
                                        Artifact artifact = new Artifact()
                                        {
                                            ArtifactType = ArtifactType.TypeToString(ArtifactType.Type.BulletinVideo),
                                            ArtifactID = item.TypeID,
                                            ArtifactUrl = item.Data,
                                            CommunityID = memberID,
                                            OrganizationID = orgID,
                                            Description = item.Description,
                                            Name = item.Name,
                                            OrganizationName = orgName,
                                        };

                                        artifacts.Add(artifact);
                                    }
                                }
                            }
                        }
                        else
                        {
                            // return an empty list
                        }
                    }
                }
            }

            return artifacts;
        }

        public static async Task AddCommunityArtifactsAsync(string communityID, List<Artifact> artifacts, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(communityID))
            {
                bool needRefresh = false;
                foreach (var artifact in artifacts) 
                {
                    CommunityArtifactDb dbItem = null;
                    if (FormatValue.NotEmptyValue(artifact.CommunityArtifactID))
                    {
                        // does it exist in table already
                        dbItem = await DbCRUD <CommunityArtifactDb>.ReadAsync(artifact.CommunityArtifactID, context);
                    }

                    if (FormatValue.IsNull(dbItem))
                    {
                        // not in table - let's add it
                        dbItem = new CommunityArtifactDb()
                        {
                            CommunityArtifactID = FormatValue.NewID(),
                            ArtifactID = artifact.ArtifactID,
                            ArtifactType = artifact.ArtifactType,
                            ArtifactUrl = artifact.ArtifactUrl,
                            CommunityID = communityID,
                            OrganizationID = artifact.OrganizationID,
                            Description = artifact.Description,
                            Name = artifact.Name,
                            OrganizationName = artifact.OrganizationName,
                            Runway = GetAlias(context)

                        };

                        await DbCRUD<CommunityArtifactDb>.CreateAsync(dbItem, context);
                        needRefresh = true;
                    }
                }

                if(needRefresh)
                {
                    // refresh cache
                    await RefreshCommunityArtifactsCacheAsync(communityID, context, false);
                }
            }
        }

        public static async Task RemoveCommunityArtifactsAsync(string communityID, List<string> communityArtifactIDs, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(communityID))
            {
                foreach (string communityArtifactID in communityArtifactIDs) 
                {
                    CommunityArtifactDb dbItem = await DbCRUD<CommunityArtifactDb>.ReadAsync(communityArtifactID, context);
                    if (FormatValue.NotNull(dbItem)) 
                    {
                        await DbCRUD<CommunityArtifactDb>.DeleteAsync(communityArtifactID, context);
                        await RefreshCommunityArtifactsCacheAsync(communityID, context, false);

                    }
                }
            }
        }

        public static async Task<List<Artifact>> GetCommunityArtifactsAsync(string communityID, string artifactType, ILambdaContext context, bool useCache = true)
        {
            List<Artifact> artifacts = await GetCommunityArtifactsAsync(communityID, context, useCache);

            if (FormatValue.NotEmptyValue(artifactType))
            {
                artifacts = artifacts
                    .Where(a => string.Equals(a.ArtifactType,artifactType,StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return artifacts;
        }

        public static async Task<List<Artifact>> GetCommunityArtifactsAsync(string communityID, ILambdaContext context, bool useCache=true)
        {
            List<Artifact> artifacts = null;

            if (FormatValue.NotEmptyValue(communityID))
            {
                if (useCache)
                {
                    artifacts = MemcachedStore.Get<List<Artifact>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ARTIFACT_ITEMS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.IsNull(artifacts))
                {
                    artifacts = new List<Artifact>();
            
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_CommunityID", new AttributeValue(communityID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "CommunityArtifact",
                        IndexName = "CommunityID-index",
                        KeyConditionExpression = "CommunityID = :v_CommunityID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<CommunityArtifactDb> artifactDbs = DbCRUD<CommunityArtifactDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(artifactDbs))
                    {
                        await foreach (CommunityArtifactDb artifactDb in artifactDbs)
                        {
                            Artifact artifact = ArtifactFromDb(artifactDb, context);
                            if (FormatValue.NotNull(artifact))
                            {
                                artifacts.Add(artifact);
                            }
                        }

                        if (useCache)
                        {
                            if (artifacts.Count > 0)
                            {
                                MemcachedStore.AddOrUpdate<List<Artifact>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.ARTIFACT_ITEMS_FORMAT_KEY, communityID), artifacts, context);
                            }
                        }
                    }
                }
            }

            return artifacts;
        }

        public static async Task RefreshCommunityArtifactsCacheAsync(string communityID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<Artifact> items = null;

            if (FormatValue.NotEmptyValue(communityID))
            {
                if (checkCacheExists)
                {
                    items = MemcachedStore.Get<List<Artifact>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ARTIFACT_ITEMS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.NotNull(items) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    items = await GetCommunityArtifactsAsync(communityID, context, false);

                    if (items.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<Artifact>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ARTIFACT_ITEMS_FORMAT_KEY, communityID), items, context);
                    }
                }
            }
        }

        public static SpotlightItem SpotlightItemFromDb(SpotlightItemDb dbSpotlightItem, ILambdaContext context)
        {
            SpotlightItem spotlightItem = null;
            if (FormatValue.NotNull(dbSpotlightItem))
            {
                spotlightItem = new SpotlightItem()
                {
                    CampaignID = dbSpotlightItem.CampaignID,
                    CampaignName = dbSpotlightItem.CampaignName,
                    Description = dbSpotlightItem.Description,
                    ImageUrl = dbSpotlightItem.ImageUrl,
                    VideoUrl = dbSpotlightItem.VideoUrl,
                    DonateNowUrl = dbSpotlightItem.DonateNowUrl,
                    LearnMoreUrl = dbSpotlightItem.LearnMoreUrl,
                    Type = dbSpotlightItem.Type,
                    StatusState = dbSpotlightItem.StatusState,
                    HeadlineMessage = dbSpotlightItem.HeadlineMessage,
                    Runway = dbSpotlightItem.Runway,
                    OrganizationName = dbSpotlightItem.OrganizationName,
                    CommunityID = dbSpotlightItem.CommunityID,
                    SpotlightItemID = dbSpotlightItem.SpotlightItemID
                };
            }
            return spotlightItem;
        }

        public static async Task<List<SpotlightItem>> GetMemberSpotlightsAsync(List<string> communityMemberIDs, ILambdaContext context)
        {
            List<SpotlightItem> spotlightItems = new List<SpotlightItem>();

            if (FormatValue.NotNull(communityMemberIDs))
            {
                if (communityMemberIDs.Count > 0)
                {
                    foreach (string memberID in communityMemberIDs)
                    {
                        OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(memberID, context);
                        if (FormatValue.NotNull(dbOrg))
                        {
                            // campaigns for the organization
                            List<CampaignInfo> memberCampaigns = await CampaignOperation.GetCampaignsAsync(memberID, context);
                            CampaignInfo generalFund = await GetCampaignInfoList.GetOfferingInfoAsync(memberID, context);
                            if(FormatValue.NotNull(generalFund))
                            {
                                // add general fund as a campaign
                                memberCampaigns.Add(generalFund);
                            }

                            foreach (var item in memberCampaigns)
                            {
                                if (item.ShowCampaign && StatusStateType.StringToStatus(item.StatusState) == StatusStateType.Type.Running)
                                {
                                    // create a spotlight item
                                    SpotlightItem spotlightItem = new SpotlightItem()
                                    {
                                        CampaignID = item.QRCodeID,
                                        CampaignName = item.Campaign,
                                        Description = item.Description,
                                        ImageUrl = item.ImageUrl,
                                        VideoUrl = item.VideoUrl,
                                        DonateNowUrl = item.GiveNowTinyUrlShortCode,
                                        LearnMoreUrl = item.TinyUrlShortCode,
                                        Type = SpotlightItemType.TypeToString(SpotlightItemType.Type.Cause),
                                        StatusState = item.StatusState,
                                        Runway = GetAlias(context),
                                        OrganizationName = dbOrg.DisplayName,
                                        CommunityID = memberID,
                                        HeadlineMessage = item.TagLine
                                    };

                                    spotlightItems.Add(spotlightItem);
                                }
                            }
                        }
                    }
                }
            }

            return spotlightItems;
        }

        public static async Task AddCommunitySpotlightsAsync(string communityID, List<SpotlightItem> spotlightItems, ILambdaContext context, string qrcodeUrl="")
        {
            if (FormatValue.NotEmptyValue(communityID))
            {
                bool needRefresh = false;
                foreach (var spotlightItem in spotlightItems)
                {
                    SpotlightItemDb dbItem = null;
                    if (FormatValue.NotEmptyValue(spotlightItem.SpotlightItemID))
                    {
                        // does it exist in table already
                        dbItem = await DbCRUD<SpotlightItemDb>.ReadAsync(spotlightItem.SpotlightItemID, context);
                    }

                    if (FormatValue.IsNull(dbItem))
                    {
                        // not in table - let's add it
                        dbItem = new SpotlightItemDb()
                        {
                            SpotlightItemID = FormatValue.NewID(),
                            CampaignID = spotlightItem.CampaignID,
                            CampaignName = spotlightItem.CampaignName,
                            Description = spotlightItem.Description,
                            CommunityID = communityID,
                            CommunityType = DataModel.Model.CommunityType.TypeToString(DataModel.Model.CommunityType.Type.Community),
                            DonateNowUrl = spotlightItem.DonateNowUrl,
                            ImageUrl = spotlightItem.ImageUrl,
                            LearnMoreUrl = spotlightItem.LearnMoreUrl,
                            VideoUrl = spotlightItem.VideoUrl,
                            Type = spotlightItem.Type,
                            StatusState = spotlightItem.StatusState,
                            HeadlineMessage = spotlightItem.HeadlineMessage,
                            Runway = spotlightItem.Runway,
                            OrganizationName = spotlightItem.OrganizationName,
                            QRCodeUrl = qrcodeUrl
                        };

                        await DbCRUD<SpotlightItemDb>.CreateAsync(dbItem, context);
                        needRefresh = true;
                    }
                }

                if(needRefresh)
                {
                    // refresh cache
                    await RefreshCommunitySpotlightsCacheAsync(communityID, context, false);
                }
            }
        }

        public static async Task RemoveCommunitySpotlightsAsync(string communityID, List<string> communitySpotlightIDs, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(communityID))
            {
                foreach (string communitySpotlightID in communitySpotlightIDs)
                {
                    SpotlightItemDb dbItem = await DbCRUD<SpotlightItemDb>.ReadAsync(communitySpotlightID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<SpotlightItemDb>.DeleteAsync(communitySpotlightID, context);
                        await RefreshCommunitySpotlightsCacheAsync(communityID, context, false);
                    }
                }
            }
        }

        public static async Task<List<SpotlightItem>> GetCommunitySpotlightsAsync(string communityID, ILambdaContext context, bool useCache=true)
        {
            List<SpotlightItem> spotlightItems = null;

            if (FormatValue.NotEmptyValue(communityID))
            {
                if (useCache)
                {
                    spotlightItems = MemcachedStore.Get<List<SpotlightItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.IsNull(spotlightItems))
                {
                    spotlightItems = new List<SpotlightItem>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_CommunityID", new AttributeValue(communityID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SpotlightItem",
                        IndexName = "CommunityID-index",
                        KeyConditionExpression = "CommunityID = :v_CommunityID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SpotlightItemDb> spotlightDbs = DbCRUD<SpotlightItemDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(spotlightDbs))
                    {
                        await foreach (SpotlightItemDb spotlightDb in spotlightDbs)
                        {
                            SpotlightItem spotlightItem = SpotlightItemFromDb(spotlightDb, context);
                            if (FormatValue.NotNull(spotlightItem))
                            {
                                spotlightItems.Add(spotlightItem);
                            }
                        }

                        if (useCache)
                        {
                            if (spotlightItems.Count > 0)
                            {
                                MemcachedStore.AddOrUpdate<List<SpotlightItem>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), spotlightItems, context);
                            }
                        }
                    }
                }
            }
         
            return spotlightItems;
        }

        public static async Task RefreshCommunitySpotlightsCacheAsync(string communityID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<SpotlightItem> items = null;

            if (FormatValue.NotEmptyValue(communityID))
            {
                if (checkCacheExists)
                {
                    items = MemcachedStore.Get<List<SpotlightItem>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), context);
                }

                if (FormatValue.NotNull(items) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    items = await GetCommunitySpotlightsAsync(communityID, context, false);

                    if (items.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<SpotlightItem>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.SPOTLIGHT_ITEMS_FORMAT_KEY, communityID), items, context);
                    }
                }
            }
        }

        public static async Task<List<DataModel.Model.Community>> GetMemberCommunitiesAsync(string memberID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Community> communities = null;
            try
            {
                if (useCache)
                {
                    communities = MemcachedStore.Get<List<DataModel.Model.Community>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.MEMBER_COMMUNITIES_FORMAT_KEY, memberID), context);
                }

                if (FormatValue.IsNull(communities))
                {
                    communities = new List<DataModel.Model.Community>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_OrganizationID", new AttributeValue(memberID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "CommunityMember",
                        IndexName = "OrganizationID-index",
                        KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<CommunityMemberDb> membersDbs = DbCRUD<CommunityMemberDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(membersDbs))
                    {
                        await foreach (CommunityMemberDb memberDb in membersDbs)
                        {
                            DataModel.Model.Community community = await GetCommunityAsync(memberDb.CommunityID, context);
                            if (FormatValue.NotNull(community))
                            {
                                communities.Add(community);
                            }
                        }

                        if (useCache)
                        {
                            if (communities.Count > 0)
                            {
                                MemcachedStore.AddOrUpdate<List<DataModel.Model.Community>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.MEMBER_COMMUNITIES_FORMAT_KEY, memberID), communities, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetMemberCommunitiesAsync", ex, context);
                throw;
            }
            return communities;
        }

        public static async Task JoinCommunityAsync(string memberID, string communityID, ILambdaContext context)
        {
            try
            {
                JoinCommunityRequest joinRequest = new JoinCommunityRequest()
                {
                    CommunityID = communityID,
                    RequestorAccountID = memberID
                };

                var response = await InvokeAsync("scanpay_community_join_request", JsonConvert.SerializeObject(joinRequest), context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::JoinCommunityAsync", ex, context);
                throw;
            }
        }

        public static async Task UpdateMemberCommunitiesAsync(string memberID, List<string> communityIDs, ILambdaContext context)
        {
            List<string> existingIDs = new List<string>();
            try
            {
                List<DataModel.Model.Community> existingCommunities = await GetMemberCommunitiesAsync(memberID, context);

                // Existing list of strings
                foreach (var community in existingCommunities)
                {
                    if (FormatValue.NotEmptyValue(community.CommunityID))
                    {
                        existingIDs.Add(community.CommunityID);
                    }
                }

                // Strings in both lists (overlap) - no need to do anything
                var overlap = existingIDs.Intersect(communityIDs).ToList();

                // Strings only in the new list - join community
                var onlyInNew = communityIDs.Except(existingIDs).ToList();
                foreach (string communityID in onlyInNew)
                {
                    await JoinCommunityAsync(memberID, communityID, context);
                }

                // Strings only in the original list - remove from community
                var removedFromOriginal = existingIDs.Except(communityIDs).ToList();
                if (FormatValue.NotNull(removedFromOriginal) && removedFromOriginal.Count > 0)
                {
                    foreach (string communityID in removedFromOriginal)
                    {
                        await RemoveCommunityMemberAsync(communityID, memberID, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::UpdateMemberCommunitiesAsync", ex, context);
                throw;
            }
        }

        public static async Task<List<DataModel.Model.Community>> GetCommunitiesAsync(ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Community> communities = new List<DataModel.Model.Community>();
            try
            {
                string runway = GetAlias(context);

                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_Runway", new AttributeValue(runway));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Community",
                    IndexName = "Runway-index",
                    KeyConditionExpression = "Runway = :v_Runway",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<CommunityMemberDb> membersDbs = DbCRUD<CommunityMemberDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(membersDbs))
                {
                    await foreach (CommunityMemberDb memberDb in membersDbs)
                    {
                        DataModel.Model.Community community = await GetCommunityAsync(memberDb.CommunityID, context);
                        if (FormatValue.NotNull(community))
                        {
                            communities.Add(community);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetCommunitiesAsync", ex, context);
                throw;
            }
            return communities;
        }

        public static async Task<CommunityDashboardInfo> GetDashboardInfoAsync(string organizationID, ILambdaContext context)
        {
            CommunityDashboardInfo info = null;
            try
            {
                List<DataModel.Model.Community> communities = await GetCommunitiesAsync(organizationID, context);
                if (FormatValue.NotNull(communities) && communities.Count > 0)
                {
                    info = new CommunityDashboardInfo()
                    {
                        OrganizationID = organizationID,
                        Communities = communities
                    };

                    // get community members
                    foreach (var community in communities)
                    {
                        List<CommunityMember> members = await GetCommunityMembersAsync(community.CommunityID, context);
                        if (FormatValue.NotNull(members) && members.Count > 0)
                        {
                            if (!info.CommunityMembers.ContainsKey(community.CommunityID))
                            {
                                info.CommunityMembers.Add(community.CommunityID, members);
                            }
                        }
                    }

                }          
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CommunityOperation::GetDashboardInfo", ex, context);
                throw;
            }

            return info;
        }


    }
}
