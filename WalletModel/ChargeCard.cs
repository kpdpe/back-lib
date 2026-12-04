using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

namespace ScanPay.Wallet.Model
{
    public class ChargeCard
    {
        //http://www.regular-expressions.info/creditcard.html
        //# Visa: ^4[0-9]{12}(?:[0-9]{3})?$ All Visa card numbers call with a 4. New cards have 16 digits. Old cards have 13.
        //# MasterCard:  All MasterCard numbers call with the numbers 51 through 55. All have 16 digits.
        //# American Express: ^3[47][0-9]{13}$ American Express card numbers call with 34 or 37 and have 15 digits.
        //# Diners Club: ^3(?:0[0-5]|[68][0-9])[0-9]{11}$ Diners Club card numbers begin with 300 through 305, 36 or 38. All have 14 digits. There are Diners Club cards that begin with 5 and have 16 digits. These are a joint venture between Diners Club and MasterCard, and should be processed like a MasterCard.
        //# Discover: ^6(?:011|5[0-9]{2})[0-9]{12}$ Discover card numbers begin with 6011 or 65. All have 16 digits.
        //# JCB: ^(?:2131|1800|35\d{3})\d{11}$ JCB 

        public static readonly string AMEXPattern = @"^3[47][0-9]{13}$";
        public static readonly string MasterCardPattern = @"^5[1-5][0-9]{14}$";
        public static readonly string VisaCardPattern = @"^4[0-9]{12}(?:[0-9]{3})?$";
        public static readonly string DinersClubCardPattern = @"^3(?:0[0-5]|[68][0-9])[0-9]{11}$";
        public static readonly string enRouteCardPattern = @"^(2014|2149)";
        public static readonly string DiscoverCardPattern = @"^6(?:011|5[0-9]{2})[0-9]{12}$";
        public static readonly string JCBCardPattern = @"^(?:2131|1800|35\d{3})\d{11}$";
        public static readonly string UnionPayCardPattern = @"^(62[0-9]{14,17})$";
        public static readonly string MaestroCardPattern = @"^(5018|5020|5038|6304|6759|6761|6763)[0-9]{8,15}$";
        public static readonly string SoloCardPattern = @"^(6334|6767)[0-9]{12}|(6334|6767)[0-9]{14}|(6334|6767)[0-9]{15}$";


        protected NameValueCollection _patterns;
        protected string _cardNumber = "";

        public NameValueCollection CardPatterns
        {
            get
            {
                if (this._patterns == null)
                {
                    this._patterns = new NameValueCollection();
                    this._patterns.Add("Amex", AMEXPattern);
                    this._patterns.Add("MC", MasterCardPattern);
                    this._patterns.Add("Visa", VisaCardPattern);
                    this._patterns.Add("Diners", DinersClubCardPattern);
                    this._patterns.Add("enRoute", enRouteCardPattern);
                    this._patterns.Add("Discover", DiscoverCardPattern);
                    this._patterns.Add("JCB", JCBCardPattern);
                    this._patterns.Add("UPay", UnionPayCardPattern);
                    this._patterns.Add("Maestro", MaestroCardPattern);
                    this._patterns.Add("Solo", SoloCardPattern);

                }
                return this._patterns;
            }
            set
            {
                this._patterns = value;
            }
        }

        protected ChargeCard()
        {
        }

        public ChargeCard(string cardNumber)
        {
            _cardNumber = cardNumber;
        }

        public string GetCardType()
        {

            string cardType = "Unknown";

            try
            {
                string cardNum = _cardNumber.Replace(" ", "").Replace("-", "");
                Regex regex;
                foreach (string cardTypeName in this.CardPatterns.Keys)
                {
                    regex = new Regex(this.CardPatterns[cardTypeName]);
                    if (regex.IsMatch(cardNum))
                    {
                        cardType = cardTypeName;
                        break;
                    }
                }
            }
            catch (Exception)
            {
            }
            return cardType;
        }
    }
}
