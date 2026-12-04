using Amazon.EventBridge;
using Amazon.EventBridge.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class CentralizeLoggingEventPublisher
    {
        private static readonly Lazy<IAmazonEventBridge> Client = new(() => new AmazonEventBridgeClient());

        public static Task PublishAsync(CriticalErrorEvent evt, ILambdaContext context,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(evt);
            if (string.IsNullOrWhiteSpace(evt.EventID)) evt.EventID = Guid.NewGuid().ToString("N");
            if (string.IsNullOrWhiteSpace(evt.CriticalErrorID))
                evt.CriticalErrorID = "ERR#" + ScanPay.DataModel.Model.CriticalErrorHash.Build(evt);
            return PublishAsync(Client.Value,
                LambdaEnvironment.CentralizeLoggingBus(context) ?? "",
                LambdaEnvironment.CentralizeLoggingEventSource(context) ?? "",
                evt.EventType, evt, evt.TimestampUtc, cancellationToken);
        }

        // Listener overload: no recursive logging on this failure path.
        public static async Task PublishAsync(IAmazonEventBridge client, string busName,
            string source, string eventType, object detail, DateTime timestampUtc,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(busName) || string.IsNullOrWhiteSpace(source)
                || string.IsNullOrWhiteSpace(eventType))
                throw new ArgumentException("Event bus, source, and type are required.");
            var response = await client.PutEventsAsync(new PutEventsRequest
            {
                Entries = new List<PutEventsRequestEntry>
                {
                    new PutEventsRequestEntry
                    {
                        EventBusName = busName, Source = source, DetailType = eventType,
                        Detail = JsonConvert.SerializeObject(detail), Time = timestampUtc
                    }
                }
            }, cancellationToken).ConfigureAwait(false);
            if (response.FailedEntryCount > 0 || response.Entries == null
                || response.Entries.Count != 1 || !string.IsNullOrEmpty(response.Entries[0].ErrorCode)
                || string.IsNullOrEmpty(response.Entries[0].EventId))
                throw new InvalidOperationException("EventBridge did not accept the event.");
        }
    }
}
