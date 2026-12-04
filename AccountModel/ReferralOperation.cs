using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.Account.Model
{
    public class ReferralOperation
    {
        public static Referral ReferralFromDb(ReferralDb dbReferral, ILambdaContext context)
        {
            Referral referral = null;

            if (FormatValue.NotNull(dbReferral))
            {
                referral = new Referral()
                {
                    RefereeID = dbReferral.RefereeID,
                    ReferralID = dbReferral.ReferralID,
                    ReferrerID = dbReferral.ReferrerID,
                    CreateDate = dbReferral.CreateDate,
                    LastUpdate = dbReferral.LastUpdate,
                    ProgramID = dbReferral.ProgramID,
                    ProgramName = dbReferral.ProgramName,
                    RefereeDiscountedAmount = dbReferral.RefereeDiscountedAmount,
                    ReferrerCode = dbReferral.ReferrerCode,
                    ReferrerRewardAmount = dbReferral.ReferrerRewardAmount
                };
            }

            return referral;
        }

        public static async Task<List<Referral>> GetReferralsAsync(string referrerID, ILambdaContext context, bool useCache = true)
        {
            List<Referral> referrals = null;
            try
            {
                if (FormatValue.NotEmptyValue(referrerID))
                {
                    if (useCache)
                    {
                        referrals = MemcachedStore.Get<List<Referral>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.REFERRALS_FORMAT_KEY, referrerID), context);
                    }

                    if (FormatValue.IsNull(referrals))
                    {
                        referrals = new List<Referral>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_ReferrerID", new AttributeValue(referrerID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Referral",
                            IndexName = "ReferrerID-index",
                            KeyConditionExpression = "ReferrerID = :v_ReferrerID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<ReferralDb> referralDbs = DbCRUD<ReferralDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(referralDbs))
                        {
                            await foreach (ReferralDb referralDb in referralDbs)
                            {
                                referrals.Add(ReferralFromDb(referralDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(referrals))
                                {
                                    if (referrals.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<Referral>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.REFERRALS_FORMAT_KEY, referrerID), referrals, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::GetReferrals", ex, context);
            }

            return referrals;
        }

        public static async Task<bool> ReferralExistsAsync(string referrerID, string refereeID, ILambdaContext context)
        {
            // 1 referrer per 1 referee 
            List<Referral> referrals = await GetReferralsAsync(referrerID, context);
            Referral referral = referrals.Find(item => FormatValue.IsEqual(item.RefereeID, refereeID));
            return FormatValue.NotNull(referral);
        }

        public static async Task<string> CreateReferralAsync(Referral referral, ILambdaContext context)
        {
            string referralID = "";
            try
            {
                if (FormatValue.NotNull(referral))
                {
                    // is there already a referee from the refre
                    if (!await ReferralExistsAsync(referral.ReferrerID, referral.RefereeID, context))
                    {
                        referralID = FormatValue.NewID();
                        ReferralDb dbReferral = new ReferralDb()
                        {
                            RefereeID = referral.RefereeID,
                            ReferrerID = referral.ReferrerID,
                            ReferralID = referralID,
                            ProgramID = referral.ProgramID,
                            ProgramName = referral.ProgramName,
                            ReferrerCode = referral.ReferrerCode
                        };

                        await DbCRUD<ReferralDb>.CreateAsync(dbReferral, context);
                        await RefreshReferralCacheAsync(referralID, context, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::CreateReferral", ex, context);
            }

            return referralID;
        }

        public static async Task UpdateReferralAsync(string referralID, Referral referral, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(referralID))
                {
                    ReferralDb dbReferral = await DbCRUD<ReferralDb>.ReadAsync(referralID, context);
                    if (FormatValue.NotNull(dbReferral))
                    {
                        await DbCRUD<ReferralDb>.UpdateAsync(referralID, context, put: () =>
                            new ReferralDb
                            {
                                ProgramName = dbReferral.ProgramName,
                                ReferrerCode = dbReferral.ReferrerCode,
                                RefereeDiscountedAmount = dbReferral.RefereeDiscountedAmount,
                                ReferrerRewardAmount = dbReferral.ReferrerRewardAmount,
                                LastUpdate = DefaultValue.UtcNow()

                            });

                        await RefreshReferralCacheAsync(referralID, context, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::UpdateReferrals", ex, context);
            }
        }

        public static async Task RefreshReferralCacheAsync(string referrerID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<Referral> referrals = null;

            if (FormatValue.NotEmptyValue(referrerID))
            {
                if (checkCacheExists)
                {
                    referrals = MemcachedStore.Get<List<Referral>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.REFERRALS_FORMAT_KEY, referrerID), context);
                }

                if (FormatValue.NotNull(referrals) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    referrals = await GetReferralsAsync(referrerID, context, false);

                    if (referrals.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<Referral>>(MemcachedStore.GetCacheKey(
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
                    Code = dbReferralProgram.Code,
                    CodeAttributes = dbReferralProgram.CodeAttributes,
                    Description = dbReferralProgram.Description,
                    EndDate = dbReferralProgram.EndDate,
                    Name = dbReferralProgram.Name,
                    StartDate = dbReferralProgram.StartDate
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
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::GetReferralProgramsAsync", ex, context);
            }

            return programs;
        }

        public static async Task<ReferralProgram> GetReferralProgramAsync(string programID, ILambdaContext context)
        {
            ReferralProgram program = null;
            try
            {
                if (FormatValue.NotEmptyValue(programID))
                {
                    List<ReferralProgram> programs = await GetReferralProgramsAsync(context);

                    if (FormatValue.NotNull(programs)) 
                    {
                        program = programs.Find(item => FormatValue.IsEqual(item.ProgramID, programID));
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::GetReferralProgramAsync", ex, context);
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
                            Code = program.Code,
                            CodeAttributes = program.CodeAttributes,
                            StartDate = program.StartDate,
                            EndDate = program.EndDate,
                            Description = program.Description
                        };

                        await DbCRUD<ReferralProgramDb>.CreateAsync(dbProgram, context);
                        await RefreshReferralProgramCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::CreateReferralProgramAsync", ex, context);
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
                                Name = dbProgram.Name,
                                Description = dbProgram.Description,
                                Code = dbProgram.Code,
                                CodeAttributes = dbProgram.CodeAttributes,
                                StartDate = dbProgram.StartDate,
                                EndDate = dbProgram.EndDate,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshReferralProgramCacheAsync(context, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::UpdateReferralProgramAsync", ex, context);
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
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("ReferralOperation::RemoveReferralProgramAsync", ex, context);
            }
        }

        public static async Task RefreshReferralProgramCacheAsync(ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<ReferralProgram> programs = null;

            if (checkCacheExists)
            {
                programs = MemcachedStore.Get<List<ReferralProgram>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.REFERRALS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), context);
            }

            if (FormatValue.NotNull(programs) || (!checkCacheExists))
            {
                // cache exists, refresh it
                programs = await GetReferralProgramsAsync(context, false);

                if (programs.Count >= 0)
                {
                    MemcachedStore.AddOrUpdate<List<ReferralProgram>>(MemcachedStore.GetCacheKey(
                        MemcachedStore.REFERRALS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), programs, context);
                }
            }
        }
    }
}
