using System.Collections.Generic;
using System.Linq;
using ScanPay.DataModel.Model;

namespace ScanPay.Store.Model
{
    public static class StoreInventoryQuantity
    {
        public static long Remaining(long plainQuantity, List<StoreInventoryFieldItem> variants)
        {
            return variants?.Count > 0
                ? variants.Where(item => item != null).Sum(item => item.NumberOnHand)
                : plainQuantity;
        }
    }
}
