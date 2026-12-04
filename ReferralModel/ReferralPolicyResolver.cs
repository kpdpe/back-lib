using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public static class ReferralPolicyResolver
    {
        private const string DefaultPolicyCode = "default-policy";

        public static async Task<ReferralPayoutPolicyDb> ResolveAsync(
            string referrerAccountID,
            string programID,
            ILambdaContext context)
        {
            string runway = AWSBaseClass.GetAlias(context);

            long nowEpochMs =
                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            // 1. Referrer override
            ReferralPayoutPolicyDb referrerPolicy =
                await GetActiveReferrerPolicyAsync(
                    referrerAccountID,
                    runway,
                    nowEpochMs,
                    context);

            if (referrerPolicy != null)
                return referrerPolicy;

            // 2. Program default
            if (FormatValue.NotEmptyValue(programID))
            {
                ReferralProgramDb program =
                    await ReferralProgramResolver.GetByIDAsync(
                        programID,
                        context);

                if (program != null &&
                    FormatValue.NotEmptyValue(program.DefaultPayoutPolicyCode))
                {
                    ReferralPayoutPolicyDb programPolicy =
                        await GetPayoutPolicyByCodeAsync(
                            program.DefaultPayoutPolicyCode,
                            context);

                    if (programPolicy != null)
                        return programPolicy;
                }
            }

            // 3. System default
            string defaultPayoutPolicyCode = DefaultPolicyCode;

            ApplicationSettings appSettings =
                AppConfigSettings.GetApplicationSettings(context);

            if (FormatValue.NotNull(appSettings) &&
                FormatValue.NotNull(appSettings.ReferralSettings) &&
                FormatValue.NotEmptyValue(appSettings.ReferralSettings.DefaultPayoutPolicyCode))
            {
                defaultPayoutPolicyCode =
                    appSettings.ReferralSettings.DefaultPayoutPolicyCode;
            }

            return await GetPayoutPolicyByCodeAsync(
                defaultPayoutPolicyCode,
                context);
        }

        public static async Task<ReferralPayoutPolicyDb> GetPayoutPolicyByCodeAsync(
            string policyCode,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(policyCode))
                return null;

            var db =
                Utility.Model.PocoDynamoFactory.GetClient(context);

            string runway = AWSBaseClass.GetAlias(context);
            var request =
                new QueryRequest
                {
                    TableName = "ReferralPayoutPolicy",
                    IndexName = "PolicyCode-index",
                    KeyConditionExpression =
                        "PolicyCode = :policyCode",
                    ExpressionAttributeValues =
                        new Dictionary<string, AttributeValue>
                        {
                            [":policyCode"] =
                                new AttributeValue
                                {
                                    S = policyCode
                                }
                        }
                };

            QueryResponse response =
                await db.DynamoDb.QueryAsync(request);

            if (response?.Items == null ||
                response.Items.Count == 0)
                return null;

            return response.Items
                .Select(MapPayoutPolicy)
                .Where(x =>
                    IsActive(x) &&
                    FormatValue.IsEqual(x.Runway, runway))
                .OrderByDescending(x => x.UpdateDateEpochMs)
                .FirstOrDefault();
        }

        private static async Task<ReferralPayoutPolicyDb> GetActiveReferrerPolicyAsync(
            string referrerAccountID,
            string runway,
            long nowEpochMs,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
                return null;

            var db =
                Utility.Model.PocoDynamoFactory.GetClient(context);

            var request =
                new QueryRequest
                {
                    TableName = "ReferralPayoutPolicy",
                    IndexName = "ReferrerAccountID-index",
                    KeyConditionExpression =
                        "ReferrerAccountID = :referrerAccountID",
                    ExpressionAttributeValues =
                        new Dictionary<string, AttributeValue>
                        {
                            [":referrerAccountID"] =
                                new AttributeValue
                                {
                                    S = referrerAccountID
                                }
                        }
                };

            QueryResponse response =
                await db.DynamoDb.QueryAsync(request);

            if (response?.Items == null ||
                response.Items.Count == 0)
                return null;

            return response.Items
                .Select(MapPayoutPolicy)
                .Where(x =>
                    IsActive(x) &&
                    FormatValue.IsEqual(x.Runway, runway) &&
                    x.EffectiveStartEpochMs <= nowEpochMs &&
                    (!x.EffectiveEndEpochMs.HasValue ||
                     x.EffectiveEndEpochMs.Value >= nowEpochMs))
                .OrderByDescending(x => x.EffectiveStartEpochMs)
                .FirstOrDefault();
        }

        private static bool IsActive(
            ReferralPayoutPolicyDb policy)
        {
            if (policy == null)
                return false;

            return string.Equals(
                policy.StatusState,
                StatusStateType.StatusToString(
                    StatusStateType.Type.Active),
                StringComparison.OrdinalIgnoreCase);
        }

        private static ReferralPayoutPolicyDb MapPayoutPolicy(
            Dictionary<string, AttributeValue> item)
        {
            return new ReferralPayoutPolicyDb
            {
                PolicyID = GetS(item, "PolicyID"),
                PolicyCode = GetS(item, "PolicyCode"),
                PolicyName = GetS(item, "PolicyName"),
                Description = GetS(item, "Description"),

                StatusState = GetS(
                    item,
                    "StatusState",
                    StatusStateType.StatusToString(
                        StatusStateType.Type.Active)),

                Runway = GetS(item, "Runway"),

                ReferrerAccountID = GetS(item, "ReferrerAccountID"),

                EffectiveStartEpochMs =
                    GetLong(item, "EffectiveStartEpochMs", 0),

                EffectiveEndEpochMs =
                    GetNullableLong(item, "EffectiveEndEpochMs"),

                PayoutStartEpochMs =
                    GetNullableLong(item, "PayoutStartEpochMs"),

                PayoutEndEpochMs =
                    GetNullableLong(item, "PayoutEndEpochMs"),

                PayoutWindowBasis =
                    GetS(item, "PayoutWindowBasis", "commission_earned_date"),

                RequireWithinPayoutWindow =
                    GetBool(item, "RequireWithinPayoutWindow", true),

                PayoutWindowDays =
                    GetInt(item, "PayoutWindowDays", 0),

                RequireVerifiedNonprofit =
                    GetBool(item, "RequireVerifiedNonprofit", true),

                RequireFirstDonation =
                    GetBool(item, "RequireFirstDonation", true),

                MinimumRaisedAmount =
                    GetDecimal(item, "MinimumRaisedAmount", 0m),

                MinimumDonationCount =
                    GetInt(item, "MinimumDonationCount", 1),

                BlockSelfReferral =
                    GetBool(item, "BlockSelfReferral", true),

                RequireReferrerAccountActive =
                    GetBool(item, "RequireReferrerAccountActive", true),

                RequireRefereeAccountActive =
                    GetBool(item, "RequireRefereeAccountActive", true),

                RequireNoOpenDisputes =
                    GetBool(item, "RequireNoOpenDisputes", true),

                RequireHoldPeriodComplete =
                    GetBool(item, "RequireHoldPeriodComplete", true),

                MinimumPayoutAmount =
                    GetDecimal(item, "MinimumPayoutAmount", 50m),

                HoldDays =
                    GetInt(item, "HoldDays", 30),

                CreateDateEpochMs =
                    GetLong(item, "CreateDateEpochMs", 0),

                UpdateDateEpochMs =
                    GetLong(item, "UpdateDateEpochMs", 0)
            };
        }

        private static string GetS(
            Dictionary<string, AttributeValue> item,
            string name,
            string defaultValue = null)
        {
            if (item == null ||
                !item.TryGetValue(name, out AttributeValue value) ||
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
                !item.TryGetValue(name, out AttributeValue value) ||
                value == null)
                return defaultValue;

            return value.BOOL;
        }

        private static int GetInt(
            Dictionary<string, AttributeValue> item,
            string name,
            int defaultValue)
        {
            string raw = GetN(item, name);

            if (int.TryParse(raw, out int result))
                return result;

            return defaultValue;
        }

        private static long GetLong(
            Dictionary<string, AttributeValue> item,
            string name,
            long defaultValue)
        {
            string raw = GetN(item, name);

            if (long.TryParse(raw, out long result))
                return result;

            return defaultValue;
        }

        private static long? GetNullableLong(
            Dictionary<string, AttributeValue> item,
            string name)
        {
            string raw = GetN(item, name);

            if (long.TryParse(raw, out long result))
                return result;

            return null;
        }

        private static decimal GetDecimal(
            Dictionary<string, AttributeValue> item,
            string name,
            decimal defaultValue)
        {
            string raw = GetN(item, name);

            if (decimal.TryParse(raw, out decimal result))
                return result;

            return defaultValue;
        }

        private static string GetN(
            Dictionary<string, AttributeValue> item,
            string name)
        {
            if (item == null ||
                !item.TryGetValue(name, out AttributeValue value) ||
                value == null ||
                string.IsNullOrWhiteSpace(value.N))
                return null;

            return value.N;
        }
    }
}
