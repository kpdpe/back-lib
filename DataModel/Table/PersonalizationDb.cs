using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("Personalization")]
    public class PersonalizationDb
    {
        // id - guuid for the type of data - organization id, team id, campaign id, email template id, etc
        [PrimaryKey]
        public string PersonalizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // type of data to deserialize
        public string Type { get; set; } = PersonalizationType.TypeToString(PersonalizationType.Type.Organization);

        // serialized data for the type object
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;

        // Json - settings for the personalization settings base on type
        public string Settings { get; set; } = DefaultValue.EMPTY_STRING;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // runway
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
