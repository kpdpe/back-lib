using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("Donation")]
    public class DonationDb
    {
        [PrimaryKey]
        public string DonationID { get; set; } = DefaultValue.EMPTY_STRING;

        // donor contact id
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // donor email -- donation outside of the organization's  donor contact 
        public string DonorEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // donation date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // donated amount
        public decimal Amount { get; set; } = 0;

        // donor cover amount
        public decimal CoverAmount { get; set; } = 0;

        // tip amount
        public decimal TipAmount { get; set; } = 0;

        // transaction type -- donation, store, ticket, raffle, auction....
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign id that transaction is associated
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign name that transaction is associated
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id that owns the campaign
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization that owns the campaign
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
