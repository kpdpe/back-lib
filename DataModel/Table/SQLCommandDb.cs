using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("SQLCommand")]
    public class SQLCommandDb
    {
        // unique name for the command 
        [PrimaryKey]
        public string SQLCommandID { get; set; } = DefaultValue.EMPTY_STRING;

        // date created 
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime Lastupdate { get; set; } = DefaultValue.UtcNow();

        // mysql, postgress, athena  
        public string DataSource { get; set; } = DataSourceType.TypeToString(DataSourceType.Type.Postgres);

        // description for the command
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // the tokenize command
        public string Command { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
