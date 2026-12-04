using Amazon;
using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class S3Config: AWSBaseClass
    {
        public S3Config(ILambdaContext? context)
            : base(context)
        {
        }

        public S3Config(string accessKey, string accessSecret, string region, ILambdaContext? context)
                  : base(context)
        {
            AccessKey = accessKey;
            AccessSecret = accessSecret;
            Region = region;
        }


        public string AccessKey { get; set; } = "";

        public string AccessSecret { get; set; } = "";

        public string Region { get; set; } = "";
    }
}
