using Amazon;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using ServiceStack;
using ServiceStack.Aws.S3;
using ServiceStack.Script;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model.AWS
{
    public class S3CloudStorage : AWSBaseClass
    {
        //private const string CROSS_ACCOUNTS_BUCKET = "scanpay-cross-accounts";
        //private const string CONTENT_BUCKET = "scanpay-content";

        // content files used for displaying contents with replaceable tokens 
        private const string _contentKey = "json/{0}";

        // json file for account credentials
        private const string _deployCredentials = "credentials/{0}";

        protected S3Config? _config = null;

        public S3CloudStorage(ILambdaContext? context)
            : base(context)
        {
            _config = new S3Config(context);
        }

        public S3CloudStorage(string accessKey, string accessSecret, ILambdaContext? context)
            : base(context)
        {
            _config = new S3Config(accessKey, accessSecret, GetRegion(context), context);
        }

        public static string GetContentBucket(ILambdaContext? context)
        {
            string contentBucket = $"scanpay-content-{GetAccountNumber(context)}";

            string appName = GetAliasApp(context);
            if (FormatValue.NotEmptyValue(appName))
            {
                if (FormatValue.NotEqual(appName, "spay"))
                {
                    contentBucket = $"{appName}-content-{GetAccountNumber(context)}";
                }
            }

            return contentBucket;
        }

        public static string GetRootBucket(ILambdaContext? context)
        {
            string contentBucket = $"scanpay-{GetAccountNumber(context)}";

            string appName = GetAliasApp(context);
            if (FormatValue.NotEmptyValue(appName))
            {
                if (FormatValue.NotEqual(appName, "spay"))
                {
                    contentBucket = $"{appName}-{GetAccountNumber(context)}";
                }
            }

            return contentBucket;
        }

        public static string FormatObjectUrl(string bucket, string key)
        {
            return $"https://{bucket}.s3.amazonaws.com/{key}";
        }

        public static string FormatObjectUri(string bucket, string key)
        {
            return $"s3://{bucket}/{key}";
        }

        public static string FormatFileKey(string accountID, string imageTypeID, string imageType, string folder, string filename)
        {
            string key = "";

            if (FormatValue.NotEmptyValue(imageTypeID))
            {
                key = $"{accountID}/{folder}/{imageType}/{imageTypeID}/{filename}";
            }
            else
            {
                key = $"{accountID}/{folder}/{imageType}/{filename}";
            }

            return key;
        }

        protected string GetCrossAccountBucket(ILambdaContext? context)
        {
            string crossAccountBucket = "scanpay-cross-accounts";

            string appName = GetAliasApp(context);
            if (FormatValue.NotEmptyValue(appName))
            {
                if (FormatValue.NotEqual(appName, "spay"))
                {
                    crossAccountBucket = $"{appName}-cross-accounts";
                }
            }

            return crossAccountBucket;
        }

        // Download file from cloud storage as a base64 string
        public async Task<string> DownloadAsync(S3File file)
        {
            S3Transfer s3Transfer = new S3Transfer(_config, _context);
            return await s3Transfer.base64FromS3Async(file.Bucket, file.Key);
        }

        public async Task UploadAsync(S3File file)
        {
            //!TODO:
            await Task.FromResult(0);
        }

        public async Task<string> GetTemplateContentAsync(string templateName)
        {
            // need to make it runway specific
            string? alias = GetAlias(_context);

            string key = $"message-content/template/{templateName}";
            if (FormatValue.NotEmptyValue(alias)) 
            {
                key = $"message-content/{alias}/template/{templateName}";
            }

            S3Transfer s3Transfer = new S3Transfer(_config, _context);
            return await s3Transfer.GetFileAsync(GetContentBucket(_context), key);
        }

        public async Task<DateTime?> GetTemplateDateTimeAsync(string templateName)
        {
            // need to make it runway specific
            string alias = GetAlias(_context);

            string key = $"message-content/template/{templateName}";
            if (FormatValue.NotEmptyValue(alias))
            {
                key = $"message-content/{alias}/template/{templateName}";
            }

            S3Transfer s3Transfer = new S3Transfer(_config, _context);
            return await GetDateTimeAsync(GetContentBucket(_context), key, _context);
        }


#if false 
        // generic get file from storage
        public async Task<string> GetFileAsync(string bucketPath, string file)
        {
            S3Transfer s3Transfer = new S3Transfer(_config, _context);
            return await s3Transfer.GetFileAsync(bucketPath, file);
        }
#endif

        // get json file from scanpay-content
        public async Task<string> GetContentJsonFileAsync(string file)
        {
            string key = string.Format(_contentKey, file);
            S3Transfer s3Transfer = new S3Transfer(_config, _context);
            return await s3Transfer.GetFileAsync(GetContentBucket(_context), key);
        }

        public async Task<string> GetCrossAccountCredentialFileAsync()
        {
            string crossAccountsJson = "";
            try
            {
                string key = string.Format(_deployCredentials, "cross-accounts.json");
                S3Transfer s3Transfer = new S3Transfer(_config, _context);
                crossAccountsJson = await s3Transfer.GetFileAsync(GetCrossAccountBucket(_context), key);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"S3CloudStorage::GetCrossAccountCredentialFileAsync", ex, _context);
                throw;
            }

            return crossAccountsJson;
        }

        public static async Task<string> DownloadImageAsync(string imageUrl)
        {
            string base64 = "";

            using (HttpClient httpClient = new HttpClient())
            {
                byte[] imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                if (FormatValue.NotNull(imageBytes))
                {
                    base64 = Convert.ToBase64String(imageBytes);
                }
            }

            return base64;
        }

        public static async Task<string?> DownloadTextAsync(string textFileUrl)
        {
            string? fileContent = "";

            using (HttpClient httpClient = new HttpClient())
            {
                byte[] textBytes = await httpClient.GetByteArrayAsync(textFileUrl);
                if (FormatValue.NotNull(textBytes))
                {
                    fileContent = Convert.ToString(textBytes);
                }
            }

            return fileContent;
        }

        public static async Task UploadFailedTransactionAsync(string transactionID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/transaction/giving

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    // format  -> yyyy/month=mm/day=dd
                  
                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/transactions/failed/{runway}/{date}/{transactionID}.json",
#endif
                        Key = $"reporting/transactions/failed/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{transactionID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadFailedTransactionAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadTransactionAsync(string transactionID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/transaction/giving

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/transactions/giving/{runway}/{date}/{transactionID}.json",
#endif
                        Key = $"reporting/transactions/giving/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{transactionID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadTransactionAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadFailedPaymentAsync(string transactionID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/transaction/giving

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/payment/failed/{runway}/{date}/{transactionID}.json",
#endif
                        Key = $"reporting/payment/failed/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{transactionID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadFailedTransactionAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadPaymentAsync(string transactionID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/transaction/giving

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/payment/{runway}/{date}/{transactionID}.json",
#endif
                        Key = $"reporting/payment/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{transactionID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadPaymentsAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadChargeAccountAsync(string chargeAccountID, string chargeType, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/charge-account/

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/charge/{chargeType}/{runway}/{date}/{chargeAccountID}.json",
#endif
                        Key = $"reporting/charge/{chargeType}/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{chargeAccountID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadChargeAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadPayoutAccountAsync(string payoutAccountID, string payoutType, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/payout/

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/payout/{payoutType}/{runway}/{date}/{payoutAccountID}.json",
#endif
                        Key = $"reporting/payout/{payoutType}/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{payoutAccountID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadPayoutAccountAsync", ex, context);
                throw;
            }
        }

        // accountSubscription = $"{accountID}-{subscriptionID}"
        public static async Task UploadSubscriptionInfoAsync(string accountSubscriptionID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/subscription/

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/subscription/{runway}/{date}/{accountSubscriptionID}.json",
#endif
                        Key = $"reporting/subscription/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{accountSubscriptionID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadSubscriptionAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadStoreOrderAsync(string storeOrderID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/store-order/

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/store-order/{runway}/{date}/{storeOrderID}.json",
#endif
                        Key = $"reporting/store-order/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{storeOrderID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadStoreOrderAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadTicketOrderAsync(string ticketOrderID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/ticket-order/

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/ticket-order/{runway}/{date}/{ticketOrderID}.json",
#endif
                        Key = $"reporting/ticket-order/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{ticketOrderID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadTicketOrderAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadRaffleOrderAsync(string raffleOrderID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/raffle-order/

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/raffle-order/{runway}/{date}/{raffleOrderID}.json",
#endif
                        Key = $"reporting/raffle-order/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{raffleOrderID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadRaffleOrderAsync", ex, context);
                throw;
            }
        }

        public static async Task UploadAuctionOrderAsync(string auctionOrderID, string json, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // bucket = app-content-accountNumber
                    // key = reporting/auction-order/

                    string contentBuckt = GetContentBucket(context);
                    string runway = GetAlias(context);
                    string date = FormatValue.Date(DateTime.UtcNow, "yyyyMMdd");

                    var request = new PutObjectRequest
                    {
                        BucketName = contentBuckt,
#if false
                        Key = $"reporting/auction-order/{runway}/{date}/{auctionOrderID}.json",
#endif
                        Key = $"reporting/auction-order/{runway}/year={DateTime.UtcNow.Year}/month={DateTime.UtcNow.Month.ToString("D2")}/day={DateTime.UtcNow.Day.ToString("D2")}/{auctionOrderID}.json",
                        ContentBody = json
                    };

                    var response = await client.PutObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::UploadAuctionOrderAsync", ex, context);
                throw;
            }
        }

        public static async Task DeleteAccountResources(string accountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // content bucket
                    string bucket = GetContentBucket(context);
                    await DeleteFolderAsync(bucket, accountID, context);

                    // html bucket
                    await DeleteFolderAsync($"{bucket}-html", accountID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::DeleteAccountResources", ex, context);
                throw;
            }
        }

        public static async Task MoveAccountResourcesAsync(string sourceAccountID, string destinationAccountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(sourceAccountID) && FormatValue.NotEmptyValue(destinationAccountID))
                {
                    // content bucket
                    string bucket = GetContentBucket(context);
                    await RenameS3FolderAsync(bucket, sourceAccountID, destinationAccountID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::MoveAccountResourcesAsync", ex, context);
                throw;
            }
        }

        public static async Task DeleteFolderAsync(
            string bucket,
            string folderPrefix,
            ILambdaContext context)
        {
            try
            {
                using var client =
                    new AmazonS3Client(
                        RegionEndpoint.GetBySystemName(
                            GetRegion(context)));

                var listRequest =
                    new ListObjectsV2Request
                    {
                        BucketName = bucket,
                        Prefix = folderPrefix
                    };

                ListObjectsV2Response listResponse;

                do
                {
                    listResponse =
                        await client.ListObjectsV2Async(
                            listRequest);

                    foreach (S3Object entry in listResponse.S3Objects)
                    {
                        await client.DeleteObjectAsync(
                            new DeleteObjectRequest
                            {
                                BucketName = bucket,
                                Key = entry.Key
                            });
                    }

                    listRequest.ContinuationToken =
                        listResponse.NextContinuationToken;
                }
                while (listResponse.IsTruncated == true);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "S3CloudStorage::DeleteFolderAsync",
                    ex,
                    context);

                throw;
            }
        }

        public static async Task RenameS3FolderAsync(string bucketName, string oldFolderPrefix, string newFolderPrefix, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // List objects with the old folder prefix
                    var listObjectsRequest = new ListObjectsV2Request
                    {
                        BucketName = bucketName,
                        Prefix = oldFolderPrefix
                    };

                    var listObjectsResponse = await client.ListObjectsV2Async(listObjectsRequest);

                    // Rename each object key by replacing the old folder prefix with the new folder prefix
                    foreach (var s3Object in listObjectsResponse.S3Objects)
                    {
                        var newKey = s3Object.Key.Replace(oldFolderPrefix, newFolderPrefix);

                        var copyObjectRequest = new CopyObjectRequest
                        {
                            SourceBucket = bucketName,
                            SourceKey = s3Object.Key,
                            DestinationBucket = bucketName,
                            DestinationKey = newKey
                        };

                        await client.CopyObjectAsync(copyObjectRequest);

                        // Delete the original object with the old key
                        var deleteObjectRequest = new DeleteObjectRequest
                        {
                            BucketName = bucketName,
                            Key = s3Object.Key
                        };

                        await client.DeleteObjectAsync(deleteObjectRequest);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::RenameS3FolderAsync", ex, context);
                throw;
            }
        }

        public static async Task DeletObjectAsync(string bucket, string key, ILambdaContext context)
        {
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    var request = new DeleteObjectRequest
                    {
                        BucketName = bucket,
                        Key = key,
                    };

                    await client.DeleteObjectAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::DeletObjectAsync", ex, context);
                throw;
            }
        }

        public static string GeneratePreSignedUrl(string bucketName, string objectKey, int expiresInHours, ILambdaContext context, AccountCredentials? credentials=null)
        {
            AmazonS3Client? s3Client = null;

            if (credentials != null)
            {
                s3Client = new AmazonS3Client(credentials.Key, credentials.Secret, RegionEndpoint.GetBySystemName(GetRegion(context)));
            }
            else
            {
                s3Client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context)));
            }

            var request = new GetPreSignedUrlRequest
            {
                BucketName = bucketName,
                Key = objectKey,
                Expires = DateTime.UtcNow.AddHours(expiresInHours),
                Verb = HttpVerb.PUT,    
            };

            return s3Client.GetPreSignedURL(request);
        }

        public static async Task<List<S3File>> GetFolderFilesAsync(string bucket, string folderPrefix, ILambdaContext context)
        {
            List<S3File> files = new List<S3File>();
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    // List objects with the old folder prefix
                    var listObjectsRequest = new ListObjectsV2Request
                    {
                        BucketName = bucket,
                        Prefix = folderPrefix
                    };

                    var listObjectsResponse = await client.ListObjectsV2Async(listObjectsRequest);
                    if (FormatValue.NotNull(listObjectsResponse))
                    {
                        // Rename each object key by replacing the old folder prefix with the new folder prefix
                        foreach (var s3Object in listObjectsResponse.S3Objects)
                        {
                            S3File file = new S3File(s3Object.BucketName, s3Object.Key, context);
                            files.Add(file);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::GetFolderFilesAsync", ex, context);
                throw;
            }

            return files;
        }

        protected static string GetJsonKey(string filename, ILambdaContext context)
        {
            return $"json/{filename}";
        }

        protected static string GetTemplateKey(string filename, ILambdaContext context)
        {
            return $"template/{filename}";
        }

        public static async Task<string> ReadJsonFileAsync(string file, ILambdaContext context)
        {
            return await ReadFileAsync(S3CloudStorage.GetContentBucket(context), GetJsonKey(file,context), context);
        }

        public static async Task<string> ReadTemplateFileAsync(string file, ILambdaContext context)
        {
            return await ReadFileAsync(S3CloudStorage.GetContentBucket(context), GetTemplateKey(file, context), context);
        }

        public static async Task WriteFileAsync(string bucket, string key, string content, ILambdaContext context)
        {
            using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context))))
            {
                try
                {
                    var putRequest = new PutObjectRequest
                    {
                        BucketName = bucket,
                        Key = key,
                        ContentBody = content
                    };

                    var response = await client.PutObjectAsync(putRequest);
                }
                catch (Exception ex) when (ex is not ResponseStatusException)
                {
                    Logger.Error("S3FileClient::WriteFileAsync", ex, context);
                    throw;
                }
            }
        }

        public static async Task<MemoryStream> ReadFileAsStreamAsync(string bucket, string key, ILambdaContext context)
        {
            MemoryStream? stream = null;

            using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context))))
            {
                try
                {
                    var getRequest = new GetObjectRequest
                    {
                        BucketName = bucket,
                        Key = key
                    };

                    using (var response = await client.GetObjectAsync(getRequest))
                    {
                        stream = new MemoryStream();
                        await response.ResponseStream.CopyToAsync(stream);
                    }
                }
                catch (Exception ex) when (ex is not ResponseStatusException)
                {
                    Logger.Error("S3FileClient::ReadFileAsStreamAsync", ex, context);
                    throw;
                }
            }

            return stream;
        }

        public static async Task<string> ReadFileAsync(string bucket, string key, ILambdaContext context)
        {
            string fileContent = "";
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context))))
                {
                    var request = new GetObjectRequest
                    {
                        BucketName = bucket,
                        Key = key
                    };

                    using (GetObjectResponse response = await client.GetObjectAsync(request))
                    {
                        using (StreamReader reader = new StreamReader(response.ResponseStream, Encoding.UTF8))
                        {
                            fileContent = await reader.ReadToEndAsync();
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3FileClient::ReadFileAsync", ex, context);
                throw;
            }

            return fileContent;
        }

        public static async Task<string> ReadFileAsync(string s3Url, ILambdaContext context)
        {
            string fileContent = "";
            try
            {
                var uri = new Uri(s3Url);
                var hostParts = uri.Host.Split('.');
                var bucket = hostParts[0]; // "my-bucket"
                var key = uri.AbsolutePath.TrimStart('/'); // "path/to/file.json"

                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context))))
                {
                    var response = await client.GetObjectAsync(bucket, key);
                    using var reader = new StreamReader(response.ResponseStream);
                    fileContent = await reader.ReadToEndAsync();
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3FileClient::ReadFileAsync", ex, context);
                throw;
            }

            return fileContent;
        }

        public static async Task<bool> FileExistsAsync(string bucket, string key, ILambdaContext context)
        {
            bool fileExists = true;

            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    var request = new GetObjectMetadataRequest
                    {
                        BucketName = bucket,
                        Key = key
                    };

                    GetObjectMetadataResponse response = await client.GetObjectMetadataAsync(request);
                }
            }
            catch (Amazon.S3.AmazonS3Exception ex)
            {
                if (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // Object does not exist
                    fileExists = false;
                }
                else
                {
                    // Other exception handling
                    throw ResponseStatusFactory.Failed("An error occurred: " + ex.Message);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::GetFolderFilesAsync", ex, context);
                throw;
            }

            return fileExists;
        }

        public static async Task<bool> FileExistsAsync(string s3Url, ILambdaContext context)
        {
            // Example URL: https://my-bucket.s3.us-west-2.amazonaws.com/path/to/file.json
            var uri = new Uri(s3Url);
            var hostParts = uri.Host.Split('.');
            var bucket = hostParts[0]; // "my-bucket"
            var key = uri.AbsolutePath.TrimStart('/'); // "path/to/file.json"

            bool fileExists = false;
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    var request = new GetObjectMetadataRequest
                    {
                        BucketName = bucket,
                        Key = key
                    };

                    var response = await client.GetObjectMetadataAsync(request);
                }
                fileExists = true;
            }
            catch (Amazon.S3.AmazonS3Exception ex)
            {
                if (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    fileExists = false;
                }
                else
                {
                    // Other exception handling
                    throw ResponseStatusFactory.Failed("An error occurred: " + ex.Message);
                }
            }

            return fileExists;
        }

        public static async Task<DateTime?> GetDateTimeAsync(string bucket, string key, ILambdaContext? context)
        {
            DateTime? lastModified = null;
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(GetRegion(context))))
                {
                    var request = new GetObjectMetadataRequest
                    {
                        BucketName = bucket,
                        Key = key
                    };

                    GetObjectMetadataResponse response = await client.GetObjectMetadataAsync(request);
                    if (FormatValue.NotNull(response))
                    {
                        lastModified = response.LastModified;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::GetDateTimeAsync", ex, context);
                throw;
            }
            return lastModified;
        }
    }
}