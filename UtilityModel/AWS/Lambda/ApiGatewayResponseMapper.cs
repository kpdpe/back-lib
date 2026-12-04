using Amazon.Lambda.APIGatewayEvents;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class ApiResponse<T>
    {
        public string Status { get; set; } = "success";
        public string Message { get; set; } = "";
        public T? Data { get; set; }
        public string CorrelationId { get; set; } = "";
    }
    
    public static class ApiGatewayResponseMapper
    {
        public static APIGatewayProxyResponse ToResponse<T>(
            ApiResponse<T> response,
            int statusCode = 200)
        {
            return new APIGatewayProxyResponse
            {
                StatusCode = statusCode,
                Headers = new Dictionary<string, string>
            {
                { "Content-Type", "application/json" },
                { "Access-Control-Allow-Origin", "*" }, // CORS
                { "Access-Control-Allow-Headers", "Content-Type,Authorization" }
            },
                Body = JsonConvert.SerializeObject(response)
            };
        }

        public static APIGatewayProxyResponse Error(
            string message,
            int statusCode = 500,
            string correlationId = "")
        {
            var res = new ApiResponse<object>
            {
                Status = "error",
                Message = message,
                CorrelationId = correlationId
            };

            return ToResponse(res, statusCode);
        }
    }
}
