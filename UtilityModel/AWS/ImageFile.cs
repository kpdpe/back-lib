using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model.AWS
{
    public class ImageFile : S3File
    {
        protected ImageFile(ILambdaContext context)
            : base(context)
        {
        }

        public ImageFile(string s3Path, ILambdaContext context)
            : base(s3Path, context)
        {
        }

        public ImageFile(string bucket, string key, ILambdaContext context)
            : base(bucket, key, context)
        {
        }

        public override FileType GetFileType()
        {
            return FileType.Image;
        }

        public async Task<string> GetBase64ImageFromS3Async()
        {
            S3CloudStorage storage = new S3CloudStorage(_context);
            return await storage.DownloadAsync(this);
        }
    }
}
