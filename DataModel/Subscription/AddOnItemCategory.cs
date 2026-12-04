using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AddOnItemCategory
    {
        public enum Category
        { 
            Capacity = 1,
            Channel = 2,
            Premium = 3
        }

        public static Category StringToCategory(string categoryString)
        {
            Category category = Category.Capacity;

            string lowerCase = FormatValue.Replace(categoryString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "capacity": category = Category.Capacity; break;
                case "channel": category = Category.Channel; break;
                case "premium": category = Category.Premium; break;
                default: category = Category.Capacity; break;
            }

            return category;
        }

        public static string CategoryToString(Category addOnCategory)
        {
            string categoryString = "capacity";

            switch (addOnCategory)
            {
                case Category.Capacity: categoryString = "capacity"; break;
                case Category.Channel: categoryString = "channel"; break;
                case Category.Premium: categoryString = "premium"; break;
                default: categoryString = "capacity"; break;
            }

            return categoryString;
        }
    }
}
