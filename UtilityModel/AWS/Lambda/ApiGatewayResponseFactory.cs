using Amazon.Lambda.APIGatewayEvents;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ScanPay.Utility.Model
{
    public static class ApiGatewayResponseFactory
    {
        public static Dictionary<string, string> DefaultHeaders()
        {
            return new Dictionary<string, string>
            {
                ["Content-Type"] = "application/json",
                ["Access-Control-Allow-Origin"] = "*",
                ["Access-Control-Allow-Headers"] = "Content-Type,Authorization,X-Requested-With",
                ["Access-Control-Allow-Methods"] = "OPTIONS,GET,POST,PUT,DELETE"
            };
        }

        public static APIGatewayProxyResponse Create<T>(T response)
            where T : LambdaResponse, new()
        {
            return new APIGatewayProxyResponse
            {
                StatusCode = (int)response.Code,
                Headers = DefaultHeaders(),
                Body = JsonConvert.SerializeObject(response),
                IsBase64Encoded = false
            };
        }

        public static APIGatewayProxyResponse FromResponseStatus(
            ResponseStatus? status)
        {
            ArgumentNullException.ThrowIfNull(status);

            return new APIGatewayProxyResponse
            {
                StatusCode = ResponseStatusException.MapStatusCode(status),
                Headers = DefaultHeaders(),
                Body = status.ToJson(),
                IsBase64Encoded = false
            };
        }
    }
}
