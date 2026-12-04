using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeType
    {
        public enum Type
        {
            NA = -1,
            PercentDiscount = 0,        // % off
            FixedAmountDiscount = 1,    // amount off
            FreeGift = 2,               // free gift - BOGO (buy one get one free)
            LimitedTimeOffer = 3,       // special price for first x days or by end date
            Referral = 4,               // referral discount - referral a friend and get a discount offer
            FirstTimeDiscount = 5,      // 1st time discount 
            PunchCard = 6,              // punch card -- buy x and get discount when x is completed
            FixedCountDiscount = 7,     // a count discount - discount for three (fixed count) months, three (fixed count) free tickets
            CountLimit = 8              // up to count limit 
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "percent_discount": type = Type.PercentDiscount; break;
                case "fixed_amount_discount": type = Type.FixedAmountDiscount; break;
                case "fixed_count_discount": type = Type.FixedCountDiscount; break;
                case "free_gift": type = Type.FreeGift; break;
                case "limited_time_offer": type = Type.LimitedTimeOffer; break;
                case "referral": type = Type.Referral; break;
                case "first_time_discount": type = Type.FirstTimeDiscount; break;
                case "punch_card": type = Type.PunchCard; break;
                case "count_limit": type = Type.CountLimit; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(PromoCodeType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.PercentDiscount: typeString = "percent_discount"; break;
                case Type.FixedAmountDiscount: typeString = "fixed_amount_discount"; break;
                case Type.FixedCountDiscount: typeString = "fixed_count_discount"; break;
                case Type.FreeGift: typeString = "free_gift"; break;
                case Type.LimitedTimeOffer: typeString = "limited_time_offer"; break;
                case Type.Referral: typeString = "referral"; break;
                case Type.FirstTimeDiscount: typeString = "first_time_discount"; break;
                case Type.PunchCard: typeString = "punch_card"; break;
                case Type.CountLimit: typeString = "count_limit"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
