using Amazon.DynamoDBv2;
using ScanPay.DataModel.Model;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public static class DynamoBootstrap
    {
        private static readonly Lazy<IAmazonDynamoDB> _dynamo = new(() => new AmazonDynamoDBClient());

        private static readonly Lazy<IPocoDynamo> _poco = new(() =>
        {
            var db = new PocoDynamo(_dynamo.Value);
            db.RegisterTable<ConversationDb>();
            db.RegisterTable<ConversationEventDb>();
            return db;

        });

        public static IAmazonDynamoDB Dynamo => _dynamo.Value;
        public static IPocoDynamo Poco => _poco.Value;
    }
}
