using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class BackOfficeOnlineSettings
    {
        [JsonProperty("api_url_endpoint")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("header_key")]
        public string HeaderKey { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("header_token")]
        public string HeaderToken { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class BackOfficeOfflineSettings
    {
        [JsonProperty("ftp_server_ip")]
        public string FtpServerIP { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ftp_server_port")]
        public string FtpServerPort { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("password")]
        public string Password { get; set; } = DefaultValue.EMPTY_STRING;

        // hourly
        [JsonProperty("frequency")]
        public int Frequency { get; set; } = 24;
    }

    public class BackOfficeSettings
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("online_settings")]
        public BackOfficeOnlineSettings OnlineSettings { get; set; } = new BackOfficeOnlineSettings();

        [JsonProperty("offline_settings")]
        public BackOfficeOfflineSettings OfflineSettings { get; set; } = new BackOfficeOfflineSettings();

        [JsonProperty("data_settings")]
        public Hashtable DataBucket { get; set; } = new Hashtable();
    }
}
