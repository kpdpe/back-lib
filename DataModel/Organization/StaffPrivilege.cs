using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StaffPrivilege
    {
        [JsonProperty("access_staff_member")]
        public bool AccessStaffMember { get; set; } = false;

        // allow campaign access
        [JsonProperty("access_donation")]
        public bool AccessDonation { get; set; } = false;

        // allow store access
        [JsonProperty("access_store")]
        public bool AccessStore { get; set; } = false;

        // allow event access
        [JsonProperty("access_ticket")]
        public bool AccessTicket { get; set; } = false;

        // allow raffle access
        [JsonProperty("access_raffle")]
        public bool AccessRaffle { get; set; } = false;

        // allow auction access
        [JsonProperty("access_auction")]
        public bool AccessAuction { get; set; } = false;

        // allow auction access
        [JsonProperty("access_class")]
        public bool AccessClass { get; set; } = false;

        // allow crm access
        [JsonProperty("access_crm")]
        public bool AccessCRM { get; set; } = false;

        // allow reporting access
        [JsonProperty("access_reporting")]
        public bool AccessReporting { get; set; } = false;

        // allow billing access
        [JsonProperty("access_billing")]
        public bool AccessBilling { get; set; } = false;

        // allow comu access
        [JsonProperty("access_community")]
        public bool AccessCommunity { get; set; } = false;

        // allow operations access -- reserved for platform admins
        [JsonProperty("access_operations")]
        public bool AccessOperations { get; set; } = false;

        [JsonProperty("access_personalization")]
        public bool AccessPersonalization { get; set; } = false;
    }
}
