using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("StoreFrontItems")]
    public class StoreFrontItemsDb
    {
        [PrimaryKey]
        public string StoreFrontItemsID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // store id
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        // store item id
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
