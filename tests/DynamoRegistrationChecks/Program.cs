using System.Reflection;
using Amazon;
using Amazon.Runtime;
using Amazon.DynamoDBv2;
using ScanPay.Utility.Model;
using ScanPay.DataModel.Model;
using ServiceStack.Aws.DynamoDb;



var factory = typeof(DbCRUD<DonorContactDb>).GetMethod("CreatePocoDynamo", BindingFlags.Static | BindingFlags.NonPublic)!;
using var client = new AmazonDynamoDBClient(new AnonymousAWSCredentials(), RegionEndpoint.USEast1);
PocoDynamo Create() => (PocoDynamo)factory.Invoke(null, new object[] { client })!;
Create();
var original = DynamoMetadata.GetTable<DonorContactDb>();
Create();
Console.WriteLine($"Repeated initialization preserves metadata: {ReferenceEquals(original, DynamoMetadata.GetTable<DonorContactDb>())}");
int failures = 0;
var errors = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
await Task.WhenAll(Enumerable.Range(0, 8).Select(worker => Task.Run(() => {
    for (int i = 0; i < 3000; i++) {
        try {
            Create();
            var metadata = DynamoMetadata.GetTable<DonorContactDb>();
            if (metadata == null) throw new Exception("Missing metadata");
        } catch (Exception ex) {
            Interlocked.Increment(ref failures);
            errors.AddOrUpdate(ex.GetBaseException().Message, 1, (_, count) => count + 1);
        }
    }
})));
Console.WriteLine($"Concurrent metadata checks: 24000; failures: {failures}");
foreach (var error in errors) Console.WriteLine($"{error.Value}: {error.Key}");
if (failures != 0 || !ReferenceEquals(original, DynamoMetadata.GetTable<DonorContactDb>())) Environment.Exit(1);
