using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TokenGlossaryItem
    {
        [JsonProperty("personalize", NullValueHandling = NullValueHandling.Ignore)]
        public EmailPersonalizeField? Personalize { get; set; }

        [JsonProperty("token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("definition")]
        public string Definition { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class TokenGlossary
    {
        public static async Task<List<TokenGlossaryItem>?> GetTokenGlossaryAsync(ILambdaContext context)
        {
            List<TokenGlossaryItem>? items = null;

            items = MemcachedStore.Get<List<TokenGlossaryItem>> (MemcachedStore.TOKEN_GLOSSARY + "-authoring-v1", context);
            if (items == null) 
            { 
                items = new List<TokenGlossaryItem>();

                string json = await GetTokenGlossaryJsonAsync(context);
                if (FormatValue.NotEmptyValue(json))
                {
                    items = EmailContentDictionary.Merge(JsonConvert.DeserializeObject<List<TokenGlossaryItem>>(json) ?? new List<TokenGlossaryItem>());

                    if (items != null)
                    {
                        MemcachedStore.AddOrUpdate<List<TokenGlossaryItem>>(MemcachedStore.TOKEN_GLOSSARY + "-authoring-v1", items, context, System.DateTime.UtcNow.AddMinutes(5));
                    }
                }
            }

            return items;
        }

        public static async Task<string> GetTokenGlossaryJsonAsync(ILambdaContext context)
        {
            return await S3CloudStorage.ReadJsonFileAsync("token_glossary.json", context);
        }
    }
}
