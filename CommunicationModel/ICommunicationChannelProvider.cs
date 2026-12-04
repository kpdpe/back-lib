using Amazon.Lambda.Core;
using System.Threading.Tasks;

namespace ScanPay.Communication.Model
{
    public interface ICommunicationChannelProvider<TMessage, TResult>
        where TResult : CommunicationProviderResult
    {
        string ChannelType { get; }

        bool IsConfigured { get; }

        Task<TResult> SendAsync(
            TMessage message,
            ILambdaContext context);
    }
}
