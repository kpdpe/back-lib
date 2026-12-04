using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CommunityCampaign")]
    public class CommunityCampaignDb
    {
        [PrimaryKey]
        public string CommunityCampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // community identifier 
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign id
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // create date for the community member = join date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update date for the community member
        public DateTime LastUpdateDate { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
