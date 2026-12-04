using ScanPay.DataModel.Model;
﻿using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class UpdateStoreFrontRequest : LambdaRequest
    {
        [JsonProperty("require_additional_info")]
        public bool? RequireAdditionalInfo { get; set; }
        [JsonProperty("data_field_changes")]
        public DataFieldChange DataFieldChanges { get; set; }

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_id")]
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("open")]
        public bool Open { get; set; } = false;

        [JsonProperty("delete_image")]
        public bool DeleteImage { get; set; } = false;

    }
}
