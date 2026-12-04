using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class S3File: AWSBaseClass
    {
        private S3Path? _s3Path = null;

        public enum FileType { NA=-1, Image = 0, Text = 1, Json = 2, html = 3 };

        protected S3File(ILambdaContext context)
            : base(context)
        {
        }

        public S3File(string s3Path, ILambdaContext context)
            : base(context)
        {
            _s3Path = new S3Path(s3Path);
            Bucket = _s3Path.Bucket;
            Key = _s3Path.Key;
        }

        public S3File(string bucket, string key, ILambdaContext context)
            : base(context)
        {
            Bucket = bucket;
            Key = key;
        }

        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        public string S3Path
        {
            get
            {
                string s3Path = $"{Bucket}{Key}";
                if (_s3Path != null)
                {
                    s3Path = _s3Path.Path;
                }

                return s3Path;
            }
        }

        public virtual FileType GetFileType() { return FileType.NA;  } 
    }
}
