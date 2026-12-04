using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    // store item belongs to the organization - a store will be a logical groupping of items within the organization
    // the one to many relationship will be managed in StoreFrontItems
    [Alias("StoreFrontItem")]
    public class StoreFrontItemDb
    {
        public PrintOnDemandProduct? PrintOnDemand { get; set; }

        [PrimaryKey]
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // store id
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        // image for the store
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the store
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // description for the store
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // price of the item
        public decimal Price { get; set; } = decimal.Zero;

        // date created
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // has attributes
        public bool HasAttributes { get; set; } = false;

        // number of attributes 
        public List<StoreFrontItemAttribute> Attributes{ get; set; } = new List<StoreFrontItemAttribute>();

        // manage inventory
        public bool ManageInventory { get; set; } = false;

        // minimum allow to buy
        public long MinimumNumberAllow { get; set; } = 1;

        // maximum allow to buy
        public long MaximumNumberAllow { get; set; } = 0;

        // how many on hand
        public long NumberOnHand { get; set; } = 0;

        // last update
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // promo code used
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        // store item matrix -- combination of attribute fields
        public List<StoreInventoryFieldItem>? InventoryFieldItems { get; set; } = null;

        // require shipping address
        public bool RequireShippingAddress { get; set; } = true;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
