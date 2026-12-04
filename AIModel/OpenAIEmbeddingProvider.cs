using OpenAI;
using OpenAI.Embeddings;
using ScanPay.Utility.Model;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;


namespace ScanPay.AI.Model
{
    public sealed class OpenAiEmbeddingProvider : IEmbeddingProvider
    {
        private readonly EmbeddingClient _client;

        public OpenAiEmbeddingProvider(string apiKey, string model = "text-embedding-3-small")
        {
            var openAi = new OpenAIClient(apiKey);
            _client = openAi.GetEmbeddingClient(model);
        }

        public async Task<float[]> EmbedAsync(string input, CancellationToken ct = default)
        {
            var result = await _client.GenerateEmbeddingAsync(input, cancellationToken: ct);

            // Explicit, null-safe string extraction
            var json = result?.ToString();
            if (string.IsNullOrWhiteSpace(json))
            {
                throw ResponseStatusFactory.BadRequest("Embedding response was empty.");
            }

            using var doc = JsonDocument.Parse(json);

            var embArray = doc.RootElement
                .GetProperty("data")[0]
                .GetProperty("embedding");

            var vector = new float[embArray.GetArrayLength()];
            int i = 0;
            foreach (var v in embArray.EnumerateArray())
            {
                vector[i++] = v.GetSingle();
            }

            return vector;
        }
    }
}
