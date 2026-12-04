using Amazon;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{

    public class S3FileClient
    {
        protected static string GetJsonPath(ILambdaContext context)
        {
            return $"{S3CloudStorage.GetContentBucket(context)}/json";
        }

        protected static string GetTemplatePath(ILambdaContext context)
        {
            return $"{S3CloudStorage.GetContentBucket(context)}/template";
        }

        public static async Task<string> ReadJsonFileAsync(string file, ILambdaContext context)
        {
            return await ReadFileAsync(GetJsonPath(context), file, context);
        }

        public static async Task<string> ReadTemplateFileAsync(string file, ILambdaContext context)
        {
            return await ReadFileAsync(GetTemplatePath(context), file, context);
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
                catch (Exception ex)
                {
                    Logger.LogErrorAndThrow("S3FileClient::WriteFileAsync", ex, context);
                }
            }
        }

        public static async Task<MemoryStream> ReadFileAsStreamAsync(string bucket, string key, ILambdaContext context)
        {
            MemoryStream stream = null;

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
                catch (Exception ex)
                {
                    Logger.LogErrorAndThrow("S3FileClient::ReadFileAsStreamAsync", ex, context);
                }
            }

            return stream;
        }

        public static async Task<string> ReadFileAsync(string path, string file, ILambdaContext context)
        {
            string fileContent = "";
            try
            {
                using (var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context))))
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
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("S3FileClient::ReadFileAsync", ex, context);
            }

            return fileContent;
        }
    }
}
