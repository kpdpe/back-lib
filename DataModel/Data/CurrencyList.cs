using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Currency
    {
        // Full name of the country 
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // aplph-2 country code
        // country dial code
        [JsonProperty("symbol")]
        public string Symbol { get; set; } = DefaultValue.EMPTY_STRING;

        // 3 character currency code 
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("symbol_native")]
        public string NativeSymbol { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("decimal_digits")]
        public int DecimalDigits { get; set; } = 0;

        [JsonProperty("rounding")]
        public int Rounding { get; set; } = 0;

        [JsonProperty("name_pluaral")]
        public string PluralName { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public sealed class CurrencyList
    {
        static Hashtable? _htblCurrency = null;
        static List<Currency>? _lstCurrency = null;

        public static async Task<Hashtable?> GetCurrenciesTableAsync(ILambdaContext context)
        {
            if (_htblCurrency != null)
            {
                return _htblCurrency;
            }

            string json = await GetCurrenciesJsonAsync(context);

            if (FormatValue.NotEmptyValue(json))
            {
                _htblCurrency = JsonConvert.DeserializeObject<Hashtable>(json);
            }

            return _htblCurrency;
        }

        public static async Task<List<Currency>?> GetCurrenciesAsync(
            ILambdaContext context)
        {
            if (_lstCurrency != null)
                return _lstCurrency;

            Hashtable? currencyTable =
                await GetCurrenciesTableAsync(context);

            if (currencyTable == null)
                return null;

            var currencies =
                new List<Currency>();

            foreach (DictionaryEntry entry in currencyTable)
            {
                if (entry.Value is Currency currency)
                {
                    currencies.Add(currency);
                }
            }

            _lstCurrency = currencies;

            return _lstCurrency;
        }

        public static async Task<string> GetCurrenciesJsonAsync(ILambdaContext context)
        {
            return await S3CloudStorage.ReadJsonFileAsync("currencies.json", context);
        }
    }
}
