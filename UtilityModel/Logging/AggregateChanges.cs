using System;

namespace ScanPay.Utility.Model;

public enum ChangeKind { Insert, Modify, Remove }
public sealed record AggregateSnapshot(string CriticalErrorId, string GenerationId, long Count);
public sealed record AggregateObservation(string EventId, string CriticalErrorId, string GenerationId,
    long OccurrenceCount, long OccurrenceDelta);

public static class AggregateChanges
{
    // AWS adapter constructs these from NEW_AND_OLD_IMAGES. Do not silently discard errors;
    // malformed/invariant-breaking records must retry or be visibly quarantined.
    public static AggregateObservation? Read(ChangeKind kind, string sourceStreamArn, string streamEventId,
        AggregateSnapshot? oldImage, AggregateSnapshot? newImage)
    {
        if (kind == ChangeKind.Remove) return null;
        if (string.IsNullOrWhiteSpace(sourceStreamArn) || string.IsNullOrWhiteSpace(streamEventId))
            throw new ArgumentException("Source identity is required.");
        if (newImage is null || newImage.Count <= 0 || string.IsNullOrWhiteSpace(newImage.CriticalErrorId)
            || string.IsNullOrWhiteSpace(newImage.GenerationId))
            throw new ArgumentException("Invalid aggregate image.");
        long delta;
        if (kind == ChangeKind.Insert) delta = newImage.Count;
        else if (kind == ChangeKind.Modify)
        {
            if (oldImage is null || oldImage.Count <= 0 || oldImage.CriticalErrorId != newImage.CriticalErrorId
                || oldImage.GenerationId != newImage.GenerationId || newImage.Count < oldImage.Count)
                throw new ArgumentException("Aggregate invariant violated.");
            delta = newImage.Count - oldImage.Count;
        }
        else throw new ArgumentOutOfRangeException(nameof(kind));
        if (delta == 0) return null;
        // Use explicit tuple encoding so separators in ARNs/IDs cannot collide.
        var eventId = System.Text.Json.JsonSerializer.Serialize(new[] { sourceStreamArn, streamEventId });
        return new(eventId, newImage.CriticalErrorId, newImage.GenerationId, newImage.Count, delta);
    }

    // Persist via optimistic concurrency/transaction with receipt and pending delivery.
    // This is an aggregate count, not an incident-generation or per-event count.
    public static long AdvanceCount(long current, AggregateObservation observation)
        => Math.Max(current, observation.OccurrenceCount);
}
