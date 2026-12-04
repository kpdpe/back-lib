using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public sealed class BusinessCategory
    {
        public enum Category
        {
            NA=-1,
            ForProfit=0,
            NonProfit=1
        }

        public static Category StringToCategory(string categoryString)
        {
            Category category = Category.NA;

            string lowerCase = FormatValue.Replace(categoryString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": category = Category.NA; break;
                case "for_profit": category = Category.ForProfit; break;
                case "non_profit": category = Category.NonProfit; break;
                default: category = Category.NA; break;
            }

            return category;
        }

        public static string CategoryToString(BusinessCategory.Category category)
        {
            string categoryString = "na";

            switch (category)
            {
                case Category.NA: categoryString = "na"; break;
                case Category.ForProfit: categoryString = "for_profit"; break;
                case Category.NonProfit: categoryString = "non_profit"; break;
            }

            return categoryString;
        }

        public static string CategoryToFriendlyString(BusinessCategory.Category category)
        {
            string categoryString = "NA";

            switch (category)
            {
                case Category.NA: categoryString = "NA"; break;
                case Category.ForProfit: categoryString = "For Profit"; break;
                case Category.NonProfit: categoryString = "Non Profit"; break;
            }

            return categoryString;
        }

        public static List<string> AvailableCategories()
        {
            return new List<string>()
            {
                { "For Profit" },
                { "Non Profit" }
            };
        }
    }
}
