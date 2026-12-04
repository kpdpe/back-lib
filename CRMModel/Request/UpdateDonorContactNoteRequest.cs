using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class UpdateDonorContactNoteRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_id")]
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("note_id")]
        public string NoteID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_note")]
        public DonorContactNote ContactNote { get; set; } = null;
    }
}
