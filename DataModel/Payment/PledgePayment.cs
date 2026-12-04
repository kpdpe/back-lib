using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PledgePayment
    {
        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id of the contact
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // donate (campaign) or offering (general fund)
        [JsonProperty("target_source_type")]
        public string TargetSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign_id or offering_id
        [JsonProperty("target_source_type_id")]
        public string TargetSourceTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the contact
        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // contact's pledge id 
        [JsonProperty("pledge_id")]
        public string PledgeID { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // amount of pledge
        [JsonProperty("pledge_amount")]
        public decimal PledgeAmount { get; set; } = 0M;

        // manual entry to support call in does not have transaction id, only when it's processed by the platform.  
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("accepted_manually")]
        public bool AcceptedManually { get; set; } = false;
    }
}
