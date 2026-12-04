using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Country
    {
        // Full name of the country 
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // aplph-2 country code
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // country dial code
        [JsonProperty("dial_code")]
        public string DialCode { get; set; } = DefaultValue.EMPTY_STRING;

        // 3 character currency code 
        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("latitude")]
        public double Latitude { get; set; } = 0;

        [JsonProperty("longitude")]
        public double Longitude { get; set; } = 0;
    }

    public sealed class CountryList
    {
        static List<Country>? _lstCountry = new();
        static Dictionary<string, object>? _htblCountryByCode = new();
        static Dictionary<string, object>? _htblCountryByName = new();

        public static async Task<List<Country>?> GetCountriesAsync(ILambdaContext context)
        {
            if (_lstCountry != null)
            {
                return _lstCountry;
            }

            string json = await GetCountriesJsonAsync(context);
            if (FormatValue.NotEmptyValue(json))
            {
                _lstCountry = JsonConvert.DeserializeObject<List<Country>>(json);
            }

            return _lstCountry;
        }

        public static async Task<Dictionary<string, object>?> GetCountriesTableByCodeAsync(ILambdaContext context)
        {

            if (_htblCountryByCode != null)
            {
                return _htblCountryByCode;
            }

            _htblCountryByCode = new Dictionary<string, object>();
            List<Country>? countries = await GetCountriesAsync(context);

            if (countries != null)
            {
                foreach (Country country in countries)
                {
                    _htblCountryByCode.Add(country.Code, country);
                }
            }
          
            return _htblCountryByCode;
        }

        public static async Task<Dictionary<string, object>?> GetCountriesTableByNameAsync(ILambdaContext context)
        {
            if (_htblCountryByName != null)
            {
                return _htblCountryByName;
            }

            _htblCountryByName = new Dictionary<string, object>();

            List<Country>? countries = await GetCountriesAsync(context);

            if (countries != null)
            {
                foreach (Country country in countries)
                {
                    _htblCountryByName.Add(country.Name, country);
                }
            }

            return _htblCountryByName;
        }

        public static async Task<string> GetCountriesJsonAsync(ILambdaContext context)
        {
            return await S3CloudStorage.ReadJsonFileAsync("countries.json", context);
        }
    }
}
