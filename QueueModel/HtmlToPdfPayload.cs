using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public sealed class HtmlToPdfPayload
    {
        public string SourceBucket { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string SourceKey { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string DestinationBucket { get; set; } =
         DefaultValue.EMPTY_STRING;

        public string DestinationKey { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
