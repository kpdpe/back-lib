using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("TinyUrl")]
    public class TinyUrlDb
    {
        [PrimaryKey]
        // short code 
        public string TinyUrlID { get; set; } = DefaultValue.EMPTY_STRING;

        // actual url 
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        //  event type = give, donation, shop, event, auction, raffle, event
        public string UrlType { get; set; } = DefaultValue.EMPTY_STRING;

        //  type = give, donation, shop, event, auction, raffle, event
        public string UrlTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
