using Amazon.DynamoDBv2;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.Referral.Model
{
    public static class ReferralCodeBackfillService
    {
        private const string OperationName = "ReferralCodeBackfillService";
        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo CreateDb()
        {
            return new PocoDynamo(DbClient);
        }

        public static int BackfillProgramID(
            string defaultProgramID,
            string defaultProgramName,
            ILambdaContext context)
        {
            string runway = AWSBaseClass.GetAlias(context);
            if (FormatValue.EmptyValue(runway))
                throw new Exception($"{OperationName}::BackfillProgramID - runway is required.");

            var db = CreateDb();

            List<ReferralCodeDb> codes = db.ScanAll<ReferralCodeDb>()
                .Where(x => x != null)
                .Where(x => string.Equals(x.Runway, runway, StringComparison.OrdinalIgnoreCase))
                .Where(x => FormatValue.EmptyValue(x.ProgramID))
                .ToList();

            int updated = 0;

            foreach (var code in codes)
            {
                string programID = ResolveProgramIDFromReferralHistory(
                    code.ReferralCode,
                    context);

                if (FormatValue.EmptyValue(programID))
                    programID = defaultProgramID;

                if (FormatValue.EmptyValue(programID))
                    continue;

                ReferralProgramDb program = db.GetItem<ReferralProgramDb>(programID);

                code.ProgramID = programID;
                code.ProgramName = program?.Name ?? defaultProgramName ?? DefaultValue.EMPTY_STRING;
                code.LastUpdate = DateTime.UtcNow;

                db.PutItem(code);
                updated++;
            }

            return updated;
        }

        private static string ResolveProgramIDFromReferralHistory(
            string referralCode,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referralCode))
                return DefaultValue.EMPTY_STRING;

            string runway = AWSBaseClass.GetAlias(context);
            var db = CreateDb();

            List<ReferralAttributionDb> referrals = db.ScanAll<ReferralAttributionDb>()
                .Where(x => x != null)
                .Where(x => string.Equals(x.Runway, runway, StringComparison.OrdinalIgnoreCase))
                .Where(x => !FormatValue.EmptyValue(x.ProgramID))
                .Where(x => string.Equals(
                    (x.ReferralCode ?? string.Empty).Trim().ToUpperInvariant(),
                    (referralCode ?? string.Empty).Trim().ToUpperInvariant(),
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.CreateDate)
                .ToList();

            if (referrals.Count == 0)
                return DefaultValue.EMPTY_STRING;

            // pick most recent (or could do most frequent)
            return referrals.First().ProgramID;
        }
    }
}