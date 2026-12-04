using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class GetOrganizationCustomerResponse : LambdaResponse
    {
        [JsonProperty("customers")]
        public List<Customer> Customers { get; set; } = new List<Customer>();

        // -1 signalfies the end has been reached
        [JsonProperty("next_page_index")]
        public int NextPageIndex { get; set; } = -1;

        [JsonProperty("total_count")]
        public int TotalCount { get; set; } = 0;
    }
}
