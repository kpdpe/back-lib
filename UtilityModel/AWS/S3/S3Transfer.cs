using Amazon.Lambda.Core;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model.AWS
{
    public class S3Transfer : AWSBaseClass
    {
        protected S3Config? _config = null;

        // Force explicit instantiation
        protected S3Transfer(ILambdaContext? context)
            : base(context)
        {
        }

        public S3Transfer(S3Config? config, ILambdaContext? context)
            : base(context)
        {
            _config = config;
        }

        // identity pool region
        public async Task<bool> ToS3Async(string localFilePath, string bucketName, string subDirectoryInBucket, string fileNameInS3)
        {
            // input explained :
            // localFilePath = the full local file path e.g. "c:\mydir\mysubdir\myfilename.zip"
            // bucketName : the name of the bucket in S3 ,the bucket should be already created
            // subDirectoryInBucket : if this string is not empty the file will be uploaded to
            // a subdirectory with this name
            // fileNameInS3 = the file name in the S3

            // create an instance of IAmazonS3 class ,in my case i choose RegionEndpoint.EUWest1
            // you can change that to APNortheast1 , APSoutheast1 , APSoutheast2 , CNNorth1
            // SAEast1 , USEast1 , USGovCloudWest1 , USWest1 , USWest2 . this choice will not
            // store your file in a different cloud storage but (i think) it differ in performance
            // depending on your location
            bool uploaded = false;
            try
            {
                using (IAmazonS3? client = GetClient())
                {
                    // create a TransferUtility instance passing it the IAmazonS3 created in the first step
                    TransferUtility utility = new TransferUtility(client);

                    // making a TransferUtilityUploadRequest instance
                    TransferUtilityUploadRequest request = new TransferUtilityUploadRequest();

                    if (subDirectoryInBucket == "" || subDirectoryInBucket == null)
                    {
                        request.BucketName = bucketName; //no subdirectory just bucket name
                    }
                    else
                    {   // subdirectory and bucket name
                        request.BucketName = bucketName + @"/" + subDirectoryInBucket;
                    }

                    request.Key = fileNameInS3; //file name up in S3
                    request.FilePath = localFilePath; //local file name
                    await utility.UploadAsync(request); //commensing the transfer
                    uploaded = true;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                uploaded = false;
                Logger.Error($"S3Transfer::ToS3Async", ex, _context);
                throw;
            }

            return uploaded; //indicate that the file was sent
        }

        public async Task<bool> FromS3Async(string bucket, string file, string downloadPath)
        {
            bool downloaded = false;

            try
            {
                using (IAmazonS3? client = GetClient())
                {
                    TransferUtility fileTransferUtility = new TransferUtility(client);

                    // 2. Specify object key name explicitly.
                    TransferUtilityDownloadRequest request = new TransferUtilityDownloadRequest()
                    {
                        BucketName = bucket,
                        Key = file,
                        FilePath = downloadPath
                    };

                    await fileTransferUtility.DownloadAsync(request);
                    downloaded = true;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                downloaded = false;
                Logger.Error($"S3Transfer::FromS3Async", ex, _context);
                throw;
            }

            return downloaded;
        }

        public async Task<MemoryStream?> StreamFromS3Async(string bucket, string file)
        {
            MemoryStream? stream = null;

            using (IAmazonS3? client = GetClient())
            {
                try
                {
                    if (client != null)
                    {
                        GetObjectRequest request = new GetObjectRequest
                        {
                            BucketName = bucket,
                            Key = file
                        };

                        GetObjectResponse response = await client.GetObjectAsync(request);
                        if (FormatValue.NotNull(response))
                        {
                            stream = new MemoryStream();
                            response.ResponseStream.CopyTo(stream);
                        }
                    }
                }
                catch (Exception)
                {
                    // key does not exist goes here
                }

                return stream;
            }
        }

        public async Task<string> base64FromS3Async(string bucket, string file)
        {
            string base64 = "";

            MemoryStream? stream = await StreamFromS3Async(bucket, file);

            if (stream != null)
            {
                byte[] bytes = stream.ToArray();
                base64 = Convert.ToBase64String(bytes);
            }

            return base64;
        }

        public async Task<string> GetFileAsync(string path, string file)
        {
            string fileContent = "";
            try
            {
                using (IAmazonS3? client = GetClient())
                {
                    if (client != null)
                    {
                        var request = new GetObjectRequest
                        {
                            BucketName = path,
                            Key = file
                        };

                        using (GetObjectResponse response = await client.GetObjectAsync(request))
                        {
                            using (StreamReader reader = new StreamReader(response.ResponseStream, Encoding.UTF8))
                            {
                                fileContent = reader.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("S3CloudStorage::GetFileAsync", ex, _context);
                throw;
            }
            return fileContent;
        }

       
        protected AmazonS3Client? GetClient()
        {
            AmazonS3Client? client = null;

            if (_config == null)
            {
                client = new AmazonS3Client();
            }
            else
            {
                if (FormatValue.EmptyValue(_config.Region))
                {
                    client = new AmazonS3Client(_config.AccessKey, _config.AccessSecret);
                }
                else
                {
                    client = new AmazonS3Client(_config.AccessKey, _config.AccessSecret, Amazon.RegionEndpoint.GetBySystemName(_config.Region));
                }
            }

            return client;
        }

        public async Task ToS3Async(string bucketName, string key, string json)
        {
            try
            {
                key = key.Replace(':', '-');
                var putRequest = new PutObjectRequest
                {
                    BucketName = bucketName,
                    Key = key,
                    ContentBody = json
                };

                AmazonS3Client? client = GetClient();
                if (client != null)
                {
                    PutObjectResponse response = await client.PutObjectAsync(putRequest);
                }
            }
            catch (AmazonS3Exception)
            {
                throw ResponseStatusFactory.Failed("S3Transfer::ToS3Async");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"S3Transfer::ToS3Async", ex, _context);
                throw;
            }
        }
    }
}
