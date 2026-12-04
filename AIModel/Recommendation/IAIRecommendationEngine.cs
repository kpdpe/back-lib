using Amazon.Lambda.Core;
using ScanPay.AI.Model;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public interface IAIRecommendationEngine
    {
        Task<AIRecommendationResult> GenerateAsync(
            AIRecommendationRequest request,
            ILambdaContext lambdaContext,
            CancellationToken cancellationToken = default);
    }
}
