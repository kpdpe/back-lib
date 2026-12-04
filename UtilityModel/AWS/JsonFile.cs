using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class JsonFile : TextFile
    {
        protected JsonFile(ILambdaContext context)
            : base(context)
        {
        }

        public JsonFile(string content, string s3Path, ILambdaContext context)
            : base(s3Path, content, context)
        {
        }

        public override FileType GetFileType()
        {
            return FileType.Json;
        }
    }
}
