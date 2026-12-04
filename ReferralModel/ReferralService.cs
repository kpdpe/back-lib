using Amazon.DynamoDBv2;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.Referral.Model
{
    public static class ReferralService
    {
        private const string OperationName = "ReferralService";
        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo CreateDb()
        {
            return new PocoDynamo(DbClient);
        }

        public static ReferralAttributionDb CreateAttribution(
            string referrerID,
            string refereeID,
            string refereeName,
            string refereeSubscription,
            string referralCode,
            string programID,
            string programName,
            string attributionSource,
            string runway,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerID))
                throw new Exception($"{OperationName}::CreateAttribution - referrerID is required.");

            if (FormatValue.EmptyValue(runway))
                throw new Exception($"{OperationName}::CreateAttribution - runway is required.");

            DateTime utcNow = DateTime.UtcNow;

            var row = new ReferralAttributionDb
            {
                ReferrerID = referrerID,
                RefereeID = refereeID ?? DefaultValue.EMPTY_STRING,
                ReferralCode = referralCode ?? DefaultValue.EMPTY_STRING,
                ProgramID = programID ?? DefaultValue.EMPTY_STRING,
                ProgramName = programName ?? DefaultValue.EMPTY_STRING,
                CreateDate = utcNow,
                LastUpdate = utcNow,
                Runway = runway
            };

            var db = CreateDb();
            db.PutItem(row);

            return row;
        }

        public static ReferralAttributionDb GetById(
            string refereeID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(refereeID))
                return null;

            var db = CreateDb();
            return db.GetItem<ReferralAttributionDb>(refereeID);
        }

        public static ReferralAttributionDb Save(
            ReferralAttributionDb row,
            ILambdaContext context)
        {
            if (row == null)
                throw new Exception($"{OperationName}::Save - row is required.");

            row.LastUpdate = DateTime.UtcNow;

            var db = CreateDb();
            db.PutItem(row);

            return row;
        }

        public static ReferralAttributionDb Deactivate(
            string referralID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referralID))
                throw new Exception($"{OperationName}::Deactivate - refereeID is required.");

            var db = CreateDb();
            ReferralAttributionDb row = db.GetItem<ReferralAttributionDb>(referralID);

            if (row == null)
                return null;

            row.LastUpdate = DateTime.UtcNow;

            db.PutItem(row);
            return row;
        }
    }
}