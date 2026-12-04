using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DonorPledge")]
    public class DonorPledgeDb
    {
        public string SocialPostID { get; set; } = "";
        public string SmsMessageID { get; set; } = "";

        [PrimaryKey]
        public string DonorPledgeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal PledgeAmount { get; set; } = 0;

        public decimal BalanceAmount { get; set; } = 0;

        public decimal DonationAmount { get; set; } = 0;

        public DateTime? DueDate { get; set; } = null;

        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // for display - card - last4 or bank - last4
        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        public bool EmailLink { get; set; } = false;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
