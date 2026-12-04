using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("Image")]
    public class ImageDb
    {
        [PrimaryKey]
        public string ImageID { get; set; } = DefaultValue.EMPTY_STRING;

        // global index
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImageTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // profile, qrcode, project, organization, menu-item, receipt,...,etc
        public string ImageType { get; set; } = DefaultValue.EMPTY_STRING;

        // url for the image - https://
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;
        
        // uri for the Image - s3://
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        // s3 bucket
        public string ImagePath { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the file
        public string ImageName { get; set; } = DefaultValue.EMPTY_STRING;

        // size of the image in kb
        public decimal ImageSize { get; set; } = 0;

        // storage bucket
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        // storage bucket
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
