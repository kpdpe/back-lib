using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("Community")]
    public class CommunityDb
    {
        [PrimaryKey]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdateDate { get; set; } = DefaultValue.UtcNow();

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Private);

        // url friendly name
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
