using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.File.Model
{
    public class HtmlToPDFRequest : LambdaRequest
    {

        /// <summary>
        /// Inline HTML to convert.
        /// Use this or SourceBucket/SourceKey.
        /// </summary>
        [JsonProperty("html")]
        public string? Html { get; set; }

        /// <summary>
        /// Optional S3 bucket containing the source HTML.
        /// </summary>
        [JsonProperty("source_bucket")]
        public string? SourceBucket { get; set; }

        /// <summary>
        /// Optional S3 key containing the source HTML.
        /// </summary>
        [JsonProperty("source_key")]
        public string? SourceKey { get; set; }

        /// <summary>
        /// S3 bucket where the PDF will be written.
        /// </summary>
        [JsonProperty("destination_bucket")]
        public string DestinationBucket { get; set; } =
            DefaultValue.EMPTY_STRING;

        /// <summary>
        /// S3 key where the PDF will be written.
        /// </summary>
        [JsonProperty("destination_key")]
        public string DestinationKey { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("page_format")]
        public string PageFormat { get; set; } =
            "Letter";

        [JsonProperty("landscape")]
        public bool Landscape { get; set; }

        [JsonProperty("print_background")]
        public bool PrintBackground { get; set; } =
            true;

        [JsonProperty("margin_top")]
        public string MarginTop { get; set; } =
            "0.5in";

        [JsonProperty("margin_right")]
        public string MarginRight { get; set; } =
            "0.5in";

        [JsonProperty("margin_bottom")]
        public string MarginBottom { get; set; } =
            "0.5in";

        [JsonProperty("margin_left")]
        public string MarginLeft { get; set; } =
            "0.5in";
    }
}
