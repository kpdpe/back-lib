using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public interface IEmbeddingProvider
    {
        Task<float[]> EmbedAsync(string input, CancellationToken ct = default);
    }
}
