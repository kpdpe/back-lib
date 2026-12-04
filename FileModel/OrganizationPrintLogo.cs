using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ScanPay.File.Model
{
    public static class OrganizationPrintLogo
    {
        public static async Task<string> UploadAsync(string organizationId, string base64, ILambdaContext context, IAmazonS3 clientOverride = null)
        {
            if (string.IsNullOrWhiteSpace(organizationId)) throw new ArgumentException("Organization is required.");
            if (string.IsNullOrWhiteSpace(base64) || base64.Length > 4 * 1024 * 1024)
                throw new ArgumentException("Upload a print-logo PNG no larger than 3 MiB.");
            byte[] bytes;
            try { bytes = Convert.FromBase64String(base64); }
            catch (FormatException) { throw new ArgumentException("Print logo must be a base64-encoded PNG."); }
            var dimensions = PrintArtwork.Validate(bytes);
            string hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            string bucket = S3CloudStorage.GetContentBucket(context);
            string key = S3CloudStorage.FormatFileKey(organizationId, organizationId, "print-logo", "image", hash + ".png");
            using var ownedClient = clientOverride == null ? new AmazonS3Client() : null;
            var s3 = clientOverride ?? ownedClient;
            using var stream = new MemoryStream(bytes);
            var request = new PutObjectRequest {
                BucketName = bucket, Key = key, InputStream = stream, ContentType = "image/png",
                ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256
            };
            request.Metadata["width"] = dimensions.Width.ToString(System.Globalization.CultureInfo.InvariantCulture);
            request.Metadata["height"] = dimensions.Height.ToString(System.Globalization.CultureInfo.InvariantCulture);
            await s3.PutObjectAsync(request);
            return S3CloudStorage.FormatObjectUrl(bucket, key);
        }
    }
}
