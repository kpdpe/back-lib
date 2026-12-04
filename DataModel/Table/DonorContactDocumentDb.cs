using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DonorContactDocument")]
    public class DonorContactDocumentDb
    {
        [PrimaryKey]
        public string DonorContactDocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization of the contact
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // contact id
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // document name
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // document description
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // url for the document - https://
        public string DocumentUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // uri for the document - s3://
        public string DocumentUri { get; set; } = DefaultValue.EMPTY_STRING;

        // s3 bucket name 
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        // s3 bucket key 
        public string BucketKey { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
