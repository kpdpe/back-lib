using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public class BaseAPI
    {
        protected static HttpClient _client = new HttpClient();
        
        protected string _url = "";
        protected string _baseUrl = "";
        protected string _fullUrl = "";

        protected ILambdaContext? _context = null;

        protected BaseAPI(ILambdaContext? context)
        {
            _context = context;
        }

        public BaseAPI(string fullUrl, ILambdaContext? context)
        {
            _fullUrl = fullUrl;
            _context = context;
        }
        
        public BaseAPI(string baseUrl, string url, ILambdaContext? context)
        {
            _baseUrl = baseUrl;
            _url = url;
            _fullUrl = _baseUrl + _url;

            _context = context;
        }

        public string Url
        {
            get { return _url; }
        }

        public string BaseUrl
        {
            get { return _baseUrl; }
        }

        protected async Task CheckForErrorAsync(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return;
            }

            throw ResponseStatusFactory.BadRequest(await response.Content.ReadAsStringAsync());
        }

        public async Task<string> InvokeGetAsync()
        {
            HttpResponseMessage response = await _client.GetAsync(_fullUrl);
            await CheckForErrorAsync(response);

            return await ContentToStringAsync(response.Content);
        }

        public async Task<string> InvokePostAsync(string data)
        {
            StringContent content = new StringContent(data);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await _client.PostAsync(_fullUrl, content);
            await CheckForErrorAsync(response);

            return await ContentToStringAsync(response.Content);
        }

        public async Task<string> InvokePostAsync(StringContent content)
        {
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await _client.PostAsync(_fullUrl, content);
            await CheckForErrorAsync(response);

            return await ContentToStringAsync(response.Content);
        }

        public async Task<string> InvokePutAsync(string data)
        {
            StringContent content = new StringContent(data);

            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await _client.PutAsync(_fullUrl, content);
            await CheckForErrorAsync(response);

            return await ContentToStringAsync(response.Content);
        }

        public async Task<string> InvokeDeleteAsync()
        {
            HttpResponseMessage response = await _client.DeleteAsync(_fullUrl);
            await CheckForErrorAsync(response);

            return await ContentToStringAsync(response.Content);
        }

        protected async Task<string> ContentToStringAsync(HttpContent content)
        {
            string result = await content.ReadAsStringAsync();

            result = result.TrimStart('\"');
            result = result.TrimEnd('\"');
            result = result.Replace("\\", "");

            return result;
        }
    }
}
