using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model;

public sealed record CapturedError(
    string OccurrenceId, string Fingerprint, DateTimeOffset TimestampUtc,
    ErrorContext Context, ErrorClassification Classification,
    string ExceptionType, IReadOnlyDictionary<string, string> SafeData);

public enum CaptureOutcome { Persisted, Failed, Unknown }
public sealed record CaptureResult(CaptureOutcome Outcome, string OccurrenceId, ErrorClassification Classification);

public interface IErrorStore
{
    // Must be idempotent by OccurrenceId, honor cancellation, and return only after durable
    // capture. AWS adapter supplies aggregate update and, if used, an atomic occurrence outbox.
    // A cancellation/timeout does not prove the remote write did not commit.
    Task PersistAsync(CapturedError error, CancellationToken cancellationToken);
}

public interface IFailureSignal
{
    // Minimal independent sink: do not call ErrorCapture or write the same alert table here.
    // Must be fast/nonblocking. Implementations must avoid raw exception or request content.
    void Report(string stage, string occurrenceId, string failureType);
}

public sealed class ErrorCapture
{
    private readonly ErrorClassifier _classifier;
    private readonly IErrorStore _store;
    private readonly IFailureSignal _fallback;
    private readonly HashSet<string> _safeDataKeys;
    private readonly bool _isolateBusinessAccounts;

    public ErrorCapture(ErrorClassifier classifier, IErrorStore store, IFailureSignal fallback,
        IEnumerable<string>? safeDataKeys = null, bool isolateBusinessAccounts = false)
    {
        _classifier = classifier;
        _store = store;
        _fallback = fallback;
        _safeDataKeys = new(safeDataKeys ?? Array.Empty<string>(), StringComparer.Ordinal);
        _isolateBusinessAccounts = isolateBusinessAccounts;
    }

    // Call only after a real operation failure. Original exception/response remains owned by
    // the handler. This method contains ordinary policy/enrichment/storage failures.
    public async Task<CaptureResult> CaptureAsync(Exception original, ErrorContext context,
        TimeSpan budget, Func<Dictionary<string, string>>? dataFactory = null,
        string? occurrenceId = null)
    {
        var id = string.IsNullOrWhiteSpace(occurrenceId) ? Guid.NewGuid().ToString("N") : occurrenceId;
        var classification = ErrorClassifier.Unknown;
        var started = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            try { classification = _classifier.Classify(original); }
            catch (Exception failure) { Signal("classification_failed", id, failure); }

            if (budget <= TimeSpan.Zero)
            {
                Signal("capture_budget_exhausted", id, new TimeoutException());
                return new(CaptureOutcome.Failed, id, classification);
            }

            // Synchronous delegates cannot safely be forcibly interrupted. Keep them cheap,
            // side-effect-free and nonblocking; external IO belongs outside dataFactory.
            var safeData = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                var data = dataFactory?.Invoke();
                if (data is not null)
                    foreach (var pair in data)
                        if (_safeDataKeys.Contains(pair.Key) && pair.Value is not null && safeData.Count < 16)
                            safeData[pair.Key] = pair.Value[..Math.Min(pair.Value.Length, 256)];
            }
            catch (Exception failure) { Signal("enrichment_failed", id, failure); }

            var remaining = budget - started.Elapsed;
            if (remaining <= TimeSpan.Zero)
            {
                Signal("capture_budget_exhausted", id, new TimeoutException());
                return new(CaptureOutcome.Failed, id, classification);
            }

            var record = new CapturedError(id, ErrorIdentity.Fingerprint(context, classification, _isolateBusinessAccounts),
                DateTimeOffset.UtcNow, context, classification,
                original.GetType().FullName ?? original.GetType().Name, safeData);
            using var timeout = new CancellationTokenSource(remaining);
            try
            {
                // Independent of a canceled request token, bounded by Lambda remaining time.
                // WaitAsync bounds the wait even if a defective adapter ignores cancellation.
                await _store.PersistAsync(record, timeout.Token).WaitAsync(timeout.Token).ConfigureAwait(false);
                return new(CaptureOutcome.Persisted, id, classification);
            }
            catch (OperationCanceledException failure)
            {
                Signal("persistence_outcome_unknown", id, failure);
                return new(CaptureOutcome.Unknown, id, classification);
            }
            catch (Exception failure)
            {
                // A network exception can occur after the server commits. Report unknown
                // conservatively; adapter retries must reuse the exact same occurrence ID.
                Signal("persistence_outcome_unknown", id, failure);
                return new(CaptureOutcome.Unknown, id, classification);
            }
        }
        catch (Exception failure)
        {
            Signal("capture_failed", id, failure);
            return new(CaptureOutcome.Failed, id, classification);
        }
    }

    private void Signal(string stage, string id, Exception failure)
    {
        try { _fallback.Report(stage, id, failure.GetType().Name); }
        catch { /* Never replace the original application failure with fallback failure. */ }
    }
}
