using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataStoreModel.Model
{
    public class DatabaseCommand
    {
        public const string InsertGivingTransaction = "giving-transaction";
        public const string InsertSubscriptionTransaction = "subscription-transaction";
    }

    public class SQLCommand
    {
        // name for the command  
        [JsonProperty("command_id")]
        public string SQLCommandID { get; set; } = DefaultValue.EMPTY_STRING;

        // mysql, postgress, athena  
        [JsonProperty("datasource_type")]
        public string DataSource{ get; set; } = DataSourceType.TypeToString(DataSourceType.Type.Postgres);

        // description for the command
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // the tokenize command
        [JsonProperty("command")]
        public string Command { get; set; } = DefaultValue.EMPTY_STRING;
         
    }
}
