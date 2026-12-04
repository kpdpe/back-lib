using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketType
    {
        [JsonProperty("ticket_type_id")]
        public string TicketTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("max_capacity")]
        public long MaxCapacity { get; set; } = 0;

        [JsonProperty("max_allowed")]
        public long MaxAllowed { get; set; } = 0;

        [JsonProperty("min_allowed")]
        public long MinAllowed { get; set; } = 1;

        [JsonProperty("number_on_hand")]
        public long NumberOnHand { get; set; } = 0;

        // show the attribute field?
        [JsonProperty("available")]
        public bool Available { get; set; } = false;

        [JsonProperty("admission_format")]
        public string AdmissionFormat { get; set; } = "General Admission";

        [JsonProperty("price_manually_edited")]
        public bool PriceManuallyEdited { get; set; }

        [JsonProperty("admissions_per_ticket")]
        public int AdmissionsPerTicket { get; set; } = 1;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("ticket_attribute_id")]
        public string AttributeID { get; set; } = "00000000-0000-0000-0000-000000000000";

        [JsonProperty("has_price_categories")]
        public bool HasPriceCategories { get; set; } = false;

        [JsonProperty("price_categories")]
        public List<TicketPriceCategory> PriceCategories { get; set; } = new List<TicketPriceCategory>();

        [JsonProperty("require_additional_info")]
        public bool RequireAdditionalInfo { get; set; } = false;

    }
}
