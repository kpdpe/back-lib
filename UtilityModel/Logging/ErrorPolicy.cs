using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ScanPay.Utility.Model;

public enum ErrorCategory { Validation, BusinessRule, Authentication, Authorization, Dependency, Timeout, Configuration, DataIntegrity, Unexpected }
public enum ErrorSeverity { Info, Warning, Error, Critical }
public enum SuggestedAction { None, Triage, Page }

// Codes and safe messages are developer-owned constants, never arbitrary exception text.
public sealed record ErrorClassification(
    string Code,
    ErrorCategory Category,
    ErrorSeverity Severity,
    SuggestedAction SuggestedAction,
    bool Retryable,
    string SafeMessage,
    string PolicyVersion = "1");

public interface IClassifiedError
{
    ErrorClassification Classification { get; }
}

public sealed class ErrorClassifier
{
    private readonly Func<Exception, ErrorClassification?>? _applicationMapping;

    // Map ResponseStatusException using known domain/status codes here, not message parsing.
    public ErrorClassifier(Func<Exception, ErrorClassification?>? applicationMapping = null)
        => _applicationMapping = applicationMapping;

    public ErrorClassification Classify(Exception exception)
    {
        if (exception is IClassifiedError known) return Validate(known.Classification);
        var mapped = _applicationMapping?.Invoke(exception);
        if (mapped is not null) return Validate(mapped);
        // OperationCanceledException is intentionally not assumed to be a caller cancellation.
        return exception is TimeoutException
            ? new("DEPENDENCY_TIMEOUT", ErrorCategory.Timeout, ErrorSeverity.Error,
                SuggestedAction.Triage, true, "An operation timed out.")
            : Unknown;
    }

    public static ErrorClassification Unknown => new("UNEXPECTED_ERROR", ErrorCategory.Unexpected,
        ErrorSeverity.Error, SuggestedAction.Triage, false, "An unexpected operation failure occurred.");

    private static ErrorClassification Validate(ErrorClassification value)
    {
        if (string.IsNullOrWhiteSpace(value.Code) || string.IsNullOrWhiteSpace(value.SafeMessage)
            || string.IsNullOrWhiteSpace(value.PolicyVersion)
            || !Enum.IsDefined(value.Category) || !Enum.IsDefined(value.Severity)
            || !Enum.IsDefined(value.SuggestedAction))
            throw new ArgumentException("Invalid error classification.");
        return value;
    }
}

public sealed record ErrorContext(
    string Environment, string ServiceName, string LambdaName, string Operation,
    string AwsRequestId, string CorrelationId, string AccountId);

public static class ErrorIdentity
{
    // JSON array encoding avoids ambiguous concatenation. Version the grouping policy.
    // Tenant grouping must be an explicit, documented choice by the deploying service.
    public static string Fingerprint(ErrorContext context, ErrorClassification classification,
        bool isolateBusinessAccounts = false)
    {
        var parts = new[] { "group-v1", context.Environment, context.ServiceName,
            context.LambdaName, context.Operation, classification.Code,
            isolateBusinessAccounts ? context.AccountId : "" };
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(parts))));
    }
}
