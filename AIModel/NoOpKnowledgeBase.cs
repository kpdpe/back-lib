using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public sealed class NoOpKnowledgeBase : IKnowledgeBase
    {
        public Task<IReadOnlyList<RagPassage>> RetrieveAsync(string query, int topK, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<RagPassage>>(Array.Empty<RagPassage>());
    }
}
