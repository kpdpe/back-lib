using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("Team")]
    public class TeamDb
    {
        [PrimaryKey]
        public string TeamID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization owner 
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // associated campaign ID
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // associated campaign name
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the captain or team leader
        public string CaptainName { get; set; } = DefaultValue.EMPTY_STRING;

        // email for the captain
        public string CaptainEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the captain or team leader
        public string CaptainAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // name of team
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // message
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        // tagline
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;

        // short code for the team's url
        public string ShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the team
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // has target goal
        public bool HasTargetGoal { get; set; } = false;

        // goal amount for the team
        public decimal GoalAmount { get; set; } = 0;

        // runway
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // QRCodeUrL
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // status
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        // collection result
        public CollectionResult CollectionResult { get; set; } = new CollectionResult();

        // call to action buttons
        public CallToActionButtons CallToActionButtons { get; set; } = new CallToActionButtons() { GiveNow = true, PledgeFutureDonation = false, RecurringDonation = false, Sponsor = false };

        // Sponsor account owner 
        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
