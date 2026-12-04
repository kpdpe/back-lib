using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Journal.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using TransactionStatus = ScanPay.DataModel.Model.TransactionStatus;

namespace ScanPay.Referral.Model
{
    public class ReferralOperation : BaseLambdaClass
    {
        public static async Task<DataModel.Model.Referral> ReferralFromDbAsync(ReferralAttributionDb dbReferral, ILambdaContext context)
        {
            DataModel.Model.Referral referral = null;

            if (FormatValue.NotNull(dbReferral))
            {
                if (FormatValue.EmptyValue(dbReferral.Subscription))
                {
                    // try to get subscription info from account table if not in referral attribution table
                    AccountDb dbAccount = DbCRUD<AccountDb>.ReadAsync(dbReferral.RefereeID, context).Result;
                    if (FormatValue.NotNull(dbAccount))
                    {
                        dbReferral.Subscription = dbAccount.SubscriptionInfo?.Subscription;
                    }

                    // update the referral attribution table with subscription info for future use
                    await DbCRUD<ReferralAttributionDb>.UpdateAsync(dbReferral, context);
                }

                string programName = dbReferral.ProgramName;
                string programCode = dbReferral.ProgramCode;
                string organizationName = dbReferral.RefereeName;

                bool needUpdate = false;
                if (FormatValue.EmptyValue(organizationName))
                {
                    OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(dbReferral.RefereeID, context);
                    if (FormatValue.NotNull(dbOrg))
                    {
                        organizationName = dbOrg.DisplayName;
                        needUpdate = true;
                    }
                }

                if (FormatValue.EmptyValue(programName) || FormatValue.EmptyValue(programCode))
                {
                    ReferralProgramDb dbRef = await DbCRUD<ReferralProgramDb>.ReadAsync(dbReferral.ProgramID, context);
                    if (FormatValue.NotNull(dbRef))
                    {
                        if (FormatValue.EmptyValue(programName))
                        {
                            programName = dbRef.Name;
                            needUpdate = true;
                        }

                        if (FormatValue.EmptyValue(programCode))
                        {
                            programCode = dbRef.ProgramCode;
                            needUpdate = true;
                        }
                    }
                }

                if (!needUpdate)
                {
                    await DbCRUD<ReferralAttributionDb>.UpdateAsync(dbReferral.RefereeID, context, put: () =>
                        new ReferralAttributionDb
                        {
                            ProgramCode = programCode,
                            ProgramName = programName,
                            RefereeName = organizationName,
                        });
                }

                referral = new DataModel.Model.Referral()
                {
                    RefereeID = dbReferral.RefereeID,
                    ReferrerID = dbReferral.ReferrerID,
                    CreateDate = dbReferral.CreateDate,
                    LastUpdate = dbReferral.LastUpdate,
                    ProgramID = dbReferral.ProgramID,
                    ProgramName = programName,
                    ProgramCode = programCode,
                    ReferralCode = dbReferral.ReferralCode,
                    RefereeName = organizationName,
                    Subscription = dbReferral.Subscription
                };
            }

            return referral;
        }

