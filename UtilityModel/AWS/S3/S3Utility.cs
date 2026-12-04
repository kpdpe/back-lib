using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model.AWS
{
    public static class S3Utility
    {
        public static async Task CopyObjectAsync(
            string sourceBucket,
            string sourceKey,
            string destinationBucket,
            string destinationKey,
            ILambdaContext? context = null)
        {
            if (string.IsNullOrWhiteSpace(sourceBucket))
                throw new ArgumentNullException(nameof(sourceBucket));

            if (string.IsNullOrWhiteSpace(sourceKey))
                throw new ArgumentNullException(nameof(sourceKey));

            if (string.IsNullOrWhiteSpace(destinationBucket))
                throw new ArgumentNullException(nameof(destinationBucket));

            if (string.IsNullOrWhiteSpace(destinationKey))
                throw new ArgumentNullException(nameof(destinationKey));

            using var s3Client = new AmazonS3Client();

            // Copy
            var copyResponse =
                await s3Client.CopyObjectAsync(
                    new CopyObjectRequest
                    {
                        SourceBucket = sourceBucket,
                        SourceKey = sourceKey,
                        DestinationBucket = destinationBucket,
                        DestinationKey = destinationKey
                    });

            if (copyResponse.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception(
                    $"Failed to copy object. Status={copyResponse.HttpStatusCode}");
            }
        }

        public static async Task MoveObjectAsync(
            string sourceBucket,
            string sourceKey,
            string destinationBucket,
            string destinationKey,
            ILambdaContext? context=null)
        {
            await CopyObjectAsync(sourceBucket, sourceKey, destinationBucket, destinationKey, context);

            using var s3Client = new AmazonS3Client();

            // Delete original
            var deleteResponse =
                await s3Client.DeleteObjectAsync(
                    new DeleteObjectRequest
                    {
                        BucketName = sourceBucket,
                        Key = sourceKey
                    });

            if (deleteResponse.HttpStatusCode != System.Net.HttpStatusCode.NoContent &&
                deleteResponse.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception(
                    $"Object copied but failed to delete original. Status={deleteResponse.HttpStatusCode}");
            }
        }


        public static (string Bucket, string Key) ParseS3Uri(string s3Uri)
        {
            if (string.IsNullOrWhiteSpace(s3Uri))
                throw new ArgumentNullException(nameof(s3Uri));

            if (!s3Uri.StartsWith("s3://", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Invalid S3 URI.", nameof(s3Uri));

            var path = s3Uri.Substring(5); // remove "s3://"
            var slashIndex = path.IndexOf('/');

            if (slashIndex < 0)
                throw new ArgumentException("Invalid S3 URI.", nameof(s3Uri));

            return (
                path.Substring(0, slashIndex),
                path.Substring(slashIndex + 1)
            );
        }

        public static bool IsS3Uri(string value)
        {
            return Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                   uri.Scheme.Equals("s3", StringComparison.OrdinalIgnoreCase) &&
                   !string.IsNullOrWhiteSpace(uri.Host);
        }

        public static string S3UriToUrl(string s3Uri)
        {
            var uri = new Uri(s3Uri);

            string bucket = uri.Host;
            string key = uri.AbsolutePath.TrimStart('/');

            return $"https://{bucket}.s3.amazonaws.com/{key}";
        }

        public static async Task MoveObjectIdempotentlyAsync(
            string sourceS3Uri,
            string destinationBucket,
            string destinationKey,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceS3Uri))
            {
                throw ResponseStatusFactory.BadRequest(
                    nameof(sourceS3Uri));
            }

            if (string.IsNullOrWhiteSpace(destinationBucket))
            {
                throw ResponseStatusFactory.BadRequest(
                    nameof(destinationBucket));
            }

            if (string.IsNullOrWhiteSpace(destinationKey))
            {
                throw ResponseStatusFactory.BadRequest(
                    nameof(destinationKey));
            }

            /*
             * A previous invocation may already have moved the object.
             * In that case, the requested final state already exists.
             */
            if (await S3Utility.ObjectExistsAsync(
                    destinationBucket,
                    destinationKey))
            {
                Logger.LogLine(
                    $"Image destination already exists. " +
                    $"Treating move as successful. " +
                    $"destination=s3://{destinationBucket}/{destinationKey}",
                    context);

                return;
            }

            try
            {
                await S3Utility.MoveObjectAsync(
                    sourceS3Uri,
                    destinationBucket,
                    destinationKey,
                    context);
            }
            catch (AmazonS3Exception ex)
                when (IsMissingKey(ex))
            {
                /*
                 * Handle the race where another invocation moved the
                 * source after our initial destination check.
                 */
                if (await S3Utility.ObjectExistsAsync(
                        destinationBucket,
                        destinationKey))
                {
                    Logger.LogLine(
                        $"Image source no longer exists, but destination " +
                        $"was created by another invocation. " +
                        $"Treating move as successful. " +
                        $"source={sourceS3Uri}, " +
                        $"destination=s3://{destinationBucket}/{destinationKey}",
                        context);

                    return;
                }

                /*
                 * Neither source nor destination exists, so this is a
                 * genuine missing-image failure.
                 */
                throw;
            }
        }

        private static async Task<bool> ObjectExistsAsync(
            IAmazonS3 s3Client,
            string bucket,
            string key)
        {
            try
            {
                await s3Client.GetObjectMetadataAsync(
                    new GetObjectMetadataRequest
                    {
                        BucketName = bucket,
                        Key = key
                    });

                return true;
            }
            catch (AmazonS3Exception ex)
                when (IsObjectNotFound(ex))
            {
                return false;
            }
        }

        private static bool IsObjectNotFound(
            AmazonS3Exception exception)
        {
            return string.Equals(
                       exception.ErrorCode,
                       "NoSuchKey",
                       StringComparison.OrdinalIgnoreCase) ||

                   string.Equals(
                       exception.ErrorCode,
                       "NotFound",
                       StringComparison.OrdinalIgnoreCase) ||

                   (exception.StatusCode == HttpStatusCode.NotFound &&
                    string.IsNullOrWhiteSpace(exception.ErrorCode));
        }

        private static bool IsMissingKey(
            AmazonS3Exception exception)
        {
            return exception.StatusCode ==
                       System.Net.HttpStatusCode.NotFound ||
                   string.Equals(
                       exception.ErrorCode,
                       "NoSuchKey",
                       StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(
                       exception.ErrorCode,
                       "NotFound",
                       StringComparison.OrdinalIgnoreCase);
        }
        public static string BuildS3Uri(
            string bucket,
            string key)
        {
            return
                $"s3://{bucket}/{key.TrimStart('/')}";
        }
        public static async Task<bool> ObjectExistsAsync(
        string bucket,
        string key)
        {
            if (string.IsNullOrWhiteSpace(bucket))
                throw new ArgumentNullException(nameof(bucket));

            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key));

            using var s3Client = new AmazonS3Client();

            return await ObjectExistsAsync(
                s3Client,
                bucket.Trim(),
                key.Trim().TrimStart('/'));
        }

        public static Task<bool> ObjectExistsAsync(
            string s3Uri)
        {
            var location = ParseS3Uri(s3Uri);

            return ObjectExistsAsync(
                location.Bucket,
                location.Key);
        }

        public static Task MoveObjectAsync(
            string sourceS3Uri,
            string destinationBucket,
            string destinationKey,
            ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(sourceS3Uri))
                throw new ArgumentNullException(nameof(sourceS3Uri));

            var source = ParseS3Uri(sourceS3Uri);

            return MoveObjectAsync(
                source.Bucket,
                source.Key,
                destinationBucket,
                destinationKey,
                context);
        }

        public static Task CopyObjectAsync(
            string sourceS3Uri,
            string destinationBucket,
            string destinationKey,
            ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(sourceS3Uri))
                throw new ArgumentNullException(nameof(sourceS3Uri));

            var source = ParseS3Uri(sourceS3Uri);

            return CopyObjectAsync(
                source.Bucket,
                source.Key,
                destinationBucket,
                destinationKey,
                context);
        }

        public static async Task WriteObjectAsync(
            string bucketName,
            string key,
            string content,
            string contentType = "text/html",
            CancellationToken cancellationToken = default)
        {
            using var s3Client = new AmazonS3Client();
            using var stream = new MemoryStream(
                Encoding.UTF8.GetBytes(content));

            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = stream,
                ContentType = contentType
            };

            await s3Client.PutObjectAsync(
                request,
                cancellationToken);
        }
    }
}
