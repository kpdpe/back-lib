using Amazon.Lambda.Core;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public interface IRecommendationImageResolver
    {
        Task<RecommendationImageResolution>
            WaitForGeneratedImageAsync(
                string recommendationID,
                ILambdaContext context,
                TimeSpan timeout,
                TimeSpan pollInterval,
                CancellationToken cancellationToken = default);
    }
}