        public static async Task<List<DataModel.Model.Referral>> GetReferralsAsync(string referrerID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Referral> referrals = null;
            try
            {
                if (FormatValue.NotEmptyValue(referrerID))
                {
                    if (useCache)
                    {
                        referrals = MemcachedStore.Get<List<DataModel.Model.Referral>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.REFERRALS_FORMAT_KEY, referrerID), context);
                    }

                    if (FormatValue.IsNull(referrals))
                    {
                        referrals = new List<DataModel.Model.Referral>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_ReferrerID", new AttributeValue(referrerID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "ReferralAttribution",
                            IndexName = "ReferrerID-index",
                            KeyConditionExpression = "ReferrerID = :v_ReferrerID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<ReferralAttributionDb> referralDbs = DbCRUD<ReferralAttributionDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(referralDbs))
                        {
                            await foreach (ReferralAttributionDb referralDb in referralDbs)
                            {
                                DataModel.Model.Referral referral = await ReferralFromDbAsync(referralDb, context);
                                referrals.Add(referral);
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(referrals))
                                {
                                    if (referrals.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<DataModel.Model.Referral>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.REFERRALS_FORMAT_KEY, referrerID), referrals, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GetReferrals", ex, context);
                throw;
            }
            return referrals;
        }

        public static async Task<bool> ReferralExistsAsync(string referrerID, string refereeID, ILambdaContext context)
        {
            // 1 referrer per 1 referee 
            List<DataModel.Model.Referral> referrals = await GetReferralsAsync(referrerID, context);
            DataModel.Model.Referral referral = referrals.Find(item => FormatValue.IsEqual(item.RefereeID, refereeID));
            return FormatValue.NotNull(referral);
        }

        public static async Task<string> CreateReferralAsync(CreateReferralRequest createRequest, ILambdaContext context)
        {
            string referralID = "";
            try
            {
                if (FormatValue.NotNull(createRequest))
                {
                    if (!await ReferralExistsAsync(createRequest.ReferrerID, createRequest.RefereeID, context))
                    {
                        string programName = "";
                        string programCode = "";
                        if (FormatValue.NotEmptyValue(createRequest.ProgramID))
                        {
                            ReferralProgramDb dbReferralProgram = await DbCRUD<ReferralProgramDb>.ReadAsync(createRequest.ProgramID, context);
                            if (FormatValue.NotNull(dbReferralProgram))
                            {
                                programName = dbReferralProgram.Name;
                                programCode = dbReferralProgram.ProgramCode;
                            }
                        }

                        string refereeSubscription = createRequest.RefereeSubscription;
                        if (FormatValue.EmptyValue(refereeSubscription))
                        {
                            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(createRequest.RefereeID, context);
                            if (FormatValue.NotNull(dbAccount))
                            {
                                refereeSubscription = dbAccount.SubscriptionInfo?.Subscription;
                            }
                        }

                        referralID = createRequest.RefereeID;
                        ReferralAttributionDb dbReferral = new ReferralAttributionDb()
                        {
                            RefereeID = createRequest.RefereeID,
                            ReferrerID = createRequest.ReferrerID,
                            ProgramID = createRequest.ProgramID,
                            ProgramName = programName,
                            ProgramCode = programCode,
                            ReferralCode = createRequest.ReferralCode,
                            RefereeName = createRequest.RefereeName,
                            Subscription = refereeSubscription,
                            CreateDate = DefaultValue.UtcNow(),
                            ReferralActivatedDateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                            LastUpdate = DefaultValue.UtcNow(),
                            Runway = GetAlias(context)
                        };

                        await DbCRUD<ReferralAttributionDb>.CreateAsync(dbReferral, context);
                        await RefreshReferralCacheAsync(createRequest.ReferrerID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::CreateReferral", ex, context);
                throw;
            }
            return referralID;
        }

        public static async Task UpdateReferralAsync(string refereeID, DataModel.Model.Referral referral, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(refereeID))
                {
                    ReferralAttributionDb dbReferral = await DbCRUD<ReferralAttributionDb>.ReadAsync(refereeID, context);
                    if (FormatValue.NotNull(dbReferral))
                    {
                        await DbCRUD<ReferralAttributionDb>.UpdateAsync(refereeID, context, put: () =>
                            new ReferralAttributionDb
                            {
                                ReferralCode = FormatValue.NotEmptyValue(referral.ReferralCode) ? referral.ReferralCode : dbReferral.ReferralCode,
                                LastUpdate = DefaultValue.UtcNow(),
                                ProgramID = FormatValue.NotEmptyValue(referral.ProgramID) ? referral.ProgramID : dbReferral.ProgramID,
                                ReferrerID = FormatValue.NotEmptyValue(referral.ReferrerID) ? referral.ReferrerID : dbReferral.ReferrerID,
                                RefereeName = FormatValue.NotEmptyValue(referral.RefereeName) ? referral.RefereeName : dbReferral.RefereeName,
                                Subscription = FormatValue.NotEmptyValue(referral.Subscription) ? referral.Subscription : dbReferral.Subscription,
                            });

                        await RefreshReferralCacheAsync(refereeID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::UpdateReferrals", ex, context);
                throw;
            }
        }

        public static async Task RefreshReferralCacheAsync(string referrerID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DataModel.Model.Referral> referrals = null;

            if (FormatValue.NotEmptyValue(referrerID))
            {
                if (checkCacheExists)
                {
                    referrals = MemcachedStore.Get<List<DataModel.Model.Referral>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.REFERRALS_FORMAT_KEY, referrerID), context);
                }

                if (FormatValue.NotNull(referrals) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    referrals = await GetReferralsAsync(referrerID, context, false);

                    if (referrals.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DataModel.Model.Referral>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.REFERRALS_FORMAT_KEY, referrerID), referrals, context);
                    }
                }
            }
        }

        public static ReferralProgram ReferralProgramFromDb(ReferralProgramDb dbReferralProgram, ILambdaContext context)
        {
            ReferralProgram referralProgram = null;

            if (FormatValue.NotNull(dbReferralProgram))
            {
                referralProgram = new ReferralProgram()
                {
                    CreateDate = dbReferralProgram.CreateDate,
                    LastUpdate = dbReferralProgram.LastUpdate,
                    ProgramID = dbReferralProgram.ProgramID,
                    CodeAttributes = dbReferralProgram.CodeAttributes,
                    Description = dbReferralProgram.Description,
                    EndDate = dbReferralProgram.EndDate,
                    Name = dbReferralProgram.Name,
                    StartDate = dbReferralProgram.StartDate,
                    ProgramCode = dbReferralProgram.ProgramCode
                };
            }

            return referralProgram;
        }

        public static async Task<List<ReferralProgram>> GetReferralProgramsAsync(ILambdaContext context, bool useCache = true)
        {
            List<ReferralProgram> programs = null;
            try
            {
                if (useCache)
                {
                    programs = MemcachedStore.Get<List<ReferralProgram>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_REFERRAL_PROGRAMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), context);
                }

                if (FormatValue.IsNull(programs))
                {
                    programs = new List<ReferralProgram>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(AppConfigSettings.MASTER_ACCOUNT_ID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "ReferralProgram",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<ReferralProgramDb> programDbs = DbCRUD<ReferralProgramDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(programDbs))
                    {
                        await foreach (ReferralProgramDb programDb in programDbs)
                        {
                            programs.Add(ReferralProgramFromDb(programDb, context));
                        }

                        if (useCache)
                        {
                            if (FormatValue.NotNull(programs))
                            {
                                if (programs.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<ReferralProgram>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.ORGANIZATION_REFERRAL_PROGRAMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), programs, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GetReferralProgramsAsync", ex, context);
                throw;
            }
            return programs;
        }

        public static async Task<ReferralProgram> GetReferralProgramAsync(string programID, ILambdaContext context)
        {
            ReferralProgram program = null;
            try
            {
                List<ReferralProgram> programs = await GetReferralProgramsAsync(context);
                if (FormatValue.NotNull(programs))
                {
                    program = programs.Find(item => FormatValue.IsEqual(item.ProgramID, programID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GetReferralProgramAsync", ex, context);
                throw;
            }

            return program;
        }

        public static async Task<ReferralProgram> GetReferralProgramByCodeAsync(string programCode, ILambdaContext context)
        {
            ReferralProgram program = null;
            try
            {
                List<ReferralProgram> programs = await GetReferralProgramsAsync(context);
                if (FormatValue.NotNull(programs))
                {
                    program = programs.Find(item => FormatValue.IsEqual(item.ProgramCode, programCode));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GetReferralProgramAsync", ex, context);
                throw;
            }

            return program;
        }

        public static async Task<bool> ReferralProgramExistsAsync(string name, ILambdaContext context)
        {
            // 1 referrer per 1 referee 
            List<ReferralProgram> programs = await GetReferralProgramsAsync(context);
            ReferralProgram program = programs.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(program);
        }

        public static async Task<string> CreateReferralProgramAsync(ReferralProgram program, ILambdaContext context)
        {
            string programID = "";
            try
            {
                if (FormatValue.NotNull(program))
                {
                    // is there already a referee from the refre
                    if (!await ReferralProgramExistsAsync(program.Name, context))
                    {
                        programID = FormatValue.NewID();
                        ReferralProgramDb dbProgram = new ReferralProgramDb()
                        {
                            ProgramID = programID,
                            Name = program.Name,
                            CodeAttributes = program.CodeAttributes,
                            StartDate = program.StartDate,
                            EndDate = program.EndDate,
                            Description = program.Description,
                            Runway = GetAlias(context),
                            ProgramCode = await GenerateReferralProgramCodeAsync(context),
                        };

                        await DbCRUD<ReferralProgramDb>.CreateAsync(dbProgram, context);
                        await RefreshReferralProgramCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ReferralOperation::CreateReferralProgramAsync", ex, context);
                throw;
            }

            return programID;
        }

        public static async Task UpdateReferralProgramAsync(string programID, ReferralProgram program, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(programID))
                {
                    ReferralProgramDb dbProgram = await DbCRUD<ReferralProgramDb>.ReadAsync(programID, context);
                    if (FormatValue.NotNull(dbProgram))
                    {
                        await DbCRUD<ReferralProgramDb>.UpdateAsync(programID, context, put: () =>
                            new ReferralProgramDb
                            {
                                Name = FormatValue.NotEmptyValue(program.Name) ? program.Name : dbProgram.Name,
                                Description = FormatValue.NotEmptyValue(program.Description) ? program.Description : dbProgram.Description,
                                CodeAttributes = FormatValue.NotNull(program.CodeAttributes) ? program.CodeAttributes : dbProgram.CodeAttributes,
                                StartDate = FormatValue.NotNull(program.StartDate) ? program.StartDate : dbProgram.StartDate,
                                EndDate = FormatValue.NotNull(program.EndDate) ? program.EndDate : dbProgram.EndDate,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshReferralProgramCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::UpdateReferralProgramAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveReferralProgramAsync(string programID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(programID))
                {
                    ReferralProgramDb dbProgram = await DbCRUD<ReferralProgramDb>.ReadAsync(programID, context);
                    if (FormatValue.NotNull(dbProgram))
                    {
                        await DbCRUD<ReferralProgramDb>.DeleteAsync(programID, context);
                        await RefreshReferralProgramCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::RemoveReferralProgram", ex, context);
                throw;
            }
        }

        public static async Task RefreshReferralProgramCacheAsync(ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<ReferralProgram> programs = null;

            if (checkCacheExists)
            {
                programs = MemcachedStore.Get<List<ReferralProgram>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_REFERRAL_PROGRAMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), context);
            }

            if (FormatValue.NotNull(programs) || (!checkCacheExists))
            {
                // cache exists, refresh it
                programs = await GetReferralProgramsAsync(context, false);

                if (programs.Count >= 0)
                {
                    MemcachedStore.AddOrUpdate<List<ReferralProgram>>(MemcachedStore.GetCacheKey(
                        MemcachedStore.ORGANIZATION_REFERRAL_PROGRAMS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), programs, context);
                }
            }
        }

        public static async Task<bool> ProgramOfferPlatformFeeCommissionAsync(string programID, ILambdaContext context)
        {
            bool offerCommission = false;
            ReferralProgram program = await GetReferralProgramAsync(programID, context);
            if (FormatValue.NotNull(program))
            {
                ProgramAttributes attributes = program.CodeAttributes;
                if (FormatValue.NotNull(attributes))
                {
                    // this means we are offering platform fee sharing - need to check % vs. fixed amount per donation 
                    offerCommission = attributes.ReferrerCommissionValue > 0;
                }
            }
            return offerCommission;
        }

        public static async Task UpdateReferralsUsedAsync(string accountID, ILambdaContext context)
        {
            await Task.FromResult(0);
#if false // !TODO
            List<Referral> referrals = await PromoCodeOperation.GetReferralsAsync(accountID, PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Inprogress), _context);
            if (FormatValue.NotNull(referrals))
            {
                foreach (Referral referral in referrals)
                {
                    PromoCodeEvaluator evaluator = new PromoCodeEvaluator(accountID, referral.PromoCode, _context);
                    PromoCodeAttributes attributes = await evaluator.GetCodeAttributesAsync();
                    if (FormatValue.NotNull(attributes))
                    {
                        if (attributes.Count <= 1)
                        {
                            // single pay cycle
                            referral.StatusState = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Used);
                            referral.UseStartDate = DateTime.UtcNow;
                            referral.UseEndDate = DateTime.UtcNow;
                        }
                        else
                        {
                            // multiple pay cycle
                            if (FormatValue.IsNull(referral.UseStartDate))
                            {
                                // 1st in the cycle
                                referral.StatusState = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Inprogress);
                                referral.UseStartDate = DateTime.UtcNow;
                            }
                            else
                            {
                                // cycle/month completed?
                                int months = FormatValue.MonthsBetween(DateTime.UtcNow, (DateTime)referral.UseStartDate);
                                if (months >= attributes.Count)
                                {
                                    // done
                                    referral.StatusState = PromoCodeStatus.StatusToString(PromoCodeStatus.Status.Used);
                                    referral.UseEndDate = DateTime.UtcNow;
                                }
                            }
                        }

                        await PromoCodeOperation.UpdateReferralAsync(referral.ReferralID, referral, _context);
                    }
                }
            }
#endif
        }

        public static async Task<ReferralProgram> GetDefaultProgramAsync(ILambdaContext context)
        {
            ReferralProgram defaultProgram = null;
            try
            {
                List<ReferralProgram> programs = await ReferralOperation.GetReferralProgramsAsync(context);
                if (FormatValue.NotNull(programs))
                {
                    ApplicationSettings appSettings = AppConfigSettings.GetApplicationSettings(context);
                    if (FormatValue.NotNull(appSettings))
                    {
                        string defaultProgramCode = appSettings.ReferralSettings.DefaultProgramCode;
                        if (FormatValue.NotEmptyValue(defaultProgramCode))
                        {
                            defaultProgram = programs.Find(item => FormatValue.Equals(item.ProgramCode, defaultProgramCode));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ReferralOperation::GetDefaultProgramCacheAsync", ex, context);
                throw;
            }

            return defaultProgram;
        }

        public static async Task<string> GetReferralCodeAsync(string accountID, ILambdaContext context)
        {
            string referralCode = "";
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb accountDb = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(accountDb))
                    {
                        if (FormatValue.NotNull(accountDb.ReferralInfo))
                        {
                            referralCode = accountDb.ReferralInfo.ReferralCode;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ReferralOperation::GetReferralCodeAsync", ex, context);
                throw;
            }
            return referralCode;
        }

        public static async Task<string> GetReferrerCodeAsync(string accountID, ILambdaContext context)
        {
            string referrerCode = "";
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb accountDb = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(accountDb))
                    {
                        if (FormatValue.NotNull(accountDb.ReferralInfo))
                        {
                            string referrerAccountID = accountDb.ReferralInfo.ReferrerAccountID;
                            if (FormatValue.NotEmptyValue(referrerAccountID))
                            {
                                referrerCode = await GetReferralCodeAsync(referrerAccountID, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ReferralOperation::GetReferrerCodeAsync", ex, context);
                throw;
            }
            return referrerCode;
        }

        public static async Task<string> GenerateReferralCodeAsync(string accountID, ILambdaContext context)
        {
            string referralCode = "";
            try
            {
                int retry = 0;
                bool done = false;
                do
                {
                    // prefix referral code - REF plus 7 digits
                    referralCode = $"REF{FormatValue.GenerateAlphaNumericCode()}";
                    if (FormatValue.NotEmptyValue(referralCode))
                    {
                        ReferralCodeDb dbReferralCode = await DbCRUD<ReferralCodeDb>.ReadAsync(referralCode, context);
                        if (FormatValue.IsNull(dbReferralCode))
                        {
                            // not in database -> unique
                            // create it
                            dbReferralCode = new ReferralCodeDb()
                            {
                                AccountID = accountID,
                                ReferralCode = referralCode,
                                Runway = GetAlias(context),
                            };

                            await DbCRUD<ReferralCodeDb>.CreateAsync(dbReferralCode, context);
                            done = true;

                        }
                        retry++;
                    }

                } while ((retry < 10) && !done); // retry 5 times

                if (retry >= 10)
                {
                    throw ResponseStatusFactory.Failed($"Failed to generate an unique referral code after {retry} attempts!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GenerateReferralCodeAsync", ex, context);
                throw;
            }

            return referralCode;
        }

        public static async Task<bool> HasReferrerCodeAsync(string accountID, ILambdaContext context)
        {
            bool hasReferrerCode = false;

            try
            {
                ReferralInfo referralInfo = await GetReferralInfoAsync(accountID, context);
                if (FormatValue.NotNull(referralInfo))
                {
                    hasReferrerCode = FormatValue.NotEmptyValue(referralInfo.ReferralCode);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::HasReferrerCodeAsync", ex, context);
                throw;
            }

            return hasReferrerCode;
        }

        public static async Task<ReferralInfo> GetReferralInfoAsync(string accountID, ILambdaContext context)
        {
            ReferralInfo info = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        if (FormatValue.IsNull(dbAccount.ReferralInfo))
                        {
                            ReferralProgram program = await ReferralOperation.GetDefaultProgramAsync(context);
                            if (FormatValue.NotNull(program))
                            {
                                info = new ReferralInfo()
                                {
                                    ProgramID = program.ProgramID,
                                    ReferralCode = await ReferralOperation.GenerateReferralCodeAsync(accountID, context),
                                    ProgramName = program.Name,
                                    ProgramCode = program.ProgramCode,
                                    Runway = GetAlias(context)
                                };

                                await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () =>
                                  new AccountDb
                                  {
                                      ReferralInfo = info,
                                      LastUpdate = DefaultValue.UtcNow(),
                                  });
                            }
                        }
                        else
                        {
                            bool requireUpdate = false;

                            info = dbAccount.ReferralInfo;

                            if (FormatValue.EmptyValue(info.ReferralCode))
                            {
                                info.ReferralCode = await ReferralOperation.GenerateReferralCodeAsync(accountID, context);
                                requireUpdate = true;
                            }

                            if (FormatValue.EmptyValue(info.ProgramID))
                            {
                                ReferralProgram program = await ReferralOperation.GetDefaultProgramAsync(context);
                                info.ProgramID = FormatValue.NotNull(program) ? program.ProgramID : "";
                                info.ProgramCode = FormatValue.NotNull(program) ? program.ProgramCode : "";
                                requireUpdate = true;
                            }


                            if (requireUpdate)
                            {
                                await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () =>
                                  new AccountDb
                                  {
                                      ReferralInfo = info,
                                      LastUpdate = DefaultValue.UtcNow()
                                  });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AccountOperation::GetReferralInfo", ex, context);
                throw;
            }

            return info;
        }


        public static async Task RecordReferralDiscountAmount(string transactionID, string refereeAccountID, ReferralInfo referrerInfo, ReferralInfo refereeInfo, decimal amount, ILambdaContext context)
        {
            // keep track of individual subscription payment that makes up the credit balance
            try
            {
                RecordTransactionRequest recordRequest = new RecordTransactionRequest()
                {
                    Amount = amount,
                    EntryType = EntryType.TypeToString(EntryType.Type.Credit),
                    Notes = $"Referral discount for account - {refereeAccountID}.",
                    PayeeAccountID = AppConfigSettings.MASTER_ACCOUNT_ID,
                    PayerAccountID = refereeAccountID,
                    PaymentMethod = PaymentMethods.MethodToString(PaymentMethods.Method.Discount),
                    PaymentSource = AppConfigSettings.MASTER_ACCOUNT_ID,
                    ReferenceID = referrerInfo.ReferralCode,
                    TransactionID = $"{transactionID}-{refereeAccountID}",
                    TransactionType = TransactionType.TypeToString(TransactionType.Type.ReferralDiscount),
                    TransactionTypeID = AppConfigSettings.MASTER_ACCOUNT_ID,
                    PayerEmail = "support@gogiveanywhere.com",
                    FeeType = "",
                    Status = TransactionStatus.StatusToString(TransactionStatus.Status.Discounted)
                };

                await JournalOperation.RecordTransactionAsync(recordRequest, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::RecordReferralDiscountAmount", ex, context);
                throw;
            }
        }

        public static async Task<decimal> ProcessReferralFeeAsync(string transactionID, string organizationID, decimal subscriptionFee, ILambdaContext context)
        {
            decimal referralFee = 0;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(organizationID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        ReferralInfo refereeInfo = dbAccount.ReferralInfo;
                        if (FormatValue.NotNull(refereeInfo))
                        {
                            string referrerCode = refereeInfo.ReferralCode;
                            if (FormatValue.NotEmptyValue(referrerCode))
                            {
                                // referrer account id - use code 
                                ReferralCodeDb dbReferralCode = await DbCRUD<ReferralCodeDb>.ReadAsync(referrerCode, context);
                                if (FormatValue.NotNull(dbReferralCode))
                                {
                                    string referrerAccountID = dbReferralCode.AccountID;
                                    if (FormatValue.NotEmptyValue(referrerAccountID))
                                    {
                                        // compute referral fee
                                        ReferralInfo referrerInfo = await GetReferralInfoAsync(referrerAccountID, context);
                                        if (FormatValue.NotNull(referrerInfo))
                                        {
                                            if (FormatValue.NotEmptyValue(referrerInfo.ProgramID))
                                            {
                                                // referral program 
                                                ReferralProgram program = await GetReferralProgramAsync(referrerInfo.ProgramID, context);

                                                if (FormatValue.NotNull(program))
                                                {
                                                    ProgramAttributes programAttributes = program.CodeAttributes;
                                                    if (FormatValue.NotNull(programAttributes))
                                                    {
                                                        referralFee = 0;

                                                        // compute referral amount
                                                        if (programAttributes.ReferrerPercentDiscount > 0)
                                                        {
                                                            referralFee = subscriptionFee * ((decimal)programAttributes.ReferrerPercentDiscount / 100);
                                                        }

                                                        if (programAttributes.ReferrerFixedAmountDiscount > 0)
                                                        {
                                                            referralFee += programAttributes.ReferrerFixedAmountDiscount;
                                                        }

                                                        string billingCyle = FormatValue.NotNull(dbAccount.SubscriptionInfo) ?
                                                            dbAccount.SubscriptionInfo.BillingCycle : RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

                                                        if (!await ReferralCommissionService.CanCreateCommissionAsync(
                                                            new ReferralCommissionDb
                                                            {
                                                                ReferrerAccountID = referrerAccountID,
                                                                ReferralCode = referrerCode,
                                                                CommissionType = ReferralCommissionType.Subscription,
                                                                SourceTransactionType = ReferralCommissionType.Subscription,
                                                                RefereeAccountID = organizationID,
                                                                ProgramID = referrerInfo.ProgramID,
                                                                EarnedDate = DateTime.UtcNow
                                                            }, context)) return 0m;

                                                        if (refereeInfo.ReferrerPayoutCount < programAttributes.ReferrerPayoutFrequency)
                                                        {
                                                            // credit referrer and increment referee payout count
                                                            // adjust payout count based on cycle
                                                            if (RecurringFrequency.Equals(programAttributes.ReferrerPayoutCycle, billingCyle))
                                                            {
                                                                // monthly payout
                                                                refereeInfo.ReferrerPayoutCount += 1;
                                                            }
                                                            else
                                                            {
                                                                // yearly payout
                                                                refereeInfo.ReferrerPayoutCount += 12;
                                                            }

                                                            await DbCRUD<AccountDb>.UpdateAsync(organizationID, context, put: () =>
                                                              new AccountDb
                                                              {
                                                                  ReferralInfo = refereeInfo,
                                                                  LastUpdate = DefaultValue.UtcNow()

                                                              });


                                                            await DbCRUD<AccountDb>.UpdateAsync(referrerAccountID, context, put: () =>
                                                              new AccountDb
                                                              {
                                                                  ReferralInfo = referrerInfo,
                                                                  LastUpdate = DefaultValue.UtcNow()

                                                              });

                                                            await RecordReferralAwardAmountAsync(transactionID, referrerAccountID, organizationID, referrerInfo, refereeInfo, referralFee, ReferralCommissionType.Subscription, context);
                                                        }
                                                        else
                                                        {
                                                            // is payout frequency == -1... payout for the lifetime of the subscription
                                                            if (programAttributes.RefereePayoutFrequency == -1)
                                                            {
                                                                // credit it and increment referrer payout count
                                                                if (RecurringFrequency.Equals(programAttributes.ReferrerPayoutCycle, billingCyle))
                                                                {
                                                                    // monthly payout
                                                                    refereeInfo.ReferrerPayoutCount += 1;
                                                                }
                                                                else
                                                                {
                                                                    // yearly payout
                                                                    refereeInfo.ReferrerPayoutCount += 12;
                                                                }
                                                                await DbCRUD<AccountDb>.UpdateAsync(organizationID, context, put: () =>
                                                                  new AccountDb
                                                                  {
                                                                      ReferralInfo = refereeInfo,
                                                                      LastUpdate = DefaultValue.UtcNow()

                                                                  });


                                                                await DbCRUD<AccountDb>.UpdateAsync(referrerAccountID, context, put: () =>
                                                                  new AccountDb
                                                                  {
                                                                      ReferralInfo = referrerInfo,
                                                                      LastUpdate = DefaultValue.UtcNow()

                                                                  });

                                                                await RecordReferralAwardAmountAsync(transactionID, referrerAccountID, organizationID, referrerInfo, refereeInfo, referralFee, ReferralCommissionType.Subscription, context);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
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
                Logger.Error("ReferralOperation::ProcessReferralFeeAsync", ex, context);
                throw;
            }

            return referralFee;
        }

        public static async Task<RedeemCreditResponse> RedeemCreditBalanceAsync(string accountID, ILambdaContext context)
        {
            RedeemCreditResponse responseRedeem = null;

            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    List<ReferralCredit> credits = await GetReferralCreditAsync(accountID, context);
                    if (FormatValue.NotNull(credits))
                    {
                        decimal creditBalance = 0;
                        foreach (ReferralCredit credit in credits)
                        {
                            if (FormatValue.IsEqual(credit.StatusState, TransactionStatus.StatusToString(TransactionStatus.Status.Credited)))
                            {
                                creditBalance += credit.Amount;
                            }
                        }

                        if (creditBalance == 0)
                        {
                            responseRedeem = new RedeemCreditResponse()
                            {
                                Status = TransactionStatus.StatusToString(TransactionStatus.Status.Fail),
                                Message = $"You currently have 0 referral credit balance. There is nothing to redeem!"
                            };
                        }
                        else
                        {
                            // see if it's a connected account 
                            string token = await ProcessorOperation.GetAccountProcessorTokenAsync(accountID, GetAlias(context), "", context);
                            if (FormatValue.EmptyValue(token))
                            {
                                responseRedeem = new RedeemCreditResponse()
                                {
                                    Status = TransactionStatus.StatusToString(TransactionStatus.Status.RequireConnectedToken),
                                    Message = $"This account is not yet connected/verified for receiving funds."
                                };
                            }
                            else
                            {
                                // payout the balance
                                PayoutAccountRequest payoutRequest = new PayoutAccountRequest()
                                {
                                    AccountID = accountID,
                                    Amount = creditBalance,
                                    Description = "Redeem referral credit.",
                                    TransferType = TransactionType.TypeToString(TransactionType.Type.ACHDeposit)
                                };

                                PayoutAccountResponse response = await ProcessorOperation.PayAccountAsync(payoutRequest, context);
                                if (FormatValue.NotNull(response))
                                {
                                    // zero out the credit balance
                                    foreach (ReferralCredit credit in credits)
                                    {
                                        if (FormatValue.NotEmptyValue(credit.TransactionID))
                                        {
                                            PaymentTransactionDb dbTransaction = await DbCRUD<PaymentTransactionDb>.ReadAsync(credit.TransactionID, context);
                                            if (FormatValue.NotNull(dbTransaction))
                                            {
                                                await DbCRUD<PaymentTransactionDb>.UpdateAsync(credit.TransactionID, context, put: () =>
                                                  new PaymentTransactionDb
                                                  {
                                                      StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Redeemed),
                                                      LastUpdate = DefaultValue.UtcNow()
                                                  });

                                            }
                                        }
                                    }

                                    // record it
                                    RecordTransactionRequest recordRequest = new RecordTransactionRequest()
                                    {
                                        Amount = creditBalance,
                                        EntryType = EntryType.TypeToString(EntryType.Type.Deposit),
                                        Notes = $"Redeem referral credit for account - {accountID}.",
                                        PayeeAccountID = accountID,
                                        PayerAccountID = AppConfigSettings.MASTER_ACCOUNT_ID,
                                        PayerEmail = "support@gogiveanywhere.com",
                                        PaymentMethod = PaymentMethods.MethodToString(PaymentMethods.Method.Ach),
                                        PaymentSource = "",
                                        ReferenceID = response.TransferID,
                                        TransactionID = FormatValue.NewID(),
                                        TransactionType = TransactionType.TypeToString(TransactionType.Type.ReferralFee),
                                        TransactionTypeID = "",
                                        FeeType = "",
                                        Status = TransactionStatus.StatusToString(TransactionStatus.Status.Paid),
                                    };

                                    await JournalOperation.RecordTransactionAsync(recordRequest, context);

                                    await RefresReferralCreditCacheAsync(accountID, context, false);

                                    responseRedeem = new RedeemCreditResponse()
                                    {
                                        Status = TransactionStatus.StatusToString(TransactionStatus.Status.Success),
                                        Message = $"Successfully redeemed {creditBalance} referral credit balance."
                                    };
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                responseRedeem = new RedeemCreditResponse()
                {
                    Status = TransactionStatus.StatusToString(TransactionStatus.Status.Fail),
                    Message = ex.Message
                };

                Logger.Error("ReferralOperation::GetReferralInfo", ex, context);
                throw;
            }

            return responseRedeem;
        }

        public static async Task<string> GetReferralAccountIDAsync(string referralCode, ILambdaContext context)
        {
            string accountID = "";
            try
            {
                if (FormatValue.NotEmptyValue(referralCode))
                {
                    ReferralCodeDb dbReferralCode = await DbCRUD<ReferralCodeDb>.ReadAsync(referralCode, context);
                    if (FormatValue.NotNull(dbReferralCode))
                    {
                        accountID = dbReferralCode.AccountID;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GetReferralAccountIDAsync", ex, context);
                throw;
            }
            return accountID;
        }

        public static async Task<ReferralCredit> ReferralCreditFromDbAsync(PaymentTransactionDb dbTransaction, ILambdaContext context)
        {
            ReferralCredit referralCredit = null;

            if (FormatValue.NotNull(dbTransaction))
            {
                List<DataModel.Model.Referral> referrals = await GetReferralsAsync(dbTransaction.PayeeAccountID, context);
                if (FormatValue.NotNull(referrals))
                {
                    DataModel.Model.Referral referral = referrals.Find(item => FormatValue.IsEqual(item.RefereeID, dbTransaction.PayerAccountID));
                    if (FormatValue.NotNull(referral))
                    {
                        referralCredit = new ReferralCredit()
                        {
                            Amount = dbTransaction.TotalAmount,
                            OrganizationID = dbTransaction.PayeeAccountID,
                            Organization = referral.RefereeName,
                            PostDate = dbTransaction.CreateDate,
                            Program = referral.ProgramName,
                            ProgramID = referral.ProgramID,
                            Subscription = referral.Subscription,
                            TransactionID = dbTransaction.TransactionID,
                            StatusState = dbTransaction.StatusState,
                            RedeemedDate = dbTransaction.LastUpdate,
                            Year = dbTransaction.Year,
                            YearMonth = dbTransaction.YearMonth,
                            ReferralCode = referral.ReferralCode
                        };
                    }
                }
            }

            return referralCredit;
        }

        public static async Task<List<ReferralCredit>> GetReferralCreditByStatusAsync(string accountID, string statusState, ILambdaContext context, bool useCache = true)
        {
            List<ReferralCredit> referralCredits = new List<ReferralCredit>();
            try
            {
                referralCredits = await GetReferralCreditAsync(accountID, context, useCache);
                if (FormatValue.NotNull(referralCredits))
                {
                    referralCredits = referralCredits.FindAll(item => FormatValue.IsEqual(item.StatusState, statusState));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GetReferralCreditByStatusAsync", ex, context);
                throw;
            }

            return referralCredits;
        }

        public static async Task<List<ReferralCredit>> GetReferralCreditAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<ReferralCredit> referralCredits = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        referralCredits = MemcachedStore.Get<List<ReferralCredit>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.REFERRAL_CREDIT_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(referralCredits))
                    {
                        referralCredits = new List<ReferralCredit>();

                        var attrValues = new Dictionary<string, AttributeValue>()
                        {
                            { ":v_AccountID", new AttributeValue(accountID)},
                        };

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "PaymentTransaction",
                            IndexName = "PayeeAccountID-index",
                            KeyConditionExpression = "PayeeAccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<PaymentTransactionDb> transactionDbs = DbCRUD<PaymentTransactionDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(transactionDbs))
                        {
                            await foreach (PaymentTransactionDb transactionDb in transactionDbs)
                            {
                                if (TransactionType.StringToType(transactionDb.TransactionType) == TransactionType.Type.ReferralFee)
                                {
                                    ReferralCredit referralCredit = await ReferralCreditFromDbAsync(transactionDb, context);

                                    if (FormatValue.NotNull(referralCredit))
                                    {
                                        referralCredits.Add(referralCredit);
                                    }
                                }
                            }
                        }

                        if (useCache)
                        {
                            if (FormatValue.NotNull(referralCredits))
                            {
                                if (referralCredits.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<ReferralCredit>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.REFERRAL_CREDIT_FORMAT_KEY, accountID), referralCredits, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::GetReferralCreditAsync", ex, context);
                throw;
            }

            return referralCredits;
        }

        public static async Task RefresReferralCreditCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<ReferralCredit> credits = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    credits = MemcachedStore.Get<List<ReferralCredit>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.REFERRAL_CREDIT_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(credits) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    credits = await GetReferralCreditAsync(accountID, context, false);

                    if (credits.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<ReferralCredit>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.REFERRAL_CREDIT_FORMAT_KEY, accountID), credits, context);
                    }
                }
            }
        }

        public static async Task<List<ReferralCredit>>
            GetRedeemHistoryAsync(
                string accountID,
                long year,
                long month,
                ILambdaContext context,
                bool useCache = true)
        {
            if (FormatValue.EmptyValue(accountID))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Account ID is required.");
            }

            if (year < 0 ||
                year > DateTime.UtcNow.Year)
            {
                throw ResponseStatusFactory.BadRequest(
                    "Invalid year specified.");
            }

            if (month < 0 ||
                month > 12)
            {
                throw ResponseStatusFactory.BadRequest(
                    "Invalid month specified.");
            }

            List<ReferralRedemptionDb> redemptions =
                await GetReferralRedemptionsAsync(
                    accountID,
                    context);

            IEnumerable<ReferralRedemptionDb> paid =
                redemptions.Where(
                    redemption =>
                        redemption != null &&
                        string.Equals(
                            redemption.Status,
                            ReferralRedemptionStatus.Paid,
                            StringComparison.OrdinalIgnoreCase));

            if (year > 0)
            {
                paid =
                    paid.Where(
                        redemption =>
                            GetRedemptionHistoryDate(
                                redemption).Year == year);
            }

            if (month > 0)
            {
                paid =
                    paid.Where(
                        redemption =>
                            GetRedemptionHistoryDate(
                                redemption).Month == month);
            }

            return paid
                .OrderByDescending(
                    redemption =>
                        GetRedemptionHistoryDate(
                            redemption))
                .Select(
                    redemption =>
                    {
                        DateTime historyDate =
                            GetRedemptionHistoryDate(
                                redemption);

                        return new ReferralCredit
                        {
                            Amount =
                                redemption.Amount,

                            TransactionID =
                                FormatValue.NotEmptyValue(
                                    redemption.ProcessorPayoutID)
                                    ? redemption.ProcessorPayoutID
                                    : redemption.RedemptionID,

                            StatusState =
                                redemption.Status,

                            PostDate =
                                redemption.RequestedDate,

                            RedeemedDate =
                                historyDate,

                            Year =
                                FormatValue.GetYear(
                                    historyDate),

                            YearMonth =
                                FormatValue.GetYearMonth(
                                    historyDate),

                            OrganizationID =
                                redemption.ReferrerAccountID,

                            Organization =
                                DefaultValue.EMPTY_STRING,

                            Program =
                                DefaultValue.EMPTY_STRING,

                            ProgramID =
                                DefaultValue.EMPTY_STRING,

                            Subscription =
                                DefaultValue.EMPTY_STRING,

                            ReferralCode =
                                DefaultValue.EMPTY_STRING
                        };
                    })
                .ToList();
        }


        public static async Task<decimal> ComputeRefereeDiscountAsync(string refereeAccountID, decimal subscriptionFee, ILambdaContext context)
        {
            decimal discountAmount = 0;
            try
            {
                if (FormatValue.NotEmptyValue(refereeAccountID))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(refereeAccountID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        ReferralInfo refereeInfo = dbAccount.ReferralInfo;
                        if (FormatValue.NotNull(refereeInfo))
                        {
                            string referrerCode = refereeInfo.ReferralCode;
                            if (FormatValue.NotEmptyValue(referrerCode))
                            {
                                // referrer account id - use code 
                                ReferralCodeDb dbReferralCode = await DbCRUD<ReferralCodeDb>.ReadAsync(referrerCode, context);
                                if (FormatValue.NotNull(dbReferralCode))
                                {
                                    string referrerAccountID = dbReferralCode.AccountID;
                                    if (FormatValue.NotEmptyValue(referrerAccountID))
                                    {
                                        // compute referral fee
                                        ReferralInfo referrerInfo = await GetReferralInfoAsync(referrerAccountID, context);
                                        if (FormatValue.NotNull(referrerInfo))
                                        {
                                            if (FormatValue.NotEmptyValue(referrerInfo.ProgramID))
                                            {
                                                // referral program 
                                                ReferralProgram program = await GetReferralProgramAsync(referrerInfo.ProgramID, context);

                                                if (FormatValue.NotNull(program))
                                                {
                                                    ProgramAttributes programAttributes = program.CodeAttributes;
                                                    if (FormatValue.NotNull(programAttributes))
                                                    {
                                                        // compute referral amount
                                                        if (programAttributes.RefereePercentDiscount > 0)
                                                        {
                                                            discountAmount = subscriptionFee * ((decimal)programAttributes.RefereePercentDiscount / 100);
                                                        }

                                                        if (programAttributes.RefereeFixedAmountDiscount > 0)
                                                        {
                                                            discountAmount += programAttributes.RefereeFixedAmountDiscount;
                                                        }
                                                    }
                                                }
                                            }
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
                Logger.Error("ReferralOperation::GetReferralCodeDiscountAsync", ex, context);
                throw;
            }

            return discountAmount;
        }

        public static async Task ProcessRefereeDiscountAsync(string transactionID, string organizationID, decimal discountAmount, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(organizationID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        ReferralInfo refereeInfo = dbAccount.ReferralInfo;
                        if (FormatValue.NotNull(refereeInfo))
                        {
                            string referrerCode = refereeInfo.ReferralCode;
                            if (FormatValue.NotEmptyValue(referrerCode))
                            {
                                // referrer account id - use code 
                                ReferralCodeDb dbReferralCode = await DbCRUD<ReferralCodeDb>.ReadAsync(referrerCode, context);
                                if (FormatValue.NotNull(dbReferralCode))
                                {
                                    string referrerAccountID = dbReferralCode.AccountID;
                                    if (FormatValue.NotEmptyValue(referrerAccountID))
                                    {
                                        // compute referral fee
                                        ReferralInfo referrerInfo = await GetReferralInfoAsync(referrerAccountID, context);
                                        if (FormatValue.NotNull(referrerInfo))
                                        {
                                            if (FormatValue.NotEmptyValue(referrerInfo.ProgramID))
                                            {
                                                // referral program 
                                                ReferralProgram program = await GetReferralProgramAsync(referrerInfo.ProgramID, context);

                                                if (FormatValue.NotNull(program))
                                                {
                                                    string billingCyle = FormatValue.NotNull(dbAccount.SubscriptionInfo) ?
                                                        dbAccount.SubscriptionInfo.BillingCycle : RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

                                                    ProgramAttributes programAttributes = program.CodeAttributes;
                                                    if (FormatValue.NotNull(programAttributes))
                                                    {
                                                        if (refereeInfo.RefereePayoutCount < programAttributes.RefereePayoutFrequency)
                                                        {
                                                            // adjust payout count based on cycle
                                                            if (RecurringFrequency.Equals(programAttributes.RefereePayoutCycle, billingCyle))
                                                            {
                                                                // monthly payout
                                                                refereeInfo.RefereePayoutCount += 1;
                                                            }
                                                            else
                                                            {
                                                                // yearly payout
                                                                refereeInfo.RefereePayoutCount += 12;
                                                            }

                                                            await DbCRUD<AccountDb>.UpdateAsync(organizationID, context, put: () =>
                                                              new AccountDb
                                                              {
                                                                  ReferralInfo = refereeInfo,
                                                                  LastUpdate = DefaultValue.UtcNow()

                                                              });


                                                            await RecordReferralDiscountAmount(transactionID, organizationID, referrerInfo, refereeInfo, discountAmount, context);
                                                        }
                                                        else
                                                        {
                                                            // is payout frequency == -1... payout for the lifetime of the subscription
                                                            if (programAttributes.RefereePayoutFrequency == -1)
                                                            {
                                                                // credit it and increment referrer payout count
                                                                // adjust payout count based on cycle
                                                                if (RecurringFrequency.Equals(programAttributes.RefereePayoutCycle, billingCyle))
                                                                {
                                                                    // monthly payout
                                                                    refereeInfo.RefereePayoutCount += 1;
                                                                }
                                                                else
                                                                {
                                                                    // yearly payout
                                                                    refereeInfo.RefereePayoutCount += 12;
                                                                }

                                                                await DbCRUD<AccountDb>.UpdateAsync(organizationID, context, put: () =>
                                                                   new AccountDb
                                                                   {
                                                                       ReferralInfo = refereeInfo,
                                                                       LastUpdate = DefaultValue.UtcNow()

                                                                   });

                                                                await RecordReferralDiscountAmount(transactionID, organizationID, referrerInfo, refereeInfo, discountAmount, context);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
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
                Logger.Error("ReferralOperation::ProcessReferralFeeAsync", ex, context);
                throw;
            }
        }

        public static async Task<ReferralRedemptionDb> CreateRedemptionAsync(
            string referrerAccountID,
            decimal requestedAmount,
            string payoutMethod,
            string redemptionType,
            string runway)
        {
            if (requestedAmount <= 0)
                throw new Exception("Requested amount must be greater than zero.");

            // load available commissions ordered by EarnedDate asc
            // var available = await Db.SelectAsync<ReferralCommissionDb>(...);

            var available = new List<ReferralCommissionDb>(); // replace with db query

            decimal allocated = 0m;
            var selected = new List<ReferralCommissionDb>();

            foreach (var row in available.OrderBy(x => x.EarnedDate))
            {
                if (row == null)
                    continue;

                if (row.Status != ReferralCommissionStatus.Available)
                    continue;

                if (allocated >= requestedAmount)
                    break;

                selected.Add(row);
                allocated += row.CommissionAmount;
            }

            allocated = Math.Round(allocated, 2, MidpointRounding.AwayFromZero);

            if (allocated <= 0)
                throw new Exception("No available commission balance to redeem.");

            DateTime utcNow = DateTime.UtcNow;

            var redemption = new ReferralRedemptionDb
            {
                RedemptionID = FormatValue.NewID(),
                ReferrerAccountID = referrerAccountID,
                Amount = requestedAmount,
                Status = ReferralRedemptionStatus.Requested,
                RedemptionType = redemptionType,
                RequestedDate = utcNow,
                CreateDate = utcNow,
                LastUpdate = utcNow,
                Runway = runway
            };

            // save redemption
            // await Db.SaveAsync(redemption);

            foreach (var row in selected)
            {
                row.Status = ReferralCommissionStatus.Redeemed;
                row.LastUpdate = utcNow;

                // await Db.UpdateAsync(row);
            }

            // update balance summary
            // await ReferralBalanceService.MoveAvailableToRedeemedAsync(referrerAccountID, allocated, selected.Count, runway);
            await Task.CompletedTask;
            return redemption;
        }

        // job to release pending commission to available when available date is reached
        public static async Task ReleasePendingCommissionAsync(
            ReferralCommissionDb commission,
            ILambdaContext context)
        {
            if (commission == null)
                return;

            if (commission.Status != ReferralCommissionStatus.Pending)
                return;

            if (!commission.AvailableDate.HasValue || commission.AvailableDate.Value > DateTime.UtcNow)
                return;

            var dbClient = new AmazonDynamoDBClient();
            var db = new PocoDynamo(dbClient);

            commission.Status = ReferralCommissionStatus.Available;
            commission.LastUpdate = DateTime.UtcNow;

            db.PutItem(commission);

            await ReferralBalanceService.MovePendingToAvailableAsync(
                commission.ReferrerAccountID,
                commission.CommissionAmount,
                1,
                context);

            await Task.CompletedTask;
        }

        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo CreateDb()
        {
            return new PocoDynamo(DbClient);
        }

        public static async Task RecordReferralAwardAmountAsync(
            string transactionID,
            string referrerAccountID,
            string refereeAccountID,
            ReferralInfo referrerInfo,
            ReferralInfo refereeInfo,
            decimal amount,
            string commissionType,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(transactionID))
                    throw new Exception("ReferralOperation::RecordReferralAwardAmount - transactionID is required.");

                if (FormatValue.EmptyValue(referrerAccountID))
                    throw new Exception("ReferralOperation::RecordReferralAwardAmount - referrerAccountID is required.");

                if (FormatValue.EmptyValue(refereeAccountID))
                    throw new Exception("ReferralOperation::RecordReferralAwardAmount - refereeAccountID is required.");

                if (amount <= 0)
                    return;

                var db = CreateDb();
                DateTime utcNow = DateTime.UtcNow;

                string sourceTransactionID = transactionID;
                string journalTransactionID = $"{transactionID}-{referrerAccountID}";
                string runway = GetAlias(context);

                // idempotency: one commission per source transaction + referrer
                ReferralCommissionDb commission = await ReferralCommissionQuery.GetBySourceTransactionIDAsync(
                    sourceTransactionID: sourceTransactionID,
                    referrerAccountID: referrerAccountID,
                    context: context);

                if (commission == null)
                {
                    commission = new ReferralCommissionDb
                    {
                        CommissionID = FormatValue.NewID(),

                        SourceTransactionID = sourceTransactionID,
                        SourceTransactionType = commissionType == ReferralCommissionType.Subscription
                            ? ReferralCommissionType.Subscription
                            : referrerInfo?.SourceTransactionType ?? DefaultValue.EMPTY_STRING,
                        SourceTransactionTypeID = referrerInfo?.SourceTransactionTypeID ?? DefaultValue.EMPTY_STRING,

                        ReferrerAccountID = referrerAccountID,
                        RefereeAccountID = refereeAccountID,

                        ReferralCode = referrerInfo?.ReferralCode ?? DefaultValue.EMPTY_STRING,

                        ProgramID = referrerInfo?.ProgramID ?? DefaultValue.EMPTY_STRING,
                        ProgramName = referrerInfo?.ProgramName ?? DefaultValue.EMPTY_STRING,

                        SubscriptionID = referrerInfo?.SubscriptionID ?? refereeAccountID,
                        BillingCycleNumber = referrerInfo?.BillingCycleNumber ?? 0,

                        CommissionAmount = amount,

                        // this method records a credited award, so make it immediately available
                        Status = ReferralCommissionStatus.Available,
                        EarnedDate = utcNow,
                        AvailableDate = utcNow,

                        JournalTransactionID = DefaultValue.EMPTY_STRING,
                        ReversalTransactionID = DefaultValue.EMPTY_STRING,

                        CreateDate = utcNow,
                        LastUpdate = utcNow,
                        Runway = runway,
                        CommissionType = commissionType
                    };

                    if (!await ReferralCommissionService.CanCreateCommissionAsync(commission, context))
                        return;
                    db.PutItem(commission);
                }

                RecordTransactionRequest recordRequest = new RecordTransactionRequest()
                {
                    Amount = amount,
                    EntryType = EntryType.TypeToString(EntryType.Type.Credit),
                    Notes = $"Referral credit for account - {referrerAccountID}.",
                    PayeeAccountID = referrerAccountID,
                    PayerAccountID = refereeAccountID,
                    PaymentMethod = PaymentMethods.MethodToString(PaymentMethods.Method.Credit),
                    PaymentSource = AppConfigSettings.MASTER_ACCOUNT_ID,
                    ReferenceID = referrerInfo?.ReferralCode ?? DefaultValue.EMPTY_STRING,
                    TransactionID = journalTransactionID,
                    TransactionType = TransactionType.TypeToString(TransactionType.Type.ReferralFee),

                    // link journal row to commission row
                    TransactionTypeID = commission.CommissionID,

                    PayerEmail = "support@gogiveanywhere.com",
                    FeeType = "",
                    Status = TransactionStatus.StatusToString(TransactionStatus.Status.Credited)
                };

                await JournalOperation.RecordTransactionAsync(recordRequest, context);

                // link commission row back to journal row
                commission.JournalTransactionID = journalTransactionID;
                commission.LastUpdate = DateTime.UtcNow;

                db.PutItem(commission);

                // credited immediately -> available balance
                await ReferralBalanceService.AdjustAvailableAsync(
                    referrerAccountID: referrerAccountID,
                    amountDelta: amount,
                    runway: runway,
                    context: context);

                await RefreshReferralCacheAsync(refereeAccountID, context, false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::RecordReferralAwardAmount", ex, context);
                throw;
            }
        }

        public static async Task UpdateReferrerProgramAsync(
            string referrerAccountID,
            ReferralProgram program,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(referrerAccountID))
                    throw ResponseStatusFactory.BadRequest("Referrer account ID is required.");

                if (FormatValue.IsNull(program))
                    throw ResponseStatusFactory.BadRequest("Referral program is required.");

                if (FormatValue.EmptyValue(program.ProgramID))
                    throw ResponseStatusFactory.BadRequest("Referral program ID is required.");

                if (FormatValue.EmptyValue(program.Name))
                    throw ResponseStatusFactory.BadRequest("Referral program name is required.");

                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(referrerAccountID, context);

                if (FormatValue.IsNull(dbAccount))
                    throw ResponseStatusFactory.NotFound(
                        $"Account not found for account ID {referrerAccountID}.");

                ReferralInfo info = dbAccount.ReferralInfo ?? new ReferralInfo();
                info.ProgramID = program.ProgramID;
                info.ProgramName = program.Name;
                info.ProgramCode = program.ProgramCode;
                info.Runway = GetAlias(context);

                await DbCRUD<AccountDb>.UpdateAsync(referrerAccountID, context, put: () =>
                    new AccountDb
                    {
                        ReferralInfo = info,
                        LastUpdate = DefaultValue.UtcNow(),
                    });

                await DbCRUD<AccountDb>.UpdateAsync(dbAccount, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ReferralOperation::UpdateReferrerProgramAsync", ex, context);
                throw;
            }
        }


        private static string GetS(
            Dictionary<string, AttributeValue> item,
            string name,
            string defaultValue = null)
        {
            if (item == null ||
                !item.TryGetValue(name, out var value) ||
                value == null ||
                string.IsNullOrWhiteSpace(value.S))
                return defaultValue;

            return value.S;
        }

        private static bool? GetBool(
            Dictionary<string, AttributeValue> item,
            string name,
            bool defaultValue)
        {
            if (item == null ||
                !item.TryGetValue(name, out var value) ||
                value == null)
                return defaultValue;

            return value.BOOL;
        }

        private static long GetLong(
            Dictionary<string, AttributeValue> item,
            string name,
            long defaultValue)
        {
            var raw = GetN(item, name);

            if (long.TryParse(raw, out var result))
                return result;

            return defaultValue;
        }

        private static long? GetNullableLong(
            Dictionary<string, AttributeValue> item,
            string name)
        {
            var raw = GetN(item, name);

            if (long.TryParse(raw, out var result))
                return result;

            return null;
        }

        private static string GetN(
            Dictionary<string, AttributeValue> item,
            string name)
        {
            if (item == null ||
                !item.TryGetValue(name, out var value) ||
                value == null ||
                string.IsNullOrWhiteSpace(value.N))
                return null;

            return value.N;
        }

        public static async Task<ReferralPayoutPolicyDb>
        SeedDefaultReferralPayoutPolicyAsync(
            ILambdaContext context)
        {
            var db =
                Utility.Model
                    .PocoDynamoFactory
                    .GetClient(context);

            // --------------------------------------
            // already exists?
            // --------------------------------------
            ReferralPayoutPolicyDb existing =
                await ReferralPolicyResolver
                    .GetPayoutPolicyByCodeAsync(
                        "default-policy",
                        context);

            if (existing != null)
                return existing;

            long nowEpochMs =
                DateTimeOffset.UtcNow
                    .ToUnixTimeMilliseconds();

            ReferralPayoutPolicyDb policy =
                new ReferralPayoutPolicyDb
                {
                    PolicyID =
                        Guid.NewGuid()
                            .ToString(),

                    PolicyCode =
                        "default-policy",

                    PolicyName =
                        "Default Relaxed Policy",

                    Description =
                        "Launch default payout policy with minimal restrictions for nonprofit growth.",

                    StatusState =
                        StatusStateType.StatusToString(StatusStateType.Type.Active),

                    // ---------------------------------
                    // Payout window
                    // ---------------------------------
                    RequireWithinPayoutWindow =
                        false,

                    PayoutStartEpochMs =
                        null,

                    PayoutEndEpochMs =
                        null,

                    PayoutWindowBasis =
                        "commission_earned_date",

                    // ---------------------------------
                    // Validation
                    // ---------------------------------
                    BlockSelfReferral =
                        true,

                    RequireVerifiedNonprofit =
                        false,

                    RequireFirstDonation =
                        true,

                    MinimumRaisedAmount =
                        0m,

                    MinimumDonationCount =
                        0,

                    RequireReferrerAccountActive =
                        true,

                    RequireRefereeAccountActive =
                        true,

                    RequireNoOpenDisputes =
                        false,

                    // ---------------------------------
                    // Hold / payout
                    // ---------------------------------
                    RequireHoldPeriodComplete =
                        true,

                    HoldDays =
                        30,

                    MinimumPayoutAmount =
                        0m,

                    // ---------------------------------
                    // Audit
                    // ---------------------------------
                    CreateDateEpochMs =
                        nowEpochMs,

                    UpdateDateEpochMs =
                        nowEpochMs
                };

            await db.PutItemAsync(policy);

            return policy;
        }

        public static async Task<string> GenerateReferralPolicyCodeAsync(
            ILambdaContext context, string prefix = "POL")
        {
            string policyCode = "";

            try
            {
                int retry = 0;
                bool done = false;

                do
                {
                    // prefix policy code
                    policyCode =
                        $"{prefix}{FormatValue.GenerateAlphaNumericCode()}";

                    if (FormatValue.NotEmptyValue(policyCode))
                    {
                        ReferralPayoutPolicyDb
                            existingPolicy =
                                await ReferralPolicyResolver
                                    .GetPayoutPolicyByCodeAsync(
                                        policyCode,
                                        context);

                        if (FormatValue.IsNull(
                            existingPolicy))
                        {
                            done = true;
                        }
                    }

                    retry++;

                } while (
                    retry < 10 &&
                    !done);

                if (retry >= 10)
                {
                    throw ResponseStatusFactory
                        .Failed(
                            $"Failed to generate a unique policy code after {retry} attempts!");
                }
            }
            catch (Exception ex)
                when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "ReferralOperation::GenerateReferralPolicyCodeAsync",
                    ex,
                    context);

                throw;
            }

            return policyCode;
        }

        public static async Task<string> GenerateReferralProgramCodeAsync(
            ILambdaContext context,
            string prefix = "RPG")
        {
            string programCode = "";

            try
            {
                int retry = 0;
                bool done = false;

                do
                {
                    // prefix policy code
                    programCode =
                        $"{prefix}{FormatValue.GenerateAlphaNumericCode()}";

                    if (FormatValue.NotEmptyValue(programCode))
                    {
                        ReferralProgramDb
                            existingProgram =
                                await ReferralProgramResolver
                                    .GetByCodeAsync(
                                        programCode,
                                        context);

                        if (FormatValue.IsNull(
                            existingProgram))
                        {
                            done = true;
                        }
                    }

                    retry++;

                } while (
                    retry < 10 &&
                    !done);

                if (retry >= 10)
                {
                    throw ResponseStatusFactory
                        .Failed(
                            $"Failed to generate a unique policy code after {retry} attempts!");
                }
            }
            catch (Exception ex)
                when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "ReferralOperation::GenerateReferralProgramCodeAsync",
                    ex,
                    context);

                throw;
            }

            return programCode;
        }

        private static ReferralPayoutPolicyDb MapPayoutPolicy(
            Dictionary<string, AttributeValue> item)
        {
            if (item == null)
                return null;

            return new ReferralPayoutPolicyDb
            {
                PolicyID =
                    GetS(item, "PolicyID"),

                PolicyCode =
                    GetS(item, "PolicyCode"),

                PolicyName =
                    GetS(item, "PolicyName"),

                Description =
                    GetS(item, "Description"),

                StatusState =
                    GetS(
                        item,
                        "StatusState",
                        StatusStateType.StatusToString(
                            StatusStateType.Type.Active)),

                // targeting
                ReferrerAccountID =
                    GetS(item, "ReferrerAccountID"),

                ProgramID =
                    GetS(item, "ProgramID"),

                EffectiveStartEpochMs =
                    GetLong(
                        item,
                        "EffectiveStartEpochMs",
                        0),

                EffectiveEndEpochMs =
                    GetNullableLong(
                        item,
                        "EffectiveEndEpochMs"),

                // payout window
                PayoutStartEpochMs =
                    GetNullableLong(
                        item,
                        "PayoutStartEpochMs"),

                PayoutEndEpochMs =
                    GetNullableLong(
                        item,
                        "PayoutEndEpochMs"),

                PayoutWindowBasis =
                    GetS(
                        item,
                        "PayoutWindowBasis",
                        "commission_earned_date"),

                PayoutWindowDays = GetInt(item, "PayoutWindowDays", 0),

                RequireWithinPayoutWindow =
                    GetBool(
                        item,
                        "RequireWithinPayoutWindow",
                        true),

                // enforcement
                RequireVerifiedNonprofit =
                    GetBool(
                        item,
                        "RequireVerifiedNonprofit",
                        true),

                RequireFirstDonation =
                    GetBool(
                        item,
                        "RequireFirstDonation",
                        true),

                MinimumRaisedAmount =
                    GetDecimal(
                        item,
                        "MinimumRaisedAmount",
                        0m),

                MinimumDonationCount =
                    GetInt(
                        item,
                        "MinimumDonationCount",
                        1),

                BlockSelfReferral =
                    GetBool(
                        item,
                        "BlockSelfReferral",
                        true),

                RequireReferrerAccountActive =
                    GetBool(
                        item,
                        "RequireReferrerAccountActive",
                        true),

                RequireRefereeAccountActive =
                    GetBool(
                        item,
                        "RequireRefereeAccountActive",
                        true),

                RequireNoOpenDisputes =
                    GetBool(
                        item,
                        "RequireNoOpenDisputes",
                        true),

                RequireHoldPeriodComplete =
                    GetBool(
                        item,
                        "RequireHoldPeriodComplete",
                        true),

                MinimumPayoutAmount =
                    GetDecimal(
                        item,
                        "MinimumPayoutAmount",
                        50m),

                HoldDays =
                    GetInt(
                        item,
                        "HoldDays",
                        30),

                // audit
                CreateDateEpochMs =
                    GetLong(
                        item,
                        "CreateDateEpochMs",
                        0),

                UpdateDateEpochMs =
                    GetLong(
                        item,
                        "UpdateDateEpochMs",
                        0),

                Runway =
                    GetS(item, "Runway")
            };
        }

        private static int GetInt(
            Dictionary<string, AttributeValue> item,
            string name,
            int defaultValue)
        {
            string raw =
                GetN(item, name);

            return int.TryParse(
                raw,
                out int result)
                    ? result
                    : defaultValue;
        }

        private static decimal GetDecimal(
            Dictionary<string, AttributeValue> item,
            string name,
            decimal defaultValue)
        {
            string raw =
                GetN(item, name);

            return decimal.TryParse(
                raw,
                out decimal result)
                    ? result
                    : defaultValue;
        }


        public static async Task<decimal> GetPayoutMinimumAmountAsync(
            string accountID,
            ILambdaContext context)
        {

            ReferralInfo referralInfo =
                await GetReferralInfoAsync(
                    accountID,
                    context);

            if (FormatValue.IsNull(referralInfo))
            {
                return 0m;
            }

            ReferralPayoutPolicyDb payoutPolicy =
                await ReferralPolicyResolver.ResolveAsync(
                    accountID,
                    referralInfo?.ProgramID ?? DefaultValue.EMPTY_STRING,
                    context);

            return payoutPolicy?.MinimumPayoutAmount ?? 0m;
        }

        public static async Task<long> GetPayoutHoldPeriodAsync(
            string accountID,
            ILambdaContext context)
        {
            ReferralInfo referralInfo =
                await GetReferralInfoAsync(
                    accountID,
                    context);

            if (FormatValue.IsNull(referralInfo))
            { 
                return 0;
            }

            ReferralPayoutPolicyDb payoutPolicy =
                await ReferralPolicyResolver.ResolveAsync(
                    accountID,
                    referralInfo?.ProgramID ?? DefaultValue.EMPTY_STRING,
                    context);

            return payoutPolicy?.HoldDays ?? 0;
        }

        public static async Task<List<ReferralRedemptionDb>>
            GetReferralRedemptionsAsync(
                string referrerAccountID,
                ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Referrer account ID is required.");
            }

            var redemptions =
                new List<ReferralRedemptionDb>();

            var attributeValues =
                new Dictionary<string, AttributeValue>
                {
            {
                ":v_ReferrerAccountID",
                new AttributeValue(referrerAccountID)
            }
                };

            var request =
                new QueryRequest
                {
                    TableName = "ReferralRedemption",
                    IndexName = "ReferrerAccountID-index",
                    KeyConditionExpression =
                        "ReferrerAccountID = :v_ReferrerAccountID",
                    ExpressionAttributeValues =
                        attributeValues
                };

            IAsyncEnumerable<ReferralRedemptionDb> results =
                DbCRUD<ReferralRedemptionDb>.QueryAsync(
                    request,
                    context);

            if (results != null)
            {
                await foreach (
                    ReferralRedemptionDb redemption in results)
                {
                    if (redemption != null)
                    {
                        redemptions.Add(redemption);
                    }
                }
            }

            return redemptions;
        }


        private static DateTime GetRedemptionHistoryDate(
            ReferralRedemptionDb redemption)
        {
            if (redemption == null)
            {
                return DateTime.MinValue;
            }

            if (redemption.PaidDate.HasValue)
            {
                return redemption.PaidDate.Value;
            }

            if (redemption.ProcessingDate.HasValue)
            {
                return redemption.ProcessingDate.Value;
            }

            if (redemption.RequestedDate != default)
            {
                return redemption.RequestedDate;
            }

            if (redemption.LastUpdate != default)
            {
                return redemption.LastUpdate;
            }

            if (redemption.CreateDate != default)
            {
                return redemption.CreateDate;
            }

            return DateTime.MinValue;
        }
    }
}
