using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Team.Model
{
    public class TeamOperation : BaseLambdaClass
    {
        public static DataModel.Model.Team TeamFromDb(TeamDb dbTeam, ILambdaContext context)
        {
            DataModel.Model.Team team = null;

            if (FormatValue.NotNull(dbTeam))
            {
                team = new DataModel.Model.Team()
                {
                    AccountID = dbTeam.AccountID,
                    CampaignID = dbTeam.CampaignID,
                    Code = dbTeam.Code,
                    CreateDate = dbTeam.CreateDate,
                    Message = dbTeam.Message,
                    Tagline = dbTeam.Tagline,
                    GoalAmount = dbTeam.GoalAmount,
                    LastUpdate = dbTeam.LastUpdate,
                    Name = dbTeam.Name,
                    Runway = dbTeam.Runway,
                    ShortCode = dbTeam.ShortCode,
                    TeamID = dbTeam.TeamID,
                    QRCodeUrl = dbTeam.QRCodeUrl,
                    CampaignName = dbTeam.CampaignName,
                    StatusState = dbTeam.StatusState,
                    CaptainAccountID = dbTeam.CaptainAccountID,
                    CaptainEmail = dbTeam.CaptainEmail,
                    CaptainName = dbTeam.CaptainName,
                    HasTargetGoal = dbTeam.HasTargetGoal,
                    CollectionResult = dbTeam.CollectionResult,
                    CallToActionButtons = dbTeam.CallToActionButtons,
                    SponsorAccountID = dbTeam.SponsorAccountID
                };
            }

            return team;
        }

        public static DataModel.Model.TeamMember TeamMemberFromDb(TeamMemberDb dbTeamMember, ILambdaContext context)
        {
            DataModel.Model.TeamMember teamMember = null;

            if (FormatValue.NotNull(dbTeamMember))
            {
                teamMember = new DataModel.Model.TeamMember()
                {
                    CreateDate = dbTeamMember.CreateDate,
                    MemberAccountID = dbTeamMember.MemberAccountID,
                    MemberEmail = dbTeamMember.MemberEmail,
                    LastUpdate = dbTeamMember.LastUpdate,
                    TeamCode = dbTeamMember.TeamCode,
                    TeamID = dbTeamMember.TeamID,
                    TeamMemberID = dbTeamMember.TeamMemberID,
                    ShortCode = dbTeamMember.ShortCode,
                    Code = dbTeamMember.Code,
                    Message = dbTeamMember.Message,
                    Runway = dbTeamMember.Runway,
                    Name = dbTeamMember.Name,
                    IsCaptain = dbTeamMember.IsCaptain,
                    QRCodeUrl = dbTeamMember.QRCodeUrl,
                    ProfileImageUrl = FormatValue.NotEmptyValue(dbTeamMember.ProfileImageUrl) ? dbTeamMember.ProfileImageUrl : S3FileLocation.DEFAULT_TEAM_MEMBER_IMAGE,
                    CollectionResult = dbTeamMember.CollectionResult,
                };
            }

            return teamMember;
        }

        public static async Task<string> GenerateCodeAsync(string prefix, string id, ILambdaContext context, int numberLength = 7)
        {
            string number = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                number = await DataOperation.GenerateUniqueNumberAsync(prefix, id, IDType.TypeToString(IDType.Type.Team), context, numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }

        public static async Task<List<DataModel.Model.Team>> GetTeamsAsync(string campaignID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Team> teams = null;
            try
            {
                if (FormatValue.NotEmptyValue(campaignID))
                {
                    if (useCache)
                    {
                        teams = MemcachedStore.Get<List<DataModel.Model.Team>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_TEAMS_FORMAT_KEY, campaignID), context);
                    }

                    if (FormatValue.IsNull(teams))
                    {
                        teams = new List<DataModel.Model.Team>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_CampaignID", new AttributeValue(campaignID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Team",
                            IndexName = "CampaignID-index",
                            KeyConditionExpression = "CampaignID = :v_CampaignID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<TeamDb> teamDbs = DbCRUD<TeamDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(teamDbs))
                        {
                            await foreach (TeamDb teamDb in teamDbs)
                            {
                                DataModel.Model.Team team = TeamFromDb(teamDb, context);
                                if (FormatValue.NotNull(team))
                                {
                                    teams.Add(team);
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(teams) && teams.Count > 0)
                                {
                                    // cache the teams
                                    MemcachedStore.AddOrUpdate<List<DataModel.Model.Team>>(MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_TEAMS_FORMAT_KEY, campaignID), teams, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetTeamsAsync", ex, context);
                throw;
            }
            return teams;
        }

        public static async Task<List<DataModel.Model.Team>> GetTeamsByAccountIDAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Team> teams = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        teams = MemcachedStore.Get<List<DataModel.Model.Team>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TEAMS_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(teams))
                    {
                        teams = new List<DataModel.Model.Team>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Team",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<TeamDb> teamDbs = DbCRUD<TeamDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(teamDbs))
                        {
                            await foreach (TeamDb teamDb in teamDbs)
                            {
                                DataModel.Model.Team team = TeamFromDb(teamDb, context);
                                if (FormatValue.NotNull(team))
                                {
                                    teams.Add(team);
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(teams) && teams.Count > 0)
                                {
                                    // cache the teams
                                    MemcachedStore.AddOrUpdate<List<DataModel.Model.Team>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TEAMS_FORMAT_KEY, accountID), teams, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetTeamsByAccountIDAsync", ex, context);
                throw;
            }
            return teams;
        }

        public static async Task<List<DataModel.Model.Team>> GetSponsoredTeamsAsync(string sponsorAccountID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Team> teams = null;
            try
            {
                if (FormatValue.NotEmptyValue(sponsorAccountID))
                {
                    if (useCache)
                    {
                        teams = MemcachedStore.Get<List<DataModel.Model.Team>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.SPONSOR_TEAMS_FORMAT_KEY, sponsorAccountID), context);
                    }

                    if (FormatValue.IsNull(teams))
                    {
                        teams = new List<DataModel.Model.Team>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_SponsorAccountID", new AttributeValue(sponsorAccountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Team",
                            IndexName = "SponsorAccountID-index",
                            KeyConditionExpression = "SponsorAccountID = :v_SponsorAccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<TeamDb> teamDbs = DbCRUD<TeamDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(teamDbs))
                        {
                            await foreach (TeamDb teamDb in teamDbs)
                            {
                                DataModel.Model.Team team = TeamFromDb(teamDb, context);
                                if (FormatValue.NotNull(team))
                                {
                                    teams.Add(team);
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(teams) && teams.Count > 0)
                                {
                                    // cache the teams
                                    MemcachedStore.AddOrUpdate<List<DataModel.Model.Team>>(MemcachedStore.GetCacheKey(MemcachedStore.SPONSOR_TEAMS_FORMAT_KEY, sponsorAccountID), teams, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetSponsoredTeamsAsync", ex, context);
                throw;
            }
            return teams;
        }

        public static async Task<DataModel.Model.Team> TeamExistsAsync(string campaignID, string name, ILambdaContext context)
        {
            List<DataModel.Model.Team> teams = await GetTeamsAsync(campaignID, context);
            return teams.Find(item => FormatValue.IsEqual(item.Name, name));
        }

        public static async Task<DataModel.Model.Team> SponsoredTeamExistsAsync(string sponsorAccountID, string name, ILambdaContext context)
        {
            List<DataModel.Model.Team> teams = await GetSponsoredTeamsAsync(sponsorAccountID, context);
            return teams.Find(item => FormatValue.IsEqual(item.Name, name));
        }


        public static async Task<string> CreateTeamTinyUrlShortCodeAsync(string organizationID, string campaignID, string teamID, string teamMemberID, ILambdaContext context)
        {
            string url = FormatValue.TeamUrl(organizationID, campaignID, teamID, teamMemberID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Team), teamID, context);
        }

        public static async Task<string> CreateSponsoredTeamTinyUrlShortCodeAsync(string sponsorAccountID, string organizationID, string campaignID, string teamID, ILambdaContext context)
        {
            string username = await AccountOperation.GetUsernameAsync(sponsorAccountID, context);
            string url = FormatValue.SponsoredTeamUrl(sponsorAccountID, username, organizationID, campaignID, teamID, "", context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.SponsorTeam), $"{teamID}-{sponsorAccountID}", context);
        }


        public static async Task<string> CreateTeamQRCodeAsync(string organizationID, string campaignID, string teamID, string teamMemberID, ILambdaContext context)
        {
            string teamQRCodeUrl = "";
            try
            {
                string shortCode = await CreateTeamTinyUrlShortCodeAsync(organizationID, campaignID, teamID, teamMemberID, context);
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
                        AccountID = organizationID,
                        Type = ImageType.TypeToString(ImageType.Type.TeamQRCode),
                        TypeID = teamID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        teamQRCodeUrl = attributes.Url;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::CreateTeamQRCodeAsync", ex, context);
                throw;
            }

            return teamQRCodeUrl;
        }

        public static async Task<string> CreateSponsoredTeamQRCodeAsync(string sponsorAccountID, string organizationID, string campaignID, string teamID, ILambdaContext context)
        {
            string teamQRCodeUrl = "";
            try
            {
                string shortCode = await CreateSponsoredTeamTinyUrlShortCodeAsync(sponsorAccountID, organizationID, campaignID, teamID, context);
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
                        AccountID = organizationID,
                        Type = ImageType.TypeToString(ImageType.Type.TeamQRCode),
                        TypeID = teamID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        teamQRCodeUrl = attributes.Url;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::CreateTeamQRCodeAsync", ex, context);
                throw;
            }

            return teamQRCodeUrl;
        }

        public static async Task<string> CreateTeamAsync(string organizationID, string campaignID, DataModel.Model.Team teamItem, ILambdaContext context)
        {
            string teamID = "";

            try
            {
                if (FormatValue.NotNull(teamItem))
                {
                    if (FormatValue.NotNull(await TeamExistsAsync(organizationID, teamItem.Name, context)))
                    {
                        throw ResponseStatusFactory.Conflict($"A team named {teamItem.Name} already exist!");
                    }
                    else
                    {
                        if(FormatValue.EmptyValue(teamItem.CaptainEmail))
                        {
                            throw ResponseStatusFactory.BadRequest($"A captain's email is required to form a team!");
                        }

                        teamID = FormatValue.NewID();
                        string imageUrl = S3FileLocation.DEFAULT_TEAM_IMAGE;
                        string tinyUrlShortCode = await CreateTeamTinyUrlShortCodeAsync(organizationID, organizationID, teamID, "", context);
                        string qrCodeUrl = await CreateTeamQRCodeAsync(organizationID, campaignID, teamID, "", context);
                        string captainAccountID = "";
                        if (FormatValue.NotEmptyValue(teamItem.CaptainEmail))
                        {
                            AccountInfo acctInfo = await AccountOperation.FindAccountByEmailAsync(teamItem.CaptainEmail, context, AccountType.TypeToString(AccountType.Type.Individual));
                            if(FormatValue.NotNull(acctInfo))
                            {
                                captainAccountID = acctInfo.AccountID;
                            }
                        }
                        TeamDb dbTeam = new TeamDb()
                        {
                            AccountID = organizationID,
                            CampaignID = campaignID,
                            CampaignName = FormatValue.EmptyValue(teamItem.CampaignName) ? await CampaignOperation.GetCampaignNameAsync(campaignID, context) : "",
                            TeamID = teamID,
                            Name = teamItem.Name,
                            Message = teamItem.Message,
                            Tagline = teamItem.Tagline,
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Created),
                            CreateDate = DateTime.UtcNow,
                            LastUpdate = DateTime.UtcNow,
                            QRCodeUrl = qrCodeUrl,
                            ShortCode = tinyUrlShortCode,
                            CaptainAccountID = teamItem.CaptainAccountID,
                            CaptainName = teamItem.CaptainName,
                            CaptainEmail = teamItem.CaptainEmail,
                            HasTargetGoal = teamItem.HasTargetGoal,
                            GoalAmount = teamItem.HasTargetGoal ? teamItem.GoalAmount : 0,
                            Runway = GetAlias(context),
                            Code = await GenerateCodeAsync("TM", teamID, context),
                        };

                        await DbCRUD<TeamDb>.CreateAsync(dbTeam, context);

                        // refresh the cache to reflect the newly added store
                        await RefreshTeamCacheAsync(campaignID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::CreateTeamAsync", ex, context);
                throw;
            }
            return teamID;
        }

        public static async Task<string> CreateSponsoredTeamAsync(string sponsorAccountID, string campaignID, DataModel.Model.Team teamItem, ILambdaContext context)
        {
            string teamID = "";

            try
            {
                if (FormatValue.NotNull(teamItem))
                {
                    if (FormatValue.NotNull(await SponsoredTeamExistsAsync(sponsorAccountID, teamItem.Name, context)))
                    {
                        throw ResponseStatusFactory.Conflict($"A team named {teamItem.Name} already exist!");
                    }
                    else
                    {
                        CampaignInfo campaignInfo = await CampaignOperation.GetCampaignByIDAsync(campaignID, context);
                        if (FormatValue.IsNull(campaignInfo))
                        {
                            throw ResponseStatusFactory.NotFound($"Campaign with ID {campaignID} not found.");
                        }

                        // make sponsor the captain by default
                        teamID = FormatValue.NewID();
                        string imageUrl = S3FileLocation.DEFAULT_TEAM_IMAGE;
                        string tinyUrlShortCode = await CreateSponsoredTeamTinyUrlShortCodeAsync(sponsorAccountID, campaignInfo.OwnerID, campaignID, teamID, context);
                        string qrCodeUrl = await CreateSponsoredTeamQRCodeAsync(sponsorAccountID, campaignInfo.OwnerID, campaignID, teamID, context);
                        string captainAccountID = sponsorAccountID;

                        string captainName = await AccountOperation.GetAccountNameAsync(sponsorAccountID, context);
                        if (FormatValue.EmptyValue(captainName.Trim()))
                        {
                            captainName = await AccountOperation.GetUsernameAsync(sponsorAccountID, context);   
                        }

                        TeamDb dbTeam = new TeamDb()
                        {
                            AccountID = campaignInfo.OwnerID,
                            CampaignID = campaignID,
                            CampaignName = FormatValue.EmptyValue(teamItem.CampaignName) ? await CampaignOperation.GetCampaignNameAsync(campaignID, context) : "",
                            TeamID = teamID,
                            Name = teamItem.Name,
                            Message = teamItem.Message,
                            Tagline = teamItem.Tagline,
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Created),
                            CreateDate = DateTime.UtcNow,
                            LastUpdate = DateTime.UtcNow,
                            QRCodeUrl = qrCodeUrl,
                            ShortCode = tinyUrlShortCode,
                            CaptainAccountID = captainAccountID,
                            CaptainName = captainName,
                            CaptainEmail = await AccountOperation.GetEmailAsync(sponsorAccountID, context),
                            HasTargetGoal = teamItem.HasTargetGoal,
                            GoalAmount = teamItem.HasTargetGoal ? teamItem.GoalAmount : 0,
                            Runway = GetAlias(context),
                            Code = await GenerateCodeAsync("TM", teamID, context),
                            SponsorAccountID = sponsorAccountID
                        };

                        await DbCRUD<TeamDb>.CreateAsync(dbTeam, context);

                        // refresh the cache to reflect the newly added store
                        await RefreshSponsoredTeamCacheAsync(sponsorAccountID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::CreateTeamAsync", ex, context);
                throw;
            }
            return teamID;
        }

        public static async Task RefreshTeamCacheAsync(string campaignID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<DataModel.Model.Team> teams = null;

            if (FormatValue.NotEmptyValue(campaignID))
            {
                if (checkCacheExists)
                {
                    teams = MemcachedStore.Get<List<DataModel.Model.Team>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.CAMPAIGN_TEAMS_FORMAT_KEY, campaignID), context);
                }

                if (FormatValue.NotNull(teams) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    teams = await GetTeamsAsync(campaignID, context, false);

                    if (teams.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DataModel.Model.Team>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.CAMPAIGN_TEAMS_FORMAT_KEY, campaignID), teams, context);
                    }
                }
            }
        }

        public static async Task RefreshSponsoredTeamCacheAsync(string sponsorAccountID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<DataModel.Model.Team> teams = null;

            if (FormatValue.NotEmptyValue(sponsorAccountID))
            {
                if (checkCacheExists)
                {
                    teams = MemcachedStore.Get<List<DataModel.Model.Team>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.SPONSOR_TEAMS_FORMAT_KEY, sponsorAccountID), context);
                }

                if (FormatValue.NotNull(teams) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    teams = await GetSponsoredTeamsAsync(sponsorAccountID, context, false);

                    if (teams.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DataModel.Model.Team>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.SPONSOR_TEAMS_FORMAT_KEY, sponsorAccountID), teams, context);
                    }
                }
            }
        }

        public static async Task RemoveTeamAsync(string campaignID, string teamID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(teamID))
                {
                    DataModel.Model.Team team = await GetTeamAsync(campaignID, teamID, context);
                    if (FormatValue.NotNull(team))
                    {
                        // remove it from dbase
                        await DbCRUD<TeamDb>.DeleteAsync(team.TeamID, context);

                        // refresh cache
                        await RefreshTeamCacheAsync(campaignID, context, false);

                        // remove all team members
                        List<TeamMember> teamMembers = await GetTeamMembersAsync(team.TeamID, context, false);
                        if (FormatValue.NotNull(teamMembers) && teamMembers.Count > 0)
                        {
                            foreach (TeamMember teamMember in teamMembers)
                            {
                                await DbCRUD<TeamMemberDb>.DeleteAsync(teamMember.TeamMemberID, context);
                            }

                            // refresh cache
                            await RefreshTeamMemberCacheAsync(team.TeamID, context, false);

                            // refresh individual teams cache
                            foreach (TeamMember teamMember in teamMembers)
                            { 
                                await RefreshIndividualTeamsCacheAsync(teamMember.MemberEmail, context, false);
                            }
                        }

                        // the removed team was owned by a sponsor - need to make sponsor cache is refresh as well
                        if(FormatValue.NotEmptyValue(team.SponsorAccountID))
                        {
                            await RefreshSponsoredTeamCacheAsync(team.SponsorAccountID, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::RemoveTeamAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveSponsoredTeamAsync(string sponsorAccountID, string teamID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(teamID))
                {
                    DataModel.Model.Team team = await GetSponsoredTeamAsync(sponsorAccountID, teamID, context);
                    if (FormatValue.NotNull(team))
                    {
                        // remove it from dbase
                        await DbCRUD<TeamDb>.DeleteAsync(team.TeamID, context);

                        // refresh sponsor cache
                        await RefreshSponsoredTeamCacheAsync(sponsorAccountID, context, false);

                        // refresh campaign cache
                        await RefreshTeamCacheAsync(team.CampaignID, context, false);

                        // remove all team members
                        List<TeamMember> teamMembers = await GetTeamMembersAsync(team.TeamID, context, false);
                        if (FormatValue.NotNull(teamMembers) && teamMembers.Count > 0)
                        {
                            foreach (TeamMember teamMember in teamMembers)
                            {
                                await DbCRUD<TeamMemberDb>.DeleteAsync(teamMember.TeamMemberID, context);
                            }

                            // refresh cache
                            await RefreshTeamMemberCacheAsync(team.TeamID, context, false);

                            // refresh individual teams cache
                            foreach (TeamMember teamMember in teamMembers)
                            {
                                await RefreshIndividualTeamsCacheAsync(teamMember.MemberEmail, context, false);
                            }
                        }

                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::RemoveTeamAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveTeamMemberAsync(string accountID, string teamID, string memberID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(memberID))
                {
                    TeamMemberDb dbMember = await DbCRUD<TeamMemberDb>.ReadAsync(memberID, context);
                    if (FormatValue.NotNull(dbMember))
                    {
                        // remove it from dbase
                        await DbCRUD<TeamMemberDb>.DeleteAsync(memberID, context);

                        // refresh cache
                        await RefreshTeamMemberCacheAsync(teamID, context, false);

                        // refresh cache
                        await RefreshIndividualTeamsCacheAsync(dbMember.MemberEmail, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::RemoveTeamMemberAsync", ex, context);
                throw;
            }
        }


        public static async Task<DataModel.Model.Team> GetTeamAsync(string campaignID, string teamID, ILambdaContext context)
        {
            DataModel.Model.Team team = null;
            try
            {
                List<DataModel.Model.Team> teams = await GetTeamsAsync(campaignID, context);
                if (FormatValue.NotNull(teams))
                {
                    team = teams.Find(item => FormatValue.IsEqual(item.TeamID, teamID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetTeamAsync", ex, context);
                throw;
            }

            return team;
        }

        public static async Task<DataModel.Model.Team> GetSponsoredTeamAsync(string sponsorAccountID, string teamID, ILambdaContext context)
        {
            DataModel.Model.Team team = null;
            try
            {
                List<DataModel.Model.Team> teams = await GetSponsoredTeamsAsync(sponsorAccountID, context);
                if (FormatValue.NotNull(teams))
                {
                    team = teams.Find(item => FormatValue.IsEqual(item.TeamID, teamID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetSponsoredTeamAsync", ex, context);
                throw;
            }

            return team;
        }


        public static async Task UpdateTeamAsync(string campaignID, string teamID, DataModel.Model.Team teamItem, ILambdaContext context)
        {
            try
            {
                TeamDb dbTeam = await DbCRUD<TeamDb>.ReadAsync(teamID, context);
                if (FormatValue.NotNull(dbTeam))
                {
                    if (FormatValue.NotNull(teamItem))
                    {
                        string runway = GetAlias(context);
                        if (FormatValue.NotEmptyValue(campaignID))
                        {
                            string campaignName = FormatValue.NotEmptyValue(campaignID) ? await CampaignOperation.GetCampaignNameAsync(campaignID, context) : "";

                            await DbCRUD<TeamDb>.UpdateAsync(teamID, context, put: () => new TeamDb
                            {
                                Name = FormatValue.NotEmptyValue(teamItem.Name) ? teamItem.Name : dbTeam.Name,
                                Tagline = FormatValue.NotEmptyValue(teamItem.Tagline) ? teamItem.Tagline : dbTeam.Tagline,
                                CampaignID = FormatValue.NotEmptyValue(campaignID) ? campaignID : dbTeam.CampaignID,
                                CampaignName = campaignName,
                                CaptainAccountID = FormatValue.NotEmptyValue(teamItem.CaptainAccountID) ? teamItem.CaptainAccountID : dbTeam.CaptainAccountID,
                                CaptainEmail = FormatValue.NotEmptyValue(teamItem.CaptainEmail) ? teamItem.CaptainEmail : dbTeam.CaptainEmail,
                                CaptainName = FormatValue.NotEmptyValue(teamItem.CaptainName) ? teamItem.CaptainName : dbTeam.CaptainName,
                                HasTargetGoal = teamItem.HasTargetGoal,
                                GoalAmount = teamItem.HasTargetGoal ? (teamItem.GoalAmount > 0 ? teamItem.GoalAmount : dbTeam.GoalAmount) : 0,
                                Message = FormatValue.NotEmptyValue(teamItem.Message) ? teamItem.Message : dbTeam.Message,
                                LastUpdate = DefaultValue.UtcNow(),
                                Runway = FormatValue.EmptyValue(dbTeam.Runway) ? runway : dbTeam.Runway,
                                StatusState = FormatValue.NotEmptyValue(teamItem.StatusState) ? teamItem.StatusState : dbTeam.StatusState
                            });

                            await RefreshTeamCacheAsync(campaignID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::UpdateTeamAsync", ex, context);
                throw;
            }
        }

        public static async Task UpdateSponsoredTeamAsync(string sponsorAccountID, string teamID, DataModel.Model.Team teamItem, ILambdaContext context)
        {
            try
            {
                TeamDb dbTeam = await DbCRUD<TeamDb>.ReadAsync(teamID, context);
                if (FormatValue.NotNull(dbTeam))
                {
                    if (FormatValue.NotNull(teamItem))
                    {
                        string runway = GetAlias(context);
                        if (FormatValue.NotEmptyValue(sponsorAccountID))
                        {
                            await DbCRUD<TeamDb>.UpdateAsync(teamID, context, put: () => new TeamDb
                            {
                                Name = FormatValue.NotEmptyValue(teamItem.Name) ? teamItem.Name : dbTeam.Name,
                                Tagline = FormatValue.NotEmptyValue(teamItem.Tagline) ? teamItem.Tagline : dbTeam.Tagline,
                                CaptainAccountID = FormatValue.NotEmptyValue(teamItem.CaptainAccountID) ? teamItem.CaptainAccountID : dbTeam.CaptainAccountID,
                                CaptainEmail = FormatValue.NotEmptyValue(teamItem.CaptainEmail) ? teamItem.CaptainEmail : dbTeam.CaptainEmail,
                                CaptainName = FormatValue.NotEmptyValue(teamItem.CaptainName) ? teamItem.CaptainName : dbTeam.CaptainName,
                                HasTargetGoal = teamItem.HasTargetGoal,
                                GoalAmount = teamItem.HasTargetGoal ? (teamItem.GoalAmount > 0 ? teamItem.GoalAmount : dbTeam.GoalAmount) : 0,
                                Message = FormatValue.NotEmptyValue(teamItem.Message) ? teamItem.Message : dbTeam.Message,
                                LastUpdate = DefaultValue.UtcNow(),
                                Runway = FormatValue.EmptyValue(dbTeam.Runway) ? runway : dbTeam.Runway,
                                StatusState = FormatValue.NotEmptyValue(teamItem.StatusState) ? teamItem.StatusState : dbTeam.StatusState,
                            });

                            await RefreshSponsoredTeamCacheAsync(sponsorAccountID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::UpdateSponsoredTeamAsync", ex, context);
                throw;
            }
        }

        public static async Task<List<TeamMember>> GetTeamMembersAsync(string teamID, ILambdaContext context, bool useCache = true)
        {
            List<TeamMember> teamMembers = null;
            try
            {
                if (FormatValue.NotEmptyValue(teamID))
                {
                    if (useCache)
                    {
                        teamMembers = MemcachedStore.Get<List<TeamMember>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.TEAM_MEMBERS_FORMAT_KEY, teamID), context);
                    }

                    if (FormatValue.IsNull(teamMembers))
                    {
                        teamMembers = new List<TeamMember>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_TeamID", new AttributeValue(teamID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "TeamMember",
                            IndexName = "TeamID-index",
                            KeyConditionExpression = "TeamID = :v_TeamID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<TeamMemberDb> teamMemberDbs = DbCRUD<TeamMemberDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(teamMemberDbs))
                        {
                            TeamDb dbTeam = await DbCRUD<TeamDb>.ReadAsync(teamID, context);
                            if (FormatValue.NotNull(dbTeam))
                            {
                                await foreach (TeamMemberDb teamMemberDb in teamMemberDbs)
                                {
                                    TeamMember teamMember = TeamMemberFromDb(teamMemberDb, context);
                                    if (FormatValue.NotNull(teamMember))
                                    {
                                        // make it backward compatible 
                                        if (FormatValue.EmptyValue(teamMember.QRCodeUrl))
                                        {
                                            // generate it
                                            teamMember.QRCodeUrl = await CreateTeamMemberQRCodeAsync(dbTeam.AccountID, dbTeam.CampaignID, teamID, teamMember.TeamMemberID, context);

                                            // update the db
                                            await DbCRUD<TeamMemberDb>.UpdateAsync(teamMember.TeamMemberID, context, put: () => new TeamMemberDb
                                            {
                                                QRCodeUrl = teamMember.QRCodeUrl,
                                                LastUpdate = DefaultValue.UtcNow()
                                            });
                                        }

                                        // add to the list
                                        teamMembers.Add(teamMember);
                                    }
                                }

                                if (useCache)
                                {
                                    if (FormatValue.NotNull(teamMembers) && teamMembers.Count > 0)
                                    {
                                        // cache the teams
                                        MemcachedStore.AddOrUpdate<List<TeamMember>>(MemcachedStore.GetCacheKey(MemcachedStore.TEAM_MEMBERS_FORMAT_KEY, teamID), teamMembers, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetTeamMembersAsync", ex, context);
                throw;
            }
            return teamMembers;
        }

        public static async Task<TeamMember> GetTeamMemberAsync(string teamID, string memberID, ILambdaContext context, bool useCache = true)
        {
            TeamMember teamMember = null;
            try
            {
                if (FormatValue.NotEmptyValue(memberID))
                {
                    List<TeamMember> teamMembers = await GetTeamMembersAsync(teamID, context, useCache);
                    if (FormatValue.NotNull(teamMembers))
                    {
                        teamMember = teamMembers.Find(item => FormatValue.IsEqual(item.TeamMemberID, memberID));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetTeamMemberAsync", ex, context);
                throw;
            }

            return teamMember;
        }


        public static async Task<DataModel.Model.TeamMember> TeamMemberExistsAsync(string teamID, string memberEmail, ILambdaContext context)
        {
            List<TeamMember> teamMembers = await GetTeamMembersAsync(teamID, context);
            return  teamMembers.Find(item => FormatValue.IsEqual(item.MemberEmail, memberEmail));
        }

        public static async Task<string> CreateTeamMemberTinyUrlShortCodeAsync(string organizationID, string campaignID, string teamID, string memberID, ILambdaContext context)
        {
            string url = FormatValue.TeamMemberUrl(organizationID, campaignID, teamID, memberID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.TeamMember), teamID, context);
        }

        public static async Task<string> CreateTeamMemberQRCodeAsync(string organizationID, string campaignID, string teamID, string memberID, ILambdaContext context)
        {
            string teamMemberQRCodeUrl = "";
            try
            {
                string shortCode = await CreateTeamMemberTinyUrlShortCodeAsync(organizationID, campaignID, teamID, memberID, context);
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
                        AccountID = organizationID,
                        Type = ImageType.TypeToString(ImageType.Type.TeamMemberQRCode),
                        TypeID = memberID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        teamMemberQRCodeUrl = attributes.Url;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::CreateTeamQRCodeAsync", ex, context);
                throw;
            }

            return teamMemberQRCodeUrl;
        }

        public static async Task<string> AddTeamMemberAsync(string teamID, string email, string name, string message, string profileImage, ILambdaContext context, bool isCaptain=false)
        {
            string teamMemberID = "";
            if (FormatValue.NotEmptyValue(teamID))
            {
                string memberAccountID = "";
                    
                AccountInfo info = await AccountOperation.FindAccountByEmailAsync(email, context, AccountType.TypeToString(AccountType.Type.Individual));
                if(FormatValue.NotNull(info))
                {
                    memberAccountID = info.AccountID;
                }

                List<TeamMember> members = await GetTeamMembersAsync(teamID, context);
                if (FormatValue.NotNull(members))
                {
                    TeamMember member = members.Find(item => FormatValue.IsEqual(item.MemberEmail, email));
                    if (FormatValue.NotNull(member))
                    {
                        throw ResponseStatusFactory.BadRequest($"Email {email} is already a member of the team!");
                    }
                }

                TeamDb dbTeam = await DbCRUD<TeamDb>.ReadAsync(teamID, context);
                if (FormatValue.NotNull(dbTeam))
                {
                    string profileImageUrl = "";

                    teamMemberID = FormatValue.NewID();

                    if (FormatValue.NotEmptyValue(profileImage))
                    {
                        // upload it
                        UploadImageRequest requestUpload = new UploadImageRequest()
                        {
                            AccountID = AppConfigSettings.MASTER_ACCOUNT_ID,
                            Type = ImageType.TypeToString(ImageType.Type.MemberProfile),
                            TypeID = teamMemberID,
                            Image = profileImage,
                        };

                        ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                        if (FormatValue.NotNull(attributes))
                        {
                            profileImageUrl = attributes.Url;
                        }
                    }

                    teamMemberID = FormatValue.NewID();
                    string tinyUrlShortCode = await CreateTeamMemberTinyUrlShortCodeAsync(dbTeam.AccountID, dbTeam.CampaignID, teamID, teamMemberID, context);
                    string qrCodeUrl = await CreateTeamMemberQRCodeAsync(dbTeam.AccountID, dbTeam.CampaignID, teamID, teamMemberID, context);
                    TeamMemberDb dbTeamMember = new TeamMemberDb()
                    {
                        TeamMemberID = teamMemberID,
                        TeamID = teamID,
                        MemberAccountID = memberAccountID,
                        MemberEmail = email,
                        CreateDate = DateTime.UtcNow,
                        LastUpdate = DateTime.UtcNow,
                        ShortCode = tinyUrlShortCode,
                        Code = await GenerateCodeAsync("TR", teamMemberID, context),
                        Runway = GetAlias(context),
                        TeamCode = dbTeam.Code,
                        Message = message,
                        Name = name,
                        IsCaptain = isCaptain,
                        QRCodeUrl = qrCodeUrl,
                        ProfileImageUrl = FormatValue.EmptyValue(profileImageUrl) ? S3FileLocation.DEFAULT_TEAM_MEMBER_IMAGE : profileImageUrl,
                    };
                    await DbCRUD<TeamMemberDb>.CreateAsync(dbTeamMember, context);
                    await RefreshTeamMemberCacheAsync(teamID, context, false);
                    await RefreshIndividualTeamsCacheAsync(email, context, false);
                }
            }
            else
            {
                throw ResponseStatusFactory.BadRequest("Team ID is required to add a team member.");
            }

            return teamMemberID;
        }

        public static async Task RefreshTeamMemberCacheAsync(string teamID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<TeamMember> teamMembers = null;

            if (FormatValue.NotEmptyValue(teamID))
            {
                if (checkCacheExists)
                {
                    teamMembers = MemcachedStore.Get<List<TeamMember>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.TEAM_MEMBERS_FORMAT_KEY, teamID), context);
                }

                if (FormatValue.NotNull(teamMembers) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    teamMembers = await GetTeamMembersAsync(teamID, context, false);

                    if (teamMembers.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<TeamMember>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.TEAM_MEMBERS_FORMAT_KEY, teamID), teamMembers, context);
                    }
                }
            }
        }

        public static async Task<List<DataModel.Model.Team>> GetIndividualTeamsAsync(string individualID, ILambdaContext context, bool useCache = true)
        {
            List <DataModel.Model.Team> teams = null;
            try
            {
                if (FormatValue.NotEmptyValue(individualID))
                {
                    if (useCache)
                    {
                        teams = MemcachedStore.Get<List<DataModel.Model.Team>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.INDIVIDUAL_TEAMS_FORMAT_KEY, individualID), context);
                    }

                    if (FormatValue.IsNull(teams))
                    {
                        teams = new List<DataModel.Model.Team>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_IndividualID", new AttributeValue(individualID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "TeamMember",
                            IndexName = "IndividualID-index",
                            KeyConditionExpression = "IndividualID = :v_IndividualID",
                            ExpressionAttributeValues = attrValues
                        };

                        List<TeamMember> memberTeams = new List<TeamMember>();
                        IAsyncEnumerable<TeamMemberDb> teamMemberDbs = DbCRUD<TeamMemberDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(teamMemberDbs))
                        {
                            await foreach (TeamMemberDb teamMemberDb in teamMemberDbs)
                            {
                                TeamMember teamMember = TeamMemberFromDb(teamMemberDb, context);
                                if (FormatValue.NotNull(teamMember))
                                {
                                    memberTeams.Add(teamMember);
                                }
                            }

                            if (FormatValue.NotNull(memberTeams) && memberTeams.Count > 0)
                            {
                                // get the teams for the individual
                                foreach (TeamMember teamMember in memberTeams)
                                {
                                    TeamDb dbTeam = await DbCRUD<TeamDb>.ReadAsync(teamMember.TeamID, context);
                                    if (FormatValue.NotNull(dbTeam))
                                    {
                                        DataModel.Model.Team team = TeamFromDb(dbTeam, context);
                                        if (FormatValue.NotNull(team))
                                        {
                                            teams.Add(team);
                                        }
                                    }
                                }

                                if (useCache)
                                {
                                    if( FormatValue.NotNull(teams) && teams.Count > 0)
                                    {
                                        // cache the teams
                                        MemcachedStore.AddOrUpdate<List<DataModel.Model.Team>>(MemcachedStore.GetCacheKey(MemcachedStore.INDIVIDUAL_TEAMS_FORMAT_KEY, individualID), teams, context);
                                    }
                                }
                            }
                        }
                    }
                }
                else 
                {
                    throw ResponseStatusFactory.BadRequest("Individual Account ID or Email is required to get teams that a member belongs to!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::GetIndividualTeamsAsync", ex, context);
                throw;
            }

            return teams;
        }

        public static async Task RefreshIndividualTeamsCacheAsync(string individualID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<DataModel.Model.Team> teams = null;

            if (FormatValue.NotEmptyValue(individualID))
            {
                if (checkCacheExists)
                {
                    teams = MemcachedStore.Get<List< DataModel.Model.Team>> (
                        MemcachedStore.GetCacheKey(MemcachedStore.INDIVIDUAL_TEAMS_FORMAT_KEY, individualID), context);
                }

                if (FormatValue.NotNull(teams) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    teams = await GetIndividualTeamsAsync(individualID, context, false);

                    if (teams.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DataModel.Model.Team>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.INDIVIDUAL_TEAMS_FORMAT_KEY, individualID), teams, context);
                    }
                }
            }
        }

        public static async Task UpdateTeamMemberAsync(string teamID, string memberID, TeamMember teamMemberItem, ILambdaContext context)
        {
            try
            {
                TeamMemberDb dbTeamMember = await DbCRUD<TeamMemberDb>.ReadAsync(memberID, context);
                if (FormatValue.NotNull(dbTeamMember))
                {
                    string profileImageUrl = "";
                    if (FormatValue.NotEmptyValue(teamMemberItem.ProfileImage))
                    {
                        // upload it
                        UploadImageRequest requestUpload = new UploadImageRequest()
                        {
                            AccountID = AppConfigSettings.MASTER_ACCOUNT_ID,
                            Type = ImageType.TypeToString(ImageType.Type.MemberProfile),
                            TypeID = memberID,
                            Image = teamMemberItem.ProfileImage,
                        };

                        ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                        if (FormatValue.NotNull(attributes))
                        {
                            profileImageUrl = attributes.Url;
                        }
                    }

                    if (FormatValue.NotNull(teamMemberItem))
                    {
                        string runway = GetAlias(context);
                        await DbCRUD<TeamMemberDb>.UpdateAsync(memberID, context, put: () => new TeamMemberDb
                        {
                            LastUpdate = DefaultValue.UtcNow(),
                            Code = FormatValue.NotEmptyValue(teamMemberItem.Code) ? teamMemberItem.Code : dbTeamMember.Code,
                            Message = FormatValue.NotEmptyValue(teamMemberItem.Message) ? teamMemberItem.Message : dbTeamMember.Message,
                            Name = FormatValue.NotEmptyValue(teamMemberItem.Name) ? teamMemberItem.Name : dbTeamMember.Name,
                            ShortCode = FormatValue.NotEmptyValue(teamMemberItem.ShortCode) ? teamMemberItem.ShortCode : dbTeamMember.ShortCode,
                            TeamCode = FormatValue.NotEmptyValue(teamMemberItem.TeamCode) ? teamMemberItem.TeamCode : dbTeamMember.TeamCode,
                            ProfileImageUrl = FormatValue.NotEmptyValue(profileImageUrl) ? profileImageUrl : dbTeamMember.ProfileImageUrl
                        });
                    }

                    await RefreshTeamMemberCacheAsync(teamID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TeamOperation::UpdateTeamMemberAsync", ex, context);
                throw;
            }
        }

        public static async Task<Dictionary<string, List<TeamMember>>> GetTeamMembersAsync(List<DataModel.Model.Team> teams, ILambdaContext context)
        {
            Dictionary<string, List<TeamMember>> teamMembers = new Dictionary<string, List<TeamMember>>();
            if (FormatValue.NotNull(teams) && teams.Count > 0)
            {
                foreach (DataModel.Model.Team team in teams)
                {
                    if (FormatValue.NotEmptyValue(team.TeamID))
                    {
                        List<TeamMember> members = await GetTeamMembersAsync(team.TeamID, context);
                        if (FormatValue.NotNull(members) && members.Count > 0)
                        {
                            teamMembers.Add(team.TeamID, members);
                        }
                    }
                }
            }
            return teamMembers;
        }

    }
}
