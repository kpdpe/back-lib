using Amazon.DynamoDBv2.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.Raffle.Model
{
    public static class RaffleEntryWriter
    {
        public static async Task WriteAsync(List<WriteRequest> entries,
            Func<BatchWriteItemRequest, Task<BatchWriteItemResponse>> write,
            Func<TimeSpan, Task> delay = null)
        {
            delay ??= duration => Task.Delay(duration);
            foreach (var batch in entries.Chunk(25))
            {
                var pending = new Dictionary<string, List<WriteRequest>> {
                    ["RaffleTicket"] = batch.ToList()
                };
                for (int attempt = 0; ; attempt++)
                {
                    var result = await write(new BatchWriteItemRequest { RequestItems = pending });
                    pending = result.UnprocessedItems;
                    if (pending == null || pending.Values.All(items => items.Count == 0)) break;
                    if (attempt >= 5)
                        throw new InvalidOperationException("Raffle entries remain unprocessed; fulfillment must be retried.");
                    await delay(TimeSpan.FromMilliseconds(100 * (1 << attempt)));
                }
            }
        }
    }
}
