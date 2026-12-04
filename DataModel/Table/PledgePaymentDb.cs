using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("PledgePayment")]
    public class PledgePaymentDb
    {
        [PrimaryKey]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id of the contact
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // contact's pledge id 
        public string PledgeID { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // amount of pledge
        public decimal Amount { get; set; } = 0M;

        // manual entry to support call in does not have transaction id, only when it's processed by the platform.  
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // manual payment entry  
        public bool AcceptedManually { get; set; } = false;

        // donate (campaign) or offering (general fund)
        public string TargetSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign_id or offering_id
        public string TargetSourceTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
