using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    // TypeID Range Sections:
    // 0-999: Scanpay internal use
    // 1000-1999: Food and Services
    // 2000-2999: Offline Retails -- stores and groceries 
    // 3000-3999: Online Retails -- eCommerce 
    // 4000-4999: Bill -- billing bills and invoices
    // 5000-5999: Ticketing -- movie, show, amusement parks,..., etc 
    // 6000-6999: Giving and Donation -- Non-profit
    // 7000-7999: IoT -- Internet of Things (wifi enable devices/things: lockers, vending machines) 

    [Alias("QRCodeType")]
    public class QRCodeTypeDb
    {
        [PrimaryKey]
        public long TypeID { get; set; } = 0;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string BusinessCategory { get; set; } = DefaultValue.EMPTY_STRING;

        public string TypeName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
