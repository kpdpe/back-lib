using Amazon.DynamoDBv2;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.Referral.Model
{
    public static class ReferralLookupService
    {
        private const string OperationName = "ReferralLookupService";
        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo Db => new PocoDynamo(DbClient);

        public static ReferralAttributionDb GetActiveAttribution(
            string referrerAccountID,
            string refereeAccountID,
            string organizationID,
            string campaignID,
            string subscriptionID,
            string runway,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(runway))
                throw new Exception($"{OperationName}::GetActiveAttribution - runway is required.");

            ReferralAttributionDb attribution = FindAttribution(
                referrerAccountID,
                refereeAccountID,
                organizationID,
                campaignID,
                subscriptionID,
                runway,
                context);

            if (attribution != null)
                return attribution;

            ReferralDb oldReferral = FindLegacyReferral(
                referrerAccountID,
                refereeAccountID,
                runway,
                context);

            if (oldReferral == null)
                return null;

            ReferralAttributionDb migrated = ReferralAttributionMapper.ToAttribution(oldReferral);
            if (migrated == null)
                return null;

            ReferralAttributionDb existing = Db.GetItem<ReferralAttributionDb>(migrated.AttributionID);
            if (existing != null)
                return existing;

            Db.PutItem(migrated);
            return migrated;
        }

        private static ReferralAttributionDb FindAttribution(
            string referrerAccountID,
            string refereeAccountID,
            string organizationID,
            string campaignID,
            string subscriptionID,
            string runway,
            ILambdaContext context)
        {
            List<ReferralAttributionDb> rows = Db.ScanAll<ReferralAttributionDb>().ToList();
            DateTime utcNow = DateTime.UtcNow;

            IEnumerable<ReferralAttributionDb> candidates = rows
                .Where(x => x != null)
                .Where(x => string.Equals(x.Runway, runway, StringComparison.OrdinalIgnoreCase))
                .Where(x => x.IsActive)
                .Where(x => !x.EndDate.HasValue || x.EndDate.Value >= utcNow)
                .Where(x => !x.StartDate.HasValue || x.StartDate.Value <= utcNow);

            if (!FormatValue.EmptyValue(referrerAccountID))
                candidates = candidates.Where(x => x.ReferrerAccountID == referrerAccountID);

            if (!FormatValue.EmptyValue(refereeAccountID))
            {
                ReferralAttributionDb row = candidates
                    .Where(x => x.RefereeAccountID == refereeAccountID)
                    .OrderByDescending(x => x.CreateDate)
                    .FirstOrDefault();

                if (row != null)
                    return row;
            }

            return null;
        }

        private static ReferralDb FindLegacyReferral(
            string referrerAccountID,
            string refereeAccountID,
            string runway,
            ILambdaContext context)
        {
            List<ReferralDb> rows = Db.ScanAll<ReferralDb>().ToList();

            IEnumerable<ReferralDb> candidates = rows
                .Where(x => x != null)
                .Where(x => string.Equals(x.Runway, runway, StringComparison.OrdinalIgnoreCase));

            if (!FormatValue.EmptyValue(referrerAccountID))
                candidates = candidates.Where(x => x.ReferrerID == referrerAccountID);

            if (!FormatValue.EmptyValue(refereeAccountID))
                candidates = candidates.Where(x => x.RefereeID == refereeAccountID);

            return candidates
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefault();
        }
    }
}