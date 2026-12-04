using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("StoreFrontOrderItem")]
    public class StoreFrontOrderItemDb
    {
        public PrintOnDemandProduct? PrintOnDemand { get; set; }

        [PrimaryKey]
        public string StoreFrontOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StoreFrontOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        public long Quantity { get; set; } = 0;

        public decimal Price { get; set; } = 0;

        public decimal Amount { get; set; } = 0;

        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public List<KeyValue> AttributeFields { get; set; } = new List<KeyValue>();

        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        public bool RequireShippingAddress { get; set; } = true;


    }
}
