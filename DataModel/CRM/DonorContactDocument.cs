using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonorContactDocument
    {
        [JsonProperty("donor_contact_document_id")]
        public string DonorContactDocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("donor_contact_id")]
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("document_url")]
        public string DocumentUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("document_uri")]
        public string DocumentUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bucket")]
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bucket_key")]
        public string BucketKey { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();
    }
}
