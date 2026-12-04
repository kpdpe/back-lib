using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ConfigSettingsOperation
    {
        public static async Task<string> GetLocationServiceAPIKeyAsync(ILambdaContext context)
        {
            string apiKey = "";

            try
            {
                List<NameValue>? nameValues = await AppConfigSettings.GetLocationServiceSettingsAsync(context);
                if (nameValues != null) 
                {
                    NameValue? nameValue = nameValues.Find(item => FormatValue.IsEqual(item.Name, "google"));
                    if (nameValue != null) 
                    {
                        // extract value and decrypt it
                        string keyValue = nameValue.Value;
                        if (FormatValue.NotEmptyValue(keyValue)) 
                        {
                            apiKey = await DataOperation.DecryptDataAsync(keyValue, "", context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetLocationServiceAPIKey", ex, context);
                throw;
            }

            return apiKey;
        }
    }
}
