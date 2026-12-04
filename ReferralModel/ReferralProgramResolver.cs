using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Referral.Model
{
    public static class ReferralProgramResolver
    {
        private const string DefaultPolicyCode = "default-policy";

        public static async Task<ReferralProgramDb> GetByIDAsync(
            string programID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(programID))
                return null;

            var db =
                Utility.Model
                    .PocoDynamoFactory
                    .GetClient(context);

            return await db.GetItemAsync<ReferralProgramDb>(
                programID);
        }

        public static async Task<ReferralProgramDb> GetByCodeAsync(
            string programCode,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(programCode))
                return null;

            var db =
                Utility.Model
                    .PocoDynamoFactory
                    .GetClient(context);

            var request =
                new QueryRequest
                {
                    TableName =
                        "ReferralProgram",

                    IndexName =
                        "ProgramCode-index",

                    KeyConditionExpression =
                        "ProgramCode = :programCode",

                    ExpressionAttributeValues =
                        new Dictionary<string, AttributeValue>
                        {
                            [":programCode"] =
                                new AttributeValue
                                {
                                    S = programCode
                                }
                        }
                };

            QueryResponse response =
                await db.DynamoDb.QueryAsync(request);

            if (response?.Items == null ||
                response.Items.Count == 0)
                return null;

            return response.Items
                .Select(MapReferralProgram)
                .FirstOrDefault();
        }

        public static async Task<ReferralProgramDb> ResolveAsync(
            string programID,
            string programCode,
            ILambdaContext context)
        {
            ReferralProgramDb program = null;

            if (FormatValue.NotEmptyValue(programID))
            {
                program =
                    await GetByIDAsync(
                        programID,
                        context);

                if (program != null)
                    return program;
            }

            if (FormatValue.NotEmptyValue(programCode))
            {
                program =
                    await GetByCodeAsync(
                        programCode,
                        context);

                if (program != null)
                    return program;
            }

            return null;
        }

        private static ReferralProgramDb MapReferralProgram(
            Dictionary<string, AttributeValue> item)
        {
            return new ReferralProgramDb
            {
                ProgramID =
                    GetS(item, "ProgramID"),

                AccountID =
                    GetS(
                        item,
                        "AccountID",
                        AppConfigSettings.MASTER_ACCOUNT_ID),

                ProgramCode =
                    GetS(item, "ProgramCode"),

                Name =
                    GetS(item, "Name"),

                Description =
                    GetS(item, "Description"),

                CodeAttributes =
                    null,

                CreateDate =
                    GetDateTime(
                        item,
                        "CreateDate",
                        DefaultValue.UtcNow()),

                LastUpdate =
                    GetDateTime(
                        item,
                        "LastUpdate",
                        DefaultValue.UtcNow()),

                StartDate =
                    GetNullableDateTime(
                        item,
                        "StartDate"),

                EndDate =
                    GetNullableDateTime(
                        item,
                        "EndDate"),

                Runway =
                    GetS(item, "Runway"),

                DefaultPayoutPolicyCode =
                    GetS(item, "DefaultPayoutPolicyCode"),

                StatusState =
                    GetS(item, "StatusState", "active")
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

        private static DateTime GetDateTime(
            Dictionary<string, AttributeValue> item,
            string name,
            DateTime defaultValue)
        {
            string raw =
                GetS(item, name);

            if (DateTime.TryParse(raw, out DateTime result))
                return result;

            return defaultValue;
        }

        private static DateTime? GetNullableDateTime(
            Dictionary<string, AttributeValue> item,
            string name)
        {
            string raw =
                GetS(item, name);

            if (DateTime.TryParse(raw, out DateTime result))
                return result;

            return null;
        }
    }
}