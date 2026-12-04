# Critical operational alerts — existing centralized logging contract

Implementation companion: [implementation-guide.md](implementation-guide.md) defines the expanded classification policy, handler integration, listener isolation, and reference library. Its staged classification/capture policy supersedes the earlier critical-only eligibility assumption; the aggregate stream guidance below still applies to the minimum rollout.

Status: Design based on supplied ProxyExecApiAsync, CentralizeLoggingEvent, CriticalErrorEvent, CriticalErrorDb, and LogCriticalAsync wrapper. The underlying Logger.LogCriticalAsync persistence/publishing implementation is still unknown. EventBridge is assumed to be the bus. No infrastructure deployed.

## Recommended flow

```mermaid
flowchart LR
  A[ProxyExecApiAsync] --> B[Logger.LogCriticalAsync]
  B --> C[(CriticalError table)]
  C --> D[DynamoDB Streams: old and new images]
  D --> E[CriticalErrorPublisher Lambda]
  E --> F[Event bus: critical_error]
  F --> G[SQS operational alerts]
  G --> H[OperationalAlertsListener]
  H --> I[(Incident state and pending deliveries)]
  H --> J[Internal operations notification provider]
```

Use the persisted table change as the event source. Before implementing a new publisher, inspect Logger.LogCriticalAsync: the provided event classes do not prove that it publishes already. If a reliable existing publication route exists, reuse it and align the metadata below. Do not run two independent publishers unintentionally. A direct table write followed by a bus publish is not atomic; use the stream or a transactional outbox to recover the publication gap.

CriticalErrorDb appears to aggregate occurrences under ERR#{ErrorHash}. Consequently INSERT-only handling and deduplication by CriticalErrorID alone would miss repeat errors. These replace the previous design assumptions.

## Publisher rules

Enable NEW_AND_OLD_IMAGES. A small stream-triggered Lambda is recommended because it can compare counts, validate the row, and map PocoDynamo values to the established JSON contract explicitly. DynamoDB Streams includes item changes and retains them for 24 hours [1].

| Change | Action |
| --- | --- |
| INSERT with EventType=critical_error and Count > 0 | Publish an initial aggregate observation; occurrence delta = new Count. |
| MODIFY with the same aggregate generation and new Count > old Count | Publish a recurrence; occurrence delta = new Count - old Count. |
| MODIFY with unchanged Count | Ignore metadata-only changes, including expiry refresh. |
| MODIFY with decreasing Count or changed generation | Quarantine/flag an invariant violation until reset behavior is explicitly defined. |
| REMOVE, including TTL expiry | Ignore; deleting an error is not evidence of recovery. |

Validate count presence, positive values, identities, and routing fields. Missing/invalid old images must not be guessed into a new occurrence. Do not require LastSeenUtc to strictly increase: concurrent writes or timestamp precision may give equal timestamps. Use the atomic counter to identify recurrence.

Required persistence invariants to verify in Logger.LogCriticalAsync:

- Count increments atomically for each recorded occurrence, rather than a read/modify/write overwrite.
- FirstSeenUtc is set once for a row lifetime; LastSeenUtc never regresses. Prefer conditional/versioned updates where needed.
- ErrorHash includes intended environment/service/operation/exception boundaries and excludes volatile request IDs. Decide whether AccountID belongs in the grouping boundary; it may be a business account, not an AWS account.
- Stored AwsRequestID, CorrelationID, ExceptionMessage, and Data have a defined first/latest representative-sample meaning. An aggregate row is not an immutable history of every request.

Start from TRIM_HORIZON, use an activation cutoff/shadow mode for old available records, and configure partial batch failure reporting, bounded retries, batch bisection, a failure destination, and iterator-age alarms. Inspect PutEvents per-entry outcomes and retry failed records with the same source identity. Stream consumption is at least once [2]. Never silently return success after a failed publication.

## Preserve the existing event contract

Keep event_type = critical_error and the existing snake_case properties. Proposed EventBridge Source is platform.centralized_logging and DetailType is critical_error; use the actual system source if already defined.

Add optional, typed metadata to CriticalErrorEvent (or the existing bus envelope if it already supports it):

```csharp
[JsonProperty("event_id")]
public string EventID { get; set; } = "";

[JsonProperty("aggregate_generation_id")]
public string AggregateGenerationID { get; set; } = "";

[JsonProperty("first_seen_utc")]
public DateTime FirstSeenUtc { get; set; }

[JsonProperty("last_seen_utc")]
public DateTime LastSeenUtc { get; set; }

[JsonProperty("occurrence_count")]
public long OccurrenceCount { get; set; }

[JsonProperty("occurrence_delta")]
public long OccurrenceDelta { get; set; }

[JsonProperty("schema_version")]
public string SchemaVersion { get; set; } = "1";
```

These are proposed additions, not properties already present in the supplied model.

Mapping:

- critical_error_id = CriticalErrorID; identifies the aggregated error, not one delivery.
- event_id = a deterministic identity derived from source stream ARN + stream eventID; preserve during retries/replays. Do not use EventBridge's newly assigned ID.
- aggregate_generation_id = source table identity + CriticalErrorID + immutable FirstSeenUtc for a compatibility rollout. Prefer adding a stored UUID generation field, initialized only on insertion, for a strict lifetime identity. Validate FirstSeenUtc immutability before relying on the fallback.
- timestamp and last_seen_utc = LastSeenUtc; first_seen_utc = FirstSeenUtc.
- occurrence_count = new Count; occurrence_delta = the count increase described above.
- Remaining fields map from corresponding CriticalErrorDb properties to the supplied snake_case names. Deserialize DynamoDB values using the actual PocoDynamo storage representation; JsonProperty attributes do not establish database attribute encoding.
- Keep account_id as the application's account identifier until its meaning is confirmed. Trusted AWS account/region come from the source/envelope.

