using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("SignupOrderItem")]
    public class SignupOrderItemDb
    {
        [PrimaryKey]
        public string SignupOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public decimal Amount { get; set; } = 0M;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Price { get; set; } = 0M;

        public long Quantity { get; set; } = 0;

        // the id of an available scheduled class
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // the id of an available scheduled class
        public DateTime? ActiveClassDate { get; set; } = null;

        // the actual class definition
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        // time of the class
        public DateTime? ClassDate { get; set; } = null;

        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // admission status - the status of each admission in the quantity 
        public Dictionary<long, Admission> Admissions { get; set; } = new Dictionary<long, Admission>();

        // additional info
        public List<DataFieldItem>? AdditionalInfo { get; set; } = null;
    }
}
