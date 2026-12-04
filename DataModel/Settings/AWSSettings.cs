using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;

namespace ScanPay.DataModel.Model
{
    public class AWSSettings
    {
        [JsonProperty("datasources")]
        public List<DataSource> DataSources { get; set; } = new List<DataSource>();

        [JsonProperty("cognito")]
        public List<NameValue> CognitoSettings { get; set; } = new List<NameValue>();

        [JsonProperty("sqs")]
        public SQSSettings SQSSettings { get; set; } = new SQSSettings();

        [JsonProperty("sms")]
        public SMSSettings SMSSettings { get; set; } = new SMSSettings();

        [JsonProperty("relational_datasources")]
        public List<RelationalDataSource> RelationalDataSources { get; set; } = new List<RelationalDataSource>();

#if false
        [JsonProperty("api")]
        public List<NameValue> APISettings { get; set; } = new List<NameValue>();
#endif
    }
}
