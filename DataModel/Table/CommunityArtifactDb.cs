using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CommunityArtifact")]
    public class CommunityArtifactDb
    {
        [PrimaryKey]
        public string CommunityArtifactID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ArtifactID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ArtifactType { get; set; } = DefaultValue.EMPTY_STRING;

        public string ArtifactUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
