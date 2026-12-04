using System;
using System.Collections.Generic;
using System.Text;

using Amazon.CognitoIdentityProvider.Model;

namespace ScanPay.Account.Model
{
    public class Attribute
    {
        protected const int USER_ATTRIBUTE_CUTOFF = 20;

        public enum Name
        {
            NA = -1,
            Address = 0,
            DOB = 1,
            Email = 2,
            LastName = 3,
            Sex = 4,
            FirstName = 5,
            CountryCode = 6,
            MiddleName = 7,
            Name = 8,
            NickName = 9,
            Phone = 10,
            Picture = 11, 
            PreferredName = 12,
            Profile = 13,
            TimeZone = 14,
            UpdatedAt  = 15,
            Website = 16,
            EmailVerified = 17,
            PhoneVerified = 18,
            ID = 19,
            Username = 20,
            AccountStatus = 21,
            AccountType = 22,
            BusinessInfo = 23,
            Preference = 24,
            Pin = 25
        };

        //Note: need to prefix custom attribute with custom:<attribute_name>
        protected static string[] _attributes =
        {
            "address",
            "birthdate",
            "email",
            "family_name",
            "gender",
            "given_name",
            "locale",
            "middle_name",
            "name",
            "nickname",
            "phone_number",
            "picture",
            "preferred_username",
            "profile",
            "timezone",
            "updated_at",
            "website",
            "email_verified",
            "phone_number_verified",
            "sub",
            "username",
            "account_status",
            "account_type",
            "business_info",
            "preference",
            "pin"
        };

        public static string GetAttribute(Attribute.Name name)
        {
            string attrName = _attributes[(int)name];
            if ((int)name > USER_ATTRIBUTE_CUTOFF)
            {
                attrName = string.Format("custom:{0}", attrName);
            }
            return attrName;
        }

        public static Name StringToName(string attribute)
        {
            Name name = Name.NA;

            switch (attribute)
            {
                case "address": name = Name.Address; break;
                case "birthdate": name = Name.DOB; break;
                case "email": name = Name.Email; break;
                case "family_name": name = Name.LastName; break;
                case "gender": name = Name.Sex; break;
                case "given_name": name = Name.FirstName; break;
                case "locale": name = Name.CountryCode; break;
                case "middle_name": name = Name.MiddleName; break;
                case "name": name = Name.Name; break;
                case "nickname": name = Name.NickName; break;
                case "phone_number": name = Name.Phone; break;
                case "picture": name = Name.Picture; break;
                case "preferred_username": name = Name.PreferredName; break;
                case "profile": name = Name.Profile; break;
                case "timezone": name = Name.TimeZone; break;
                case "updated_at": name = Name.UpdatedAt; break;
                case "website": name = Name.Website; break;
                case "email_verified": name = Name.EmailVerified; break;
                case "phone_number_verified": name = Name.PhoneVerified; break;
                case "sub": name = Name.ID; break;
                case "username": name = Name.Username; break;
                case "account_status": name = Name.AccountStatus; break;
                case "account_type": name = Name.AccountType; break;
                case "business_info": name = Name.BusinessInfo; break;
                case "preference": name = Name.Preference; break;
                case "pin": name = Name.Pin; break;
                default: name = Name.NA; break;
            }

            return name;
        }

        protected static AttributeType Get(string name, string value)
        {
            AttributeType attributeType = new AttributeType()
            {
                Name = name,
                Value = value
            };

            return attributeType;
        }

        public static AttributeType Get(Name attribute, string value)
        {
            string nameOfAttribute = _attributes[(int)attribute];
            // Cognito requires custome attribute to be prefix by custom:<attribute_name>
            if ((int)attribute > USER_ATTRIBUTE_CUTOFF)
            {
                nameOfAttribute = string.Format("custom:{0}", nameOfAttribute);
            }
            return Get(nameOfAttribute, value);
        }
    }
}
