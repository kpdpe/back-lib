using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeCategory
    {
        public enum Category
        {
            NA = -1,
            Subscription = 0,        
            Store = 1, 
            Event = 2,            
            Raffle = 3,    
            Auction = 4 ,
            Organization = 5,
            Class = 6,
            StoreItem = 7,
            TicketType = 8
        }

        public static Category StringToCategory(string categoryString)
        {

            Category category = Category.NA;

            string lowerCase = FormatValue.Replace(categoryString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": category = Category.NA; break;
                case "subscription": category = Category.Subscription; break;
                case "store": category = Category.Store; break;
                case "event": category = Category.Event; break;
                case "raffle": category = Category.Raffle; break;
                case "auction": category = Category.Auction; break;
                case "organization": category = Category.Organization; break;
                case "class": category = Category.Class; break;
                case "store_item": category = Category.StoreItem; break;
                case "ticket_type": category = Category.TicketType; break;
                default: category = Category.NA; break;
            }

            return category;
        }

        public static string CategoryToString(Category category)
        {
            string categoryString = "na";

            switch (category)
            {
                case Category.NA: categoryString = "na"; break;
                case Category.Subscription: categoryString = "subscription"; break;
                case Category.Store: categoryString = "store"; break;
                case Category.Event: categoryString = "event"; break;
                case Category.Raffle: categoryString = "raffle"; break;
                case Category.Auction: categoryString = "auction"; break;
                case Category.Organization: categoryString = "organization"; break;
                case Category.Class: categoryString = "class"; break;
                case Category.StoreItem: categoryString = "store_item"; break;
                case Category.TicketType: categoryString = "ticket_type"; break;
                default: categoryString = "na"; break;
            }

            return categoryString;
        }


        public static string CategoryToPrefix(string categoryString)
        {

            string prefix = "NA";

            string lowerCase = FormatValue.Replace(categoryString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": prefix = "NA"; break;
                case "subscription": prefix = "SUBN"; break;
                case "store": prefix = "SHOP"; break;
                case "event": prefix = "TCKT"; break;
                case "raffle": prefix = "RFFL"; break;
                case "auction": prefix = "AUCT"; break;
                case "organization": prefix = "ORG"; break;
                case "class": prefix = "CLA"; break;
                case "store_item": prefix = "TKTT"; break;
                case "ticket_type": prefix = "CLA"; break;
                default: prefix = "NA"; break;
            }

            return prefix;
        }

        public static Category PrefixToCategory(string prefix)
        {
            Category category = Category.NA;

            switch (prefix)
            {
                case "NA": category = Category.NA; break;
                case "SUBN": category = Category.Subscription; break;
                case "SHOP": category = Category.Store; break;
                case "TCKT": category = Category.Event; break;
                case "RFFL": category = Category.Raffle; break;
                case "AUCT": category = Category.Auction; break;
                case "ORG": category = Category.Organization; break;
                case "CLA": category = Category.Class; break;
                case "TKTT": category = Category.TicketType; break;
                case "SHPI": category = Category.StoreItem; break;
                default: category = Category.NA; break;
            }

            return category;
        }
    }
}
