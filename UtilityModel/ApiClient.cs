using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public abstract class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly string _apiKey;

        public ApiClient(string baseUrl, string apiKey)
        {
            _httpClient = new HttpClient();
            _baseUrl = baseUrl;
            _apiKey = apiKey;
        }

        protected void SetHeaderRequest(string keyName, string keyValue) 
        {
            _httpClient.DefaultRequestHeaders.Add(keyName, keyValue);
        }

        protected abstract void AddHeaderRequest(string keyName);

        public async Task<string> GetAsync(string endpoint)
        {
            string url = $"{_baseUrl}/{endpoint}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                throw new HttpRequestException($"Failed to call API. Status code: {response.StatusCode}");
            }
        }

        public async Task<string> PostAsync(string endpoint, string content)
        {
            string url = $"{_baseUrl}/{endpoint}";

            HttpResponseMessage response = await _httpClient.PostAsync(url, new StringContent(content, Encoding.UTF8, "application/json"));

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                throw new HttpRequestException($"Failed to call API. Status code: {response.StatusCode}");
            }
        }

        public class ApiTokenClient : ApiClient
        {
            public ApiTokenClient(string baseUrl, string apiKey)
                : base(baseUrl, apiKey)
            {
                // Add API key to default request headers
                AddHeaderRequest("Authorization");
            }

            protected override void AddHeaderRequest(string keyName)
            {
                SetHeaderRequest(keyName, $"Bearer {_apiKey}");
            }
        }

        public class ApiKeyClient : ApiClient
        {
            public ApiKeyClient(string baseUrl, string apiKey, string apiKeyName="")
                : base(baseUrl, apiKey)
            {
                if (FormatValue.EmptyValue(apiKey))
                {
                    // Add API key to default request headers
                    AddHeaderRequest("x-api-key");
                }
                else 
                {
                    AddHeaderRequest(apiKeyName);
                }
            }

            protected override void AddHeaderRequest(string keyName)
            {
                SetHeaderRequest(keyName, _apiKey);
            }
        }
    }
}
