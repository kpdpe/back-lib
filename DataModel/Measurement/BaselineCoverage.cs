using Amazon.DynamoDBv2.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.DataModel.Model;

public static class BaselineCoverage
{
    // Aggregate-only diagnostic. Never export the bearer receipt or event/session IDs.
    public static object Evaluate(IEnumerable<Dictionary<string, AttributeValue>> input, string runway, string organization,
        string campaign, DateTimeOffset? start = null, DateTimeOffset? end = null)
    {
        var rows = input.ToList();
        string Text(Dictionary<string, AttributeValue> row, string key) => row.TryGetValue(key, out var value) ? value.S ?? value.N ?? "" : "";
        bool InWindow(Dictionary<string, AttributeValue> row) => long.TryParse(Text(row, "CreatedAt"), out var time) &&
            time >= (start?.ToUnixTimeSeconds() ?? long.MinValue) && time < (end?.ToUnixTimeSeconds() ?? long.MaxValue);
        if (rows.Any(row => Text(row, "Runway") != runway || Text(row, "OrganizationID") != organization || Text(row, "CampaignID") != campaign))
            throw new InvalidOperationException("Baseline coverage scope mismatch.");
        var scoped = rows.Where(InWindow).ToList();
        var assignments = scoped.Where(row => Text(row, "Kind") == "baseline_assignment" && Text(row, "SchemaVersion") == "2")
            .Where(row => Text(row, "AssignmentID") != "").ToList();
        var ids = assignments.Select(row => Text(row, "AssignmentID")).ToHashSet();
        var events = scoped.Where(row => Text(row, "Kind") == "baseline_event" && Text(row, "SchemaVersion") == "2").ToList();
        var assignedEvents = events.Where(row => ids.Contains(Text(row, "AssignmentID"))).ToList();
        int gaps = 0, conflicts = 0;
        foreach (var stream in assignedEvents.GroupBy(row => (Text(row, "AssignmentID"), Text(row, "PageID"))))
        {
            var sequences = stream.Select(row => int.TryParse(Text(row, "Sequence"), out var value) && value is >= 1 and <= 128 ? value : 0).ToArray();
            if (sequences.Contains(0) || sequences.Distinct().Count() != sequences.Length ||
                stream.Select(row => Text(row, "EventID")).Distinct().Count() != sequences.Length) conflicts++;
            var valid = sequences.Where(value => value > 0).Distinct().ToArray();
            if (valid.Length > 0 && valid.Max() != valid.Length) gaps++;
        }
        int exposed = assignedEvents.Where(row => Text(row, "EventKind") == "baseline_exposed")
            .Select(row => Text(row, "AssignmentID")).Distinct().Count();
        var attempts = assignedEvents.Where(row => Text(row, "EventKind") == "checkout_started" && Text(row, "AttemptID") != "")
            .Select(row => (Text(row, "AssignmentID"), Text(row, "AttemptID"))).Distinct().Count();
        var linked = scoped.Where(row => Text(row, "Kind") == "payment").Select(row => Text(row, "SessionID")).ToHashSet();
        return new
        {
            mode = "baseline_coverage_only", schema_version = 2,
            registered_sessions = scoped.Where(row => Text(row, "Kind") == "session").Select(row => Text(row, "SessionID")).Distinct().Count(),
            baseline_assignments = ids.Count, client_observed_exposed_assignments = exposed,
            assignments_without_observed_exposure = ids.Count - exposed,
            client_reported_checkout_units = attempts,
            assignments_with_payment_link = assignments.Where(row => linked.Contains(Text(row, "SessionID"))).Select(row => Text(row, "AssignmentID")).Distinct().Count(),
            events_without_in_window_assignment = events.Count - assignedEvents.Count,
            streams_with_sequence_gaps = gaps, streams_with_conflicting_identity = conflicts,
            invalid_timestamp_rows = rows.Count(row => !long.TryParse(Text(row, "CreatedAt"), out _)),
            financial_outcome_coverage_verified = false, exposure_population_complete = false,
            presentation_fingerprint_verified_by_browser = false, training_ready = false, optimization_enabled = false,
            limitations = new[] {
                "Registration is not exposure. Exposure is client-observed visibility, not a verified unique person or complete visitor population.",
                "Sequence gaps reveal loss, but a gap-free stream does not prove no missing tail events or complete payment coverage.",
                "Missing exposure, links or receipts are unresolved; no abandonment, zero revenue, conversion or uplift is inferred.",
                "Counts are window-limited. Canonical checkout units are browser-session units, not verified provider attempts.",
                "Server settings fingerprints identify the assigned baseline; cached browser presentation matching is not certified."
            }
        };
    }
}
