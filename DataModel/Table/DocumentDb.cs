using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("Document")]
    public class DocumentDb
    {
        [PrimaryKey]
        public string DocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        // global index
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // profile, qrcode, project, organization, menu-item, receipt,...,etc
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        // url for the image - https://
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        // uri for the Image - s3://
        public string Uri { get; set; } = DefaultValue.EMPTY_STRING;

        // s3 bucket
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the file
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        // size of the image in kb
        public decimal Size { get; set; } = 0;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
