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
    public class ChargebackReason
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class ChargebackReasons
    {
        protected static List<ChargebackReason>? _lstReason = null;
        protected static Dictionary<string, object>? _htblReason = null;

        public static async Task<List<ChargebackReason>?> GetChargebackReasonsAsync(ILambdaContext context)
        {
            if (_lstReason != null)
            {
                return _lstReason;
            }

            string json = await GetChargebackReasonsJsonAsync(context);

            if (FormatValue.NotEmptyValue(json))
            {
                _lstReason = JsonConvert.DeserializeObject<List<ChargebackReason>>(json);
            }

            return _lstReason;
        }

        public static async Task<Dictionary<string, object>> GetChargebackReasonsTableAsync(ILambdaContext context)
        {
            if (_htblReason != null)
            {
                return _htblReason;
            }

            _htblReason = new Dictionary<string, object>();
            List<ChargebackReason>? reasons = await GetChargebackReasonsAsync(context);

            if (reasons != null)
            {
                foreach (ChargebackReason reason in reasons)
                {
                    _htblReason.Add(reason.Name, reason);
                }
            }

            return _htblReason;
        }

        public static async Task<string> GetChargebackReasonsJsonAsync(ILambdaContext context)
        {
            S3CloudStorage storage = new S3CloudStorage(context);
            return await storage.GetContentJsonFileAsync("chargeback_reasons.json");
        }
    }
}
