using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class SegmentedGroupCountPayload
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
