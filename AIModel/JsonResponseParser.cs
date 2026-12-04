using Amazon.Lambda.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public static class JsonResponseParser
    {
        public static T? ParseObject<T>(
            string rawResponse,
            ILambdaContext? context = null)
        {
            string cleanJson =
                ExtractJsonObject(rawResponse);

            try
            {
                return JsonConvert.DeserializeObject<T>(cleanJson);
            }
            catch (Exception ex)
            {
                Logger.LogLine(
                    $"AI JSON parse failed. Error={ex.Message}. Raw={rawResponse}. Clean={cleanJson}",
                    context);

                throw;
            }
        }

        public static string ExtractJsonObject(
            string rawResponse)
        {
            if (string.IsNullOrWhiteSpace(rawResponse))
                return "{}";

            rawResponse = rawResponse.Trim();

            int start = rawResponse.IndexOf('{');
            int end = rawResponse.LastIndexOf('}');

            if (start >= 0 && end > start)
            {
                string json =
                    rawResponse.Substring(
                        start,
                        end - start + 1);

                JToken.Parse(json);
                return json;
            }

            return rawResponse;
        }
    }
}
