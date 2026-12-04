using Npgsql;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.AI.Model
{

    public sealed class PostgresKnowledgeBase : IKnowledgeBase
    {
        private readonly string _connString;
        private readonly IEmbeddingProvider _embeddings;

        // Register once per process
        //private static bool _pgvectorRegistered;

        public PostgresKnowledgeBase(string connString, IEmbeddingProvider embeddings)
        {
            _connString = connString ?? throw ResponseStatusFactory.BadRequest(nameof(connString));
            _embeddings = embeddings ?? throw ResponseStatusFactory.BadRequest(nameof(embeddings));
        }

        public async Task<IReadOnlyList<RagPassage>> RetrieveAsync(string query, int topK, CancellationToken ct = default)
        {
            if (FormatValue.EmptyValue(query))
            {
                return Array.Empty<RagPassage>();
            }

            if (topK <= 0)
            {
                return Array.Empty<RagPassage>();
            }

            var qEmbedding = await _embeddings.EmbedAsync(query, ct);

            await using var conn = new NpgsqlConnection(_connString);
            await conn.OpenAsync(ct);

            const string sql = @"
                SELECT doc_id, doc_title, doc_url, content
                FROM kb_chunks
                ORDER BY embedding <=> @q
                LIMIT @k;";

            await using var cmd = new NpgsqlCommand(sql, conn);

            // Explicit parameter typing is more reliable across versions
            cmd.Parameters.Add(new NpgsqlParameter("q", new Pgvector.Vector(qEmbedding)));
            cmd.Parameters.Add(new NpgsqlParameter("k", topK));

            var results = new List<RagPassage>(topK);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                results.Add(new RagPassage(
                    Id: reader.GetString(0),
                    Title: reader.GetString(1),
                    Text: reader.GetString(3),
                    Url: reader.IsDBNull(2) ? null : reader.GetString(2)
                ));
            }

            return results;
        }
    }
}
