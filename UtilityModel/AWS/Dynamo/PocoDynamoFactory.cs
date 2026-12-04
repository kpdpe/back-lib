using Amazon.DynamoDBv2;
using ServiceStack.Aws.DynamoDb;
using Amazon.Lambda.Core;
using System;

namespace ScanPay.Utility.Model
{
    public static class PocoDynamoFactory
    {
        private static AmazonDynamoDBClient? _client;
        private static PocoDynamo? _db;
        private static ILambdaContext? _context = null;

        public static PocoDynamo GetClient(ILambdaContext? context = null)
        {
            _context = context;

            if (_db != null)
            {
                return _db;
            }

            try
            {
                if (_client == null)
                {
                    _client = new AmazonDynamoDBClient();
                }

                _db = new PocoDynamo(_client)
                {
                    ConsistentRead = false
                };

                return _db;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogError($"ERROR: PocoDynamoFactory::GetClient: {ex}");
                throw;
            }
        }
    }
}
