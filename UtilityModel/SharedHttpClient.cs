using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace ScanPay.Utility.Model
{

    public static class SharedHttpClient
    {
        public static readonly HttpClient Instance = Create();

        private static HttpClient Create()
        {
            var client = new HttpClient();
            return client;

        }
    }
}