Use Newtonsoft.Json or explicitly compatible serialization: System.Text.Json does not automatically honor Newtonsoft JsonProperty names. Do not broadcast arbitrary Data, raw stack traces, or unsanitized exception messages to notification channels. Keep restricted diagnostics in the source record and emit safe summaries/references; preserve the event's required compatibility for other consumers.

An illustrative bus rule (replace production with the exact environment value):

```json
{
  "source": ["platform.centralized_logging"],
  "detail-type": ["critical_error"],
  "detail": {
    "event_type": ["critical_error"],
    "environment": ["production"]
  }
}
```

Target SQS, with an EventBridge delivery DLQ and separate listener processing DLQ. Keep nonproduction routing separate. Cover each source account/region explicitly; for global tables select a publication region or use a cross-region occurrence identity to avoid replicated notifications.

## Listener and incident state

Use an OperationalAlertState table separate from CriticalErrorDb. Key state by source table identity, aggregate generation, and CriticalErrorID. Maintain an incident generation, status, highest observed occurrence count, resolved count boundary, first/last observed times, last-notified count/time, escalation time, owner, and provider incident ID. Retain processed event IDs and durable pending delivery items for the supported replay window.

1. Validate, resolve service ownership, and route unknown services to the central operations fallback.
2. In a conditional/transactional state update, record event deduplication, advance the count high-water mark, and create pending notification work when policy requires it. Retry transaction conflicts. Duplicate events must not repeat side effects; they must still allow pending delivery recovery.
3. Expect reordering after the bus/standard queue. Store max(previous count, received count), not a sum of absolute counts. Do not add deltas on top of this high-water mark. Ignore stale observations for paging while retaining any needed audit data. Report this as the persisted aggregate count, not proof that every per-occurrence event was received.
4. Open and notify immediately on the first eligible observation. Coalesce subsequent count increases. Proposed default: send a repeat summary every 15 minutes while new occurrences accumulate; escalate after 5 minutes without acknowledgment. A scheduled worker performs due actions even without further events.
5. Acknowledgment stops acknowledgment escalation. Resolve explicitly, with a count boundary read from the authoritative aggregate and guarded against concurrent state changes. A subsequently observed count above that boundary reopens a new incident generation; a delayed older count must not reopen it. A recreated table row has a new aggregate generation and is eligible for a new incident even if its Count resets to 1.
6. Deliver pending notifications with stable provider idempotency keys and persist receipts. A lease/recovery worker retries abandoned pending deliveries. Without provider idempotency, a crash after sending can duplicate a notification; delivery is not exactly once.

An incident notification includes environment, service/lambda/operation, sanitized exception summary/type, aggregate count and first/last seen, representative correlation/request IDs clearly labeled as samples, critical-error record link, runbook, owning team, and acknowledge action. Build log links only from known log metadata; the supplied model lacks log group/stream fields. Resolve runbooks and ownership from a trusted registry.

## Concrete handler finding

The supplied wrapper evaluates dataFactory?.Invoke() before entering Logger.LogCriticalAsync. If dataFactory throws, the underlying logger is never called and the critical row is never written. This is now confirmed from the code, rather than an unknown about the logger.

Guard data enrichment separately, fall back to an empty/minimal dictionary, and continue persisting the original exception. Emit enrichment/persistence failures through an independent, guarded fallback logger/metric. Also guard shouldLogCritical evaluation and awaited persistence so secondary failures do not replace the original API response or rethrow behavior. Bound logging attempts by remaining execution time. The actual persistence method still needs inspection for internal exception handling.

NormalizeRequest, correlation/service resolution, and Logger.Enter remain outside the handler's try block; move fallible preprocessing inside if those failures are intended to be captured. Timeouts, termination, initialization failures, and failed table writes still require independent alarms. Proxy mode can return an API error while the Lambda invocation itself succeeds, so Lambda Errors alone cannot replace this alert path.

## Recovery, rollout, and acceptance

Monitor stream lag/publisher errors, event delivery failures, failure queues, queue age, notification errors, and pending-delivery age using an independent SNS operations route. Avoid writing alert-pipeline failures back into the same paging loop. Apply least-privilege IAM, redaction, encryption, and retention appropriate to the error data.

Reconcile retained table rows against each generation's processed high-water mark after a prolonged outage. Aggregates can recover current counts and representative samples, not lost historical per-occurrence context. Source TTL can make recovery impossible; retain rows long enough or use immutable occurrence/outbox storage where complete audit/replay is required. A synthetic reconciliation observation needs a stable generation/count identity and a defined backfill paging policy. LastSeenUtcSort/ServiceKey fields alone do not prove a queryable index exists; provision the index or use a controlled scan.

Acceptance cases: initial insert pages once; Count 1 to 2 updates the incident; replay does not double-count; metadata-only updates and TTL deletes do not page; count 3 arriving before count 2 never regresses state; delayed events do not reopen resolved incidents; genuinely new counts do reopen; TTL deletion/reinsertion creates a new generation; concurrent updates preserve counts; dataFactory failure still attempts minimal persistence; a provider outage recovers pending notifications; alerts route correctly for proxy API failures and nonproduction.

Next implementation inputs: underlying Logger.LogCriticalAsync (including hash generation and DynamoDB update expression), actual bus publish/envelope conventions, exact environment values, and the internal notification/incident provider. The DTOs and wrapper are enough to establish this design, but not to claim a deployable integration has been verified.

## References

1. [DynamoDB Streams change capture and retention](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/Streams.html)
2. [Lambda with DynamoDB Streams and duplicate delivery](https://docs.aws.amazon.com/lambda/latest/dg/with-ddb.html)
