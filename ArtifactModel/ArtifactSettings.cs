using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model.AWS;
using System.Text.RegularExpressions;

namespace ScanPay.Artifact.Model;

public sealed class ArtifactSettings
{
    public string Environment { get; set; } = "";
    public string Bucket { get; set; } = "";
    public string Region { get; set; } = "";
    public string BaseUrl { get; set; } = "";
    public string DistributionId { get; set; } = "";
    public string SigningKeyId { get; set; } = "";
    public string SigningSecretArn { get; set; } = "";
    public string ImportQueueUrl { get; set; } = "";
    public int SignedUrlSeconds { get; set; } = 300;

    public static ArtifactSettings Load(ILambdaContext context)
    {
        string runway = AWSBaseClass.GetAlias(context);
        if (!Regex.IsMatch(runway, "^[a-z][a-z0-9-]{1,20}$"))
            throw new InvalidOperationException("An environment-qualified artifact invocation is required.");
        string? json = System.Environment.GetEnvironmentVariable("ARTIFACT_CONFIG_" + runway.ToUpperInvariant());
        var settings = JsonConvert.DeserializeObject<ArtifactSettings>(json ?? "{}");
        if (settings == null) throw new InvalidOperationException("Artifact delivery is not configured.");
        settings.Validate(runway);
        return settings;
    }

    public void Validate(string runway)
    {
        if (Environment != runway || string.IsNullOrWhiteSpace(Bucket) || string.IsNullOrWhiteSpace(Region) ||
            string.IsNullOrWhiteSpace(DistributionId) || string.IsNullOrWhiteSpace(SigningKeyId) ||
            string.IsNullOrWhiteSpace(SigningSecretArn) || SignedUrlSeconds is < 30 or > 900 ||
            !Uri.TryCreate(BaseUrl, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
            uri.UserInfo != "" || uri.AbsolutePath != "/" || uri.Query != "" || uri.Fragment != "" ||
            uri.Host.Contains(".s3.", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Artifact delivery configuration is incomplete or belongs to another environment.");
        BaseUrl = BaseUrl.TrimEnd('/');
    }
}

/// <summary>Created at a verified API or trusted job boundary, never deserialized from request ownership fields.</summary>
public sealed record ArtifactScope
{
    public string OwnerType { get; }
    public string OrganizationId { get; }
    public string Environment { get; }
    public string ActorId { get; }
    public string Partition => OwnerType == "platform" ? "platform" : "organizations/" + OrganizationId;
    public string MetadataPartition => $"artifact:{Environment}:{OwnerType}:{OrganizationId}";

    public ArtifactScope(string ownerType, string organizationId, string environment, string actorId)
    {
        if (ownerType is not ("platform" or "organization") || string.IsNullOrWhiteSpace(actorId) ||
            !Regex.IsMatch(environment ?? "", "^[a-z][a-z0-9-]{1,20}$") ||
            (ownerType == "platform" ? organizationId != "" : !Guid.TryParseExact(organizationId, "D", out _)))
            throw new ArgumentException("Verified artifact owner, environment and actor are required.");
        OwnerType = ownerType;
        OrganizationId = organizationId;
        Environment = environment;
        ActorId = actorId;
    }
}
