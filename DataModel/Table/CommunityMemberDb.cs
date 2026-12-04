using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CommunityMember")]
    public class CommunityMemberDb
    {
        [PrimaryKey]
        public string CommunityMemberID { get; set; } = DefaultValue.EMPTY_STRING;

        // community owner identifier 
        public string CommunityOwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        // community identifier 
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization belonging to the community
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization name belonging to the community
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        // tag line for the organization
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        // location for the organization
        public Address Location { get; set; } = new Address();

        // organization white label TinyUrl
        public string TinyUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // last update date for the community member
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // create date for the community member = join date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // runway
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // geo info for location
        public GeoInfo? GeoInfo { get; set; } = null;

        // EIN
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Private);

    }
}
