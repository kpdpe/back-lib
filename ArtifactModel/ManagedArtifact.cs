using ScanPay.DataModel.Model;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ScanPay.Artifact.Model;

/// <summary>Additional fields in the existing Document table; legacy document records remain unchanged.</summary>
public sealed class ManagedArtifact : DocumentDb
{
    public string OwnerType { get; set; } = "";
    public string OrganizationID { get; set; } = "";
    public string ArtifactID { get; set; } = "";
    public string VersionID { get; set; } = "";
    public string ResourceType { get; set; } = "";
    public string ResourceID { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long FileSize { get; set; }
    public string ContentHash { get; set; } = "";
    public string AccessClassification { get; set; } = "protected";
    public string ProcessingStatus { get; set; } = "PendingUpload";
    public string PublicationStatus { get; set; } = "draft";
    public string CreatedBy { get; set; } = "";
    public string FailureStage { get; set; } = "";
    public string PreviousArtifactID { get; set; } = "";
    public string SourceArtifactID { get; set; } = "";
    public string RetentionClass { get; set; } = "source";
    public List<string> Dependencies { get; set; } = new();
    public List<string> ReferencedBy { get; set; } = new();
    public bool PlatformShared { get; set; }
    public string DeliveryPath { get; set; } = "";
    public DateTime? DeliveryVerifiedAt { get; set; }

    public static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
    public static string StableId(ArtifactScope scope, string requestId, string part)
    {
        if (string.IsNullOrWhiteSpace(requestId) || requestId.Length > 200 || part.Length > 250)
            throw new ArgumentException("An import request identity is required.");
        return "artifact-" + Hash(Encoding.UTF8.GetBytes(scope.MetadataPartition + "\n" + requestId + "\n" + part));
    }

    public static string StorageFilename(string original)
    {
        if (string.IsNullOrWhiteSpace(original) || original.Length > 255 || original.Any(char.IsControl) ||
            original.Contains('/') || original.Contains('\\') || original.Contains('%') || original is "." or "..")
            throw new ArgumentException("Use a filename without folders, encoded paths or control characters.");
        string safe = Regex.Replace(original.Trim(), "[^a-zA-Z0-9._-]", "_");
        if (safe.StartsWith('.')) safe = "file" + safe;
        return safe;
    }

    public void RequireOwner(ArtifactScope scope, ArtifactSettings settings)
    {
        if (Type != "managed-artifact" || AccountID != scope.MetadataPartition || OwnerType != scope.OwnerType ||
            OrganizationID != scope.OrganizationId || Runway != scope.Environment || Bucket != settings.Bucket ||
            ArtifactID != DocumentID || !Regex.IsMatch(DocumentID, "^artifact-[a-f0-9]{64}$") ||
            !Regex.IsMatch(VersionID, "^[a-f0-9]{64}$") || AccessClassification is not ("protected" or "public") ||
            !Key.StartsWith(AccessClassification + "/" + scope.Partition + "/", StringComparison.Ordinal) ||
            Key.Split('/').Any(part => part is "" or "." or "..") || Key.Contains('%') || Key.Contains('\\') ||
            DeliveryPath != Key)
            throw new UnauthorizedAccessException("Artifact is not available in the authorized ownership scope.");
    }
}
