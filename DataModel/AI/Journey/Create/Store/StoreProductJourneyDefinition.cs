using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class StoreProductJourneyDefinition
    {
        public static readonly List<string>
            RequiredParameters =
                new()
                {
                    JourneyParameter.ProductName,
                    JourneyParameter.ProductType,
                    JourneyParameter.ProductPrice
                };
    }
}
