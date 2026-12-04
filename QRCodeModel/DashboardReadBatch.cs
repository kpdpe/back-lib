using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{
    // Bounded concurrency keeps dashboard latency from growing with every item,
    // while preserving source order and propagating failures to the caller.
    public static class DashboardReadBatch
    {
        public static async Task<TResult[]> MapAsync<T, TResult>(IReadOnlyList<T> items,
            int concurrency, Func<T, int, Task<TResult>> read)
        {
            if (concurrency < 1) throw new ArgumentOutOfRangeException(nameof(concurrency));
            using var slots = new SemaphoreSlim(concurrency);
            return await Task.WhenAll(items.Select(async (item, index) =>
            {
                await slots.WaitAsync();
                try { return await read(item, index); }
                finally { slots.Release(); }
            }));
        }
    }
}
