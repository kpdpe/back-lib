using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class CorrelationHelper
    {
        public static string GetCorrelationID(
            APIGatewayProxyRequest request,
            ILambdaContext context)
        {
            if (request?.Headers != null)
            {
                if (request.Headers.TryGetValue("x-correlation-id", out var cid))
                    return cid;

                if (request.Headers.TryGetValue("X-Correlation-Id", out cid))
                    return cid;
            }

            return context?.AwsRequestId ?? Guid.NewGuid().ToString();
        }
    }
}
