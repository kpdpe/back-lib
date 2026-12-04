using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DatasourceCommand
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
