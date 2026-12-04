using Amazon.DynamoDBv2;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using System;

namespace ScanPay.Referral.Model
{
    public static class ReferralAttributionService
    {
        private const string OperationName = "ReferralAttributionService";
        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo Db => new PocoDynamo(DbClient);

        public static ReferralAttributionDb Create(
            string referrerAccountID,
            string refereeAccountID,
            string refereeName,
            string refereeSubscription,
            string referralCode,
            string programID,
            string programName,
            string programCode,
            string attributionSource,
            ILambdaContext context)
        {
            const string operation = "ReferralAttributionService.Create";

            string runway = AWSBaseClass.GetAlias(context);

            if (FormatValue.EmptyValue(referrerAccountID))
                throw new Exception($"{operation} - referrerAccountID is required.");

            if (FormatValue.EmptyValue(refereeAccountID))
                throw new Exception($"{operation} - refereeAccountID is required.");

            if (FormatValue.EmptyValue(runway))
                throw new Exception($"{operation} - runway is required.");

            if (string.Equals(referrerAccountID, refereeAccountID, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"{operation} - referrer and referee cannot be the same account.");

            ReferralAttributionDb existing = GetById(
                attributionID: refereeAccountID,
                context: context);

            if (existing != null)
            {
                Logger.Info(
                    $"{operation}: Attribution already exists. " +
                    $"RefereeID={existing.RefereeID}, ReferrerID={existing.ReferrerID}, ProgramID={existing.ProgramID}",
                    context);

                return existing;
            }

            DateTime utcNow = DateTime.UtcNow;

            var row = new ReferralAttributionDb
            {
                RefereeID = refereeAccountID,
                ReferrerID = referrerAccountID,

                RefereeName = refereeName ?? DefaultValue.EMPTY_STRING,
                Subscription = refereeSubscription ?? DefaultValue.EMPTY_STRING,

                ReferralCode = referralCode ?? DefaultValue.EMPTY_STRING,

                ProgramID = programID ?? DefaultValue.EMPTY_STRING,
                ProgramName = programName ?? DefaultValue.EMPTY_STRING,
                ProgramCode = programCode ?? DefaultValue.EMPTY_STRING,

                AttributionSource = attributionSource ?? DefaultValue.EMPTY_STRING,

                CreateDate = utcNow,
                ReferralActivatedDateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                LastUpdate = utcNow,

                Runway = runway
            };

            Db.PutItem(row);

            Logger.Info(
                $"{operation}: Created attribution. " +
                $"RefereeID={row.RefereeID}, ReferrerID={row.ReferrerID}, " +
                $"ProgramID={row.ProgramID}, ProgramName={row.ProgramName}, " +
                $"ReferralCode={row.ReferralCode}, Source={row.AttributionSource}, Runway={row.Runway}",
                context);

            return row;
        }

        public static ReferralAttributionDb GetById(
            string attributionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(attributionID))
                return null;

            return Db.GetItem<ReferralAttributionDb>(attributionID);
        }

        public static ReferralAttributionDb Deactivate(
            string attributionID,
            ILambdaContext context)
        {
            const string operation = "ReferralAttributionService.Deactivate";

            if (FormatValue.EmptyValue(attributionID))
                throw new Exception($"{operation} - attributionID is required.");

            ReferralAttributionDb row = Db.GetItem<ReferralAttributionDb>(attributionID);

            if (row == null)
            {
                Logger.Info($"{operation}: Attribution not found. RefereeID={attributionID}", context);
                return null;
            }

            row.LastUpdate = DateTime.UtcNow;

            Db.PutItem(row);

            Logger.Info($"{operation}: Attribution updated. RefereeID={row.RefereeID}", context);

            return row;
        }

        public static ReferralAttributionDb Save(
            ReferralAttributionDb row,
            ILambdaContext context)
        {
            const string operation = "ReferralAttributionService.Save";

            if (row == null)
                throw new Exception($"{operation} - row is required.");

            if (FormatValue.EmptyValue(row.RefereeID))
                throw new Exception($"{operation} - row.RefereeID is required.");

            if (FormatValue.EmptyValue(row.ReferrerID))
                throw new Exception($"{operation} - row.ReferrerID is required.");

            if (string.Equals(row.ReferrerID, row.RefereeID, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"{operation} - referrer and referee cannot be the same account.");

            string runway = AWSBaseClass.GetAlias(context);

            if (FormatValue.EmptyValue(row.Runway))
                row.Runway = runway;

            row.LastUpdate = DateTime.UtcNow;

            Db.PutItem(row);

            Logger.Info(
                $"{operation}: Saved attribution. " +
                $"RefereeID={row.RefereeID}, ReferrerID={row.ReferrerID}, ProgramID={row.ProgramID}",
                context);

            return row;
        }
    }
}
