using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{
    public class GetIntakeSettingsRequest : LambdaRequest
    {
        [JsonProperty("measurement_session_id", NullValueHandling = NullValueHandling.Ignore)]
        public string MeasurementSessionID { get; set; } = null;

        [JsonProperty("operator_id")]
        public string OperatorID { get; set; } = "";

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
