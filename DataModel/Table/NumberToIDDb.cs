using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("NumberToID")]
    public class NumberToIDDb
    {
        [PrimaryKey]
        // short code 
        public string Number { get; set; } = DefaultValue.EMPTY_STRING;

        // actual url 
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        //  id type = transaction and order
        public string IDType { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
