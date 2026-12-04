using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public sealed record RagPassage(
        string Id,
        string Title,
        string Text,
        string? Url
    );

    public interface IKnowledgeBase
    {
        Task<IReadOnlyList<RagPassage>> RetrieveAsync(string query, int topK, CancellationToken ct = default);
    }
}
