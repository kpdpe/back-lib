using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class SyncMyContactsResponse : LambdaResponse
    {
        [JsonProperty("number_synced")]
        public int NumberSynced { get; set; } = 0;

        [JsonProperty("contacts")]
        public List<ContactItem> Contacts { get; set; } = new List<ContactItem>();
    }
}
