using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class UrlFile
    {
        private static readonly HttpClient _httpClient = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        /// <summary>
        /// Returns true if the file exists at the URL.
        /// Optionally verifies the MIME type (e.g. "application/pdf", "image/jpeg").
        /// </summary>
        public static async Task<bool> FileExistsAsync(
            string fileUrl,
            string? expectedContentType = null)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
                return false;

            try
            {
                // Try HEAD first
                using var request = new HttpRequestMessage(HttpMethod.Head, fileUrl);

                using var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead);

                if (response.IsSuccessStatusCode)
                    return ValidateContentType(response, expectedContentType);

                // Some servers don't allow HEAD
                if (response.StatusCode != HttpStatusCode.MethodNotAllowed)
                    return false;
            }
            catch
            {
                // Ignore and fall back to GET
            }

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, fileUrl);

                using var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead);

                if (!response.IsSuccessStatusCode)
                    return false;

                return ValidateContentType(response, expectedContentType);
            }
            catch
            {
                return false;
            }
        }

        private static bool ValidateContentType(
            HttpResponseMessage response,
            string? expectedContentType)
        {
            if (string.IsNullOrWhiteSpace(expectedContentType))
                return true;

            var actual = response.Content.Headers.ContentType?.MediaType;

            return string.Equals(
                actual,
                expectedContentType,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
