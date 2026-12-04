using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model.AWS
{
    public class S3Path
    {
        private const string _s3PathRegex = @"[s|S]3:\/\/(?<bucket>[^\/]+)\/(?<key>.+)";

        public S3Path(string s3Path)
        {
            if (!s3Path.Contains("s3://"))
            {
                s3Path = $"s3://{s3Path}";
            }

            Path = s3Path;

            var rx = new Regex(_s3PathRegex).Match(s3Path);

            if (!rx.Success)
            {
                throw ResponseStatusFactory.BadRequest($"the S3 Path '{s3Path}' is wrong.");
            }

            Bucket = rx.Groups["bucket"].Value;
            Key = rx.Groups["key"].Value;
        }

        public string Path { get; }

        public string Bucket { get; }

        public string Key { get; }
    }
}
