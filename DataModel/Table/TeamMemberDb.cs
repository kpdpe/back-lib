using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("TeamMember")]
    public class TeamMemberDb
    {
        [PrimaryKey]
        public string TeamMemberID { get; set; } = DefaultValue.EMPTY_STRING;

        // team ID
        public string TeamID { get; set; } = DefaultValue.EMPTY_STRING;

        // team code
        public string TeamCode { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;

        // id of the member
        public string MemberAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // email of the member
        public string MemberEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // short code for individual's sponsor url  
        public string ShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // qrcode url for the member
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the team member 
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // personal message
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the team member
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // runway
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public bool IsCaptain { get; set; } = false;

        // profile_image_url
        public string ProfileImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // collection result
        public CollectionResult CollectionResult { get; set; } = new CollectionResult();
    }
}
