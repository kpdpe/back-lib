using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Newtonsoft.Json;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace ScanPay.Artifact.Model;

public sealed class ArtifactDelivery(ArtifactSettings settings, IAmazonSecretsManager secrets, HttpClient http)
{
    public string PublicUrl(string key) => settings.BaseUrl + "/" + string.Join('/', key.Split('/').Select(Uri.EscapeDataString));

    public async Task<string> AuthorizedUrlAsync(ManagedArtifact artifact, ArtifactScope scope, DateTimeOffset? expiry = null)
    {
        artifact.RequireOwner(scope, settings);
        if (artifact.AccessClassification == "public") return PublicUrl(artifact.Key);
        var secret = await secrets.GetSecretValueAsync(new GetSecretValueRequest { SecretId = settings.SigningSecretArn });
        using var rsa = RSA.Create();
        rsa.ImportFromPem(secret.SecretString);
        return Sign(PublicUrl(artifact.Key), settings.SigningKeyId, rsa,
            expiry ?? DateTimeOffset.UtcNow.AddSeconds(settings.SignedUrlSeconds));
    }

    public static string Sign(string url, string publicKeyId, RSA key, DateTimeOffset expires)
    {
        var uri = new Uri(url);
        if (uri.Scheme != "https" || uri.Query != "" || uri.Fragment != "" || url.Contains('*'))
            throw new ArgumentException("Only exact HTTPS artifact paths may be authorized.");
        long epoch = expires.ToUnixTimeSeconds();
        string policy = "{\"Statement\":[{\"Resource\":" + JsonConvert.SerializeObject(url) +
            ",\"Condition\":{\"DateLessThan\":{\"AWS:EpochTime\":" + epoch + "}}}]}";
        string signature = Convert.ToBase64String(key.SignData(Encoding.UTF8.GetBytes(policy), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
            .Replace('+', '-').Replace('=', '_').Replace('/', '~');
        return url + "?Expires=" + epoch + "&Signature=" + signature + "&Key-Pair-Id=" + publicKeyId + "&Hash-Algorithm=SHA256";
    }

    public async Task VerifyAsync(ManagedArtifact artifact, ArtifactScope scope, CancellationToken cancellationToken = default)
    {
        string url = await AuthorizedUrlAsync(artifact, scope);
        for (int attempt = 0; ; attempt++)
        {
            using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                string mime = response.Content.Headers.ContentType?.MediaType ?? "";
                if (!response.Headers.Contains("X-Amz-Cf-Id") ||
                    !response.Headers.Via.Any(via => via.ToString().Contains("cloudfront", StringComparison.OrdinalIgnoreCase)) ||
                    mime != artifact.ContentType.Split(';')[0])
                    throw new InvalidDataException("Artifact delivery returned incorrect headers or content type.");
                using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                byte[] bytes = await ReadBoundedAsync(stream, artifact.FileSize, cancellationToken);
                if (bytes.LongLength != artifact.FileSize || ManagedArtifact.Hash(bytes) != artifact.ContentHash)
                    throw new InvalidDataException("Artifact delivery checksum does not match the stored version.");
                break;
            }
            if (attempt >= 2 || (int)response.StatusCode is not (403 or 404 or 502 or 503 or 504))
                throw new InvalidDataException("Artifact delivery validation failed. Retry this import after delivery is available.");
            await Task.Delay(TimeSpan.FromSeconds(attempt + 1), cancellationToken);
        }
        if (artifact.AccessClassification == "protected")
        {
            using var anonymous = await http.GetAsync(PublicUrl(artifact.Key), HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (anonymous.StatusCode != HttpStatusCode.Forbidden)
                throw new InvalidDataException("Protected artifact delivery did not enforce viewer authorization.");
            using var expired = await http.GetAsync(await AuthorizedUrlAsync(artifact, scope, DateTimeOffset.UtcNow.AddMinutes(-2)),
                HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (expired.StatusCode != HttpStatusCode.Forbidden)
                throw new InvalidDataException("Expired artifact authorization was not rejected.");
        }
    }

    public static async Task<byte[]> ReadBoundedAsync(Stream stream, long maximum, CancellationToken cancellationToken = default)
    {
        if (maximum is < 0 or > 32 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximum));
        using var output = new MemoryStream();
        byte[] buffer = new byte[81920];
        int count;
        while ((count = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (output.Length + count > maximum) throw new InvalidDataException("Artifact exceeded its declared size.");
            await output.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
        }
        return output.ToArray();
    }
}
