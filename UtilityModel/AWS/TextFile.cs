using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class TextFile : S3File
    {
        protected string _content = "";

        protected TextFile(ILambdaContext context)
        : base(context)
        {
        }

        public TextFile(string content, string s3Path, ILambdaContext context)
            : base(s3Path, context)
        {
            _content = content;
        }

        public string Content
        {
            get
            {
                return _content;
            }
        }

        public override FileType GetFileType()
        {
            return FileType.Text;
        }
    }
}
