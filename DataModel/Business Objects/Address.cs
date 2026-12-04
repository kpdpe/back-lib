using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class Address
    {
        [JsonProperty("street_1")]
        public string Street1 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("street_2")]
        public string Street2 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_name")]
        public string CountryName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("province")]
        public string Province { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("locality")]
        public string Locality { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("state")]
        public string State { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("city")]
        public string City { get; set; } = DefaultValue.EMPTY_STRING;

        public Address()
        {
        }

        public Address(string countryCode, ILambdaContext context)
        {
            Street1 = "";
            Street2 = "";
            PostalCode = "";
            CountryName = "";
            CountryCode = countryCode;
            Setup(countryCode, context);
        }

        public Address(string street1, string street2, string postalCode, string countryCode, ILambdaContext context)
        {
            Street1 = street1;
            Street2 = street2;
            PostalCode = postalCode;
            CountryName = "";
            CountryCode = countryCode;
            Setup(countryCode, context);
        }

        public static bool IsStateAddress(string countryCode)
        {
            bool isStateAddress = false;
            switch (Model.CountryCode.CodeToType(countryCode))
            {
                case Model.CountryCode.Type.US:
                case Model.CountryCode.Type.India:
                    isStateAddress = true;
                    break;
            }

            return isStateAddress;
        }

        public static bool IsProvinceAddress(string countryCode)
        {
            bool isProvinceAddress = false;
            switch (Model.CountryCode.CodeToType(countryCode))
            {
                case Model.CountryCode.Type.Canada:
                case Model.CountryCode.Type.Philippine:
                case Model.CountryCode.Type.Rwanda:
                case Model.CountryCode.Type.Vietnam:
                    isProvinceAddress = true;
                    break;
            }

            return isProvinceAddress;
        }

        public static Address? Instance(string countryCode, string jsonAddress, ILambdaContext context)
        {
            Address? address = null;

            if (IsStateAddress(countryCode))
            {
                if (FormatValue.EmptyValue(jsonAddress))
                {
                    address = new StateAddress(countryCode, context);
                }
                else
                {
                    address = JsonConvert.DeserializeObject<StateAddress>(jsonAddress);
                }
            }
            else
            {
                if (FormatValue.EmptyValue(jsonAddress))
                {
                    address = new ProvincialAddress(countryCode, context);
                }
                else
                {
                    address = JsonConvert.DeserializeObject<ProvincialAddress>(jsonAddress);
                }
            }

            return address;
        }

        protected async void Setup(string countryCode, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(countryCode))
            {
                Dictionary<string, object>? hashCountries = await CountryList.GetCountriesTableByCodeAsync(context);
                if (hashCountries != null)
                {
                    if (hashCountries.ContainsKey(countryCode))
                    {
                        CountryName = ((Country)hashCountries[countryCode]).Name;
                    }
                }
            }
        }

        protected bool IsValidStatAddress()
        {
            if (FormatValue.EmptyValue(Street1))
            {
                return false;
            }

            if (FormatValue.EmptyValue(City))
            {
                return false;
            }

            if (FormatValue.EmptyValue(State))
            {
                return false;
            }

            if (FormatValue.EmptyValue(PostalCode))
            {
                return false;
            }


            return true;
        }

        protected bool IsValidProvinceAddress()
        {
            if (FormatValue.EmptyValue(Street1))
            {
                return false;
            }

            if (FormatValue.EmptyValue(Locality))
            {
                return false;
            }

            if (FormatValue.EmptyValue(Province))
            {
                return false;
            }

            if (FormatValue.EmptyValue(PostalCode))
            {
                return false;
            }

            return true;
        }

        public bool IsValid()
        {
            bool isValid = false;

            if (Address.IsStateAddress(CountryCode))
            {
                isValid = IsValidStatAddress();
            }
            else
            {
                isValid = IsValidProvinceAddress();
            }

            return isValid;
        }

        public string ToGeoAddress()
        {
            string geoAddress = "";

            if (Address.IsStateAddress(CountryCode))
            {
                geoAddress = $"{Street1}, {City}, {State} {PostalCode}, {CountryCode}";
            }
            else
            {
                geoAddress = $"{Street1}, {Locality}, {Province} {PostalCode}, {CountryCode}";
            }

            return geoAddress;
        }

        public string ToFormattedAddress()
        {
            string formattedAddress = "";

            if (Address.IsStateAddress(CountryCode))
            {
                if (FormatValue.NotEmptyValue(Street2))
                {
                    formattedAddress = $"{Street1} {Street2}, {City}, {State} {PostalCode}";
                }
                else
                {
                    formattedAddress = $"{Street1}, {City}, {State} {PostalCode}";
                }
            }
            else
            {
                if (FormatValue.NotEmptyValue(Street2))
                {
                    formattedAddress = $"{Street1} {Street2}, {Locality}, {Province} {PostalCode}";
                }
                else
                {
                    formattedAddress = $"{Street1}, {Locality}, {Province} {PostalCode}";
                }
            }

            return formattedAddress;
        }
    }

    public class ProvincialAddress : Address
    {
        protected ProvincialAddress()
            : base()
        {
        }

        public ProvincialAddress(Address address, ILambdaContext context)
          : base(address.Street1, address.Street2, address.PostalCode, address.CountryCode, context)
        {
            Province = address.Province;
        }

        public ProvincialAddress(string countryCode, ILambdaContext context)
            : base(countryCode, context)
        {
            Street1 = "";
            Street2 = "";
            Province = "";
            PostalCode = "";
        }

        public ProvincialAddress(string street1, string street2, string locality, string province, string postalCode, string countryCode, ILambdaContext context)
            : base(countryCode, context)
        {
            Street1 = street1;
            Street2 = street2;
            Locality = locality;
            Province = province;
            PostalCode = postalCode;
        }
    }

    public class StateAddress : Address
    {
        protected StateAddress()
            : base()
        {
        }

        public StateAddress(Address address, ILambdaContext context)
            : base(address.Street1, address.Street2, address.PostalCode, address.CountryCode, context )
        {
            City = address.City;
        }

        public StateAddress(string countryCode, ILambdaContext context)
            : base(countryCode, context)
        {
            Street1 = "";
            Street2 = "";
            City = "";
            PostalCode = "";
        }

        public StateAddress(string street1, string street2, string city, string state, string postalCode, string countryCode, ILambdaContext context) 
            : base(countryCode, context)
        {
            Street1 = street1;
            Street2 = street2;
            City = city;
            State = state;
            PostalCode = postalCode;
        }    
    }

    public class NamedAddress
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("address")]
        public Address Address{ get; set; } = new Address();

    }
}
