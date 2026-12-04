using Amazon.DynamoDBv2;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ServiceStack.Aws.DynamoDb;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.Referral.Model
{
    public static class ReferralMigrationService
    {
        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo Db => new PocoDynamo(DbClient);

        public static int BackfillReferralAttributions(
            string runway,
            ILambdaContext context)
        {
            List<ReferralDb> oldRows = Db.ScanAll<ReferralDb>()
                .Where(x => x.Runway == runway)
                .ToList();

            if (oldRows.Count == 0)
                return 0;

            int migratedCount = 0;

            foreach (ReferralDb oldRow in oldRows)
            {
                if (oldRow == null)
                    continue;

                ReferralAttributionDb newRow = ReferralAttributionMapper.ToAttribution(oldRow);
                if (newRow == null)
                    continue;

                ReferralAttributionDb existing = Db.GetItem<ReferralAttributionDb>(newRow.AttributionID);
                if (existing != null)
                    continue;

                Db.PutItem(newRow);
                migratedCount++;
            }

            return migratedCount;
        }
    }
}