using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    // removed JsonProperty attributes as they are not needed for this class, and the property names are already in PascalCase which is the standard for C# properties.
    // for reporting standardization
    public class ActionTracking
    {
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ActionName { get; set; } = DefaultValue.EMPTY_STRING;

        public string ActionPage { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal ActionAmount { get; set; } = 0;

        public string ActionOutcome { get; set; } = DefaultValue.EMPTY_STRING;

        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime TransactionDate { get; set; } = DefaultValue.UtcNow();

        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
