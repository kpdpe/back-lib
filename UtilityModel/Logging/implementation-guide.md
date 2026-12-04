# Centralized error capture and attached action listeners

This is the implementation guide for the supplied C# handler and models. It extends the table/stream design in critical-operational-alerts-design.md. The .NET 8 reference library implements classification, protected capture, stable grouping, and aggregate-change interpretation. AWS persistence, stream publication, listener state, and notification adapters remain to be connected to the actual application. The code does not deploy anything or send notifications.

## Separate four responsibilities

1. **Capture:** record an operation failure once, independent of whether anyone should be paged.
2. **Classify:** assign a stable error code, category, severity, and recovery hints.
3. **Publish:** publish a durable observation from committed storage to the bus.
4. **Act:** independently configured listeners notify, create incidents/tickets, update dashboards, or execute an approved recovery workflow.

Keep ProxyExecApiAsync responsible for normalization, executing the operation, capture, and the existing response/rethrow semantics. Do not put paging or remediation in its catch blocks. Do not let a `shouldLogCritical == false` decision mean that all evidence of the failure disappears.

## Classification policy

These are recommended defaults to review with operations before enabling production actions. Unknown errors are ERROR/triage by default; this changes the current handler's implicit “all exceptions are critical” policy and must not silently downgrade existing paging during migration.

| Category | Examples | Default severity | Suggested action |
| --- | --- | --- | --- |
| validation | Known invalid input or missing required field | info | Capture/metrics; no page |
| business_rule | Expected duplicate or rejected state transition | warning | Capture; ticket only if policy requires |
| authentication / authorization | Expected access rejection | warning | Restricted security metrics; no per-request page |
| dependency | Failed remote operation or exhausted transient retries | error | Triage; page when service impact is established |
| timeout | Dependency deadline exceeded | error | Triage; threshold policy may page |
| configuration | Missing required runtime setting or permission | critical | Page owning operations team |
| data_integrity | Invariant violation, inconsistent persisted state | critical | Page; block unsafe automated replay |
| unexpected | Unmapped exception or unexpected cancellation | error | Triage; promote according to impact/frequency |

Use known domain codes from ResponseStatusException, not message text or HTTP status alone. An authorization exception could be expected caller behavior or a broken service role; these need different classifications. Only classify cancellation as expected when you know its source. `retryable` means technically eligible for consideration, not permission for an attached listener to rerun a business action.

Classification precedence is an explicit IClassifiedError, then a service-owned mapping, then conservative fallback. Registry entries own the stable error code and sanitized message. Severity captures known impact; a listener independently chooses page/ticket/channel action based on environment, service policy, recurrence and ownership. Prefer explicit overrides tied to error codes, with an owner and review date, over arbitrary predicates.

## Event and database changes

Preserve every existing snake_case field and `critical_error` for the current critical-event path. Add typed fields using Newtonsoft JsonProperty attributes in the application:

| JSON field | Purpose |
| --- | --- |
| schema_version | Version of the event contract |
| event_id | Stable delivery identity; stream ARN + stream event ID for aggregate changes |
| aggregate_generation_id | Stored UUID for one row lifetime; different after TTL/recreation |
| error_code | Stable domain/operational code |
| category | Lowercase classification category |
| severity | info, warning, error, critical |
| suggested_action | none, triage, page; advisory only |
| retryable | Recovery eligibility hint; default false |
| policy_version | Classification policy used |
| occurrence_count / occurrence_delta | Absolute aggregate count and change |
| first_seen_utc / last_seen_utc | Aggregate observation times |

Add the corresponding typed fields to persistence. Store classification on the aggregate or immutable occurrence, not only in Data. Store incident/notification lifecycle in a separate table. Keep large/raw diagnostics in restricted storage and off general notification channels. Allowlisted Data values still need service-level review: a safe key alone cannot sanitize a secret value.

The reference library deliberately uses internal records without wire serialization. Map them to your Newtonsoft DTOs in one adapter. Do not expose default C# enum names on the wire; explicitly map e.g. DataIntegrity to data_integrity and BusinessRule to business_rule.

To capture noncritical errors, introduce `operational_error` with the same base contract for noncritical classifications. Keep `critical_error` for critical classifications; emit one canonical event type per observation. Existing critical consumers remain subscribed to critical_error; triage/analytics consumers can subscribe to both. Prefer a neutrally named OperationalError aggregate table for the expanded scope, with a staged migration. Do not relabel noncritical failures as critical merely to fit the old class/table name. Until that storage path exists, retain noncritical structured logs and metrics and explicitly document the temporary capture gap.

## Integrating ProxyExecApiAsync

Replace eligibility-as-capture with classification plus an independently evaluated alert policy. During migration, keep current shouldLogCritical behavior as an explicit compatibility override for the legacy critical route, compare it with proposed classification in shadow mode, and remove it only after policies are approved. Do not invoke the old logger and new store independently for the same occurrence.

Integration outline (application-specific APIs are intentionally not invented):

```csharp
// Initialize fallback context first; update resolved metadata inside the try.
try
{
    // Move fallible normalization and Logger.Enter here.
    // Preserve existing SystemPing behavior and successful response mapping.
    // ... await action(normalizedRequest) ...
}
catch (ResponseStatusException ex)
{
    // Guard auxiliary logs so they cannot prevent capture.
    await errorCapture.CaptureAsync(
        ex, errorContext,
        budget: context.RemainingTime - TimeSpan.FromMilliseconds(250),
        dataFactory: dataFactory);

    // Preserve existing proxy status mapping / nonproxy exception conversion.
}
catch (Exception ex)
{
    await errorCapture.CaptureAsync(
        ex, errorContext,
        budget: context.RemainingTime - TimeSpan.FromMilliseconds(250),
        dataFactory: dataFactory);

    if (!proxyMode) throw; // Preserve original stack.
    // Preserve the existing sanitized API error response.
}
```

Cap the capture budget further to a configured value (for example 500 ms) appropriate to the service latency budget; the 250 ms reserve is illustrative, not a guarantee. Response translation/logging can also throw: keep auxiliary logging guarded and ensure error response mapping has a minimal fallback. Do not call the existing dataFactory outside the capture guard. Domain mapping, factories, and fallback sinks must be fast, nonblocking, and side-effect-free where applicable; synchronous delegates cannot be forcibly bounded by a cancellation token.

ErrorCapture guards classification and enrichment, keeps only allowlisted/bounded data, awaits durable capture with a separate time budget, and contains ordinary storage/fallback exceptions. It returns Unknown for ambiguous persistence failure so no one assumes a timed-out write definitely failed. A defective adapter can continue after the wait times out; use cancellation-aware SDK calls and stable idempotency keys. This does not protect against runtime termination or out-of-memory failure.

The occurrence ID is generated once for a capture attempt and reused by storage retries. Callers that retry the capture call must pass the same ID. Application execution retries are new observations unless a deliberately chosen source-event/attempt identity establishes otherwise. Do not use request ID alone if an invocation can capture several errors.

## Durable persistence and publication

Minimum rollout: keep CriticalErrorDb aggregation, enable NEW_AND_OLD_IMAGES, and use AggregateChanges.Read in the publisher adapter. Publish INSERT and Count-increasing MODIFY only; metadata updates/deletions do not page. The adapter supplies durable generation IDs and validates EventType/routing. This is an aggregate observation feed, not a complete occurrence audit. Classification changes without a count increase require an explicit policy-update event if they must cause actions.

For stronger capture guarantees, implement IErrorStore with a DynamoDB transaction that conditionally inserts an immutable occurrence/outbox item and updates its aggregate. The occurrence's condition prevents a retried capture incrementing Count twice. A duplicate-condition result is success only after confirming the same occurrence and content were already committed; other transaction failures remain failures. Preserve the same transaction request token and payload across ambiguous SDK retries. DynamoDB request-token idempotency lasts 10 minutes, so retained occurrence identity is needed for longer application replay windows [1].

Use a stored UUID for aggregate lifetime, atomic count increments, and optimistic concurrency for monotonic LastSeenUtc/representative sample updates. Concurrent inserts must converge on one generation: on a conditional conflict, re-read and rebuild the transaction while preserving the occurrence ID. Retention of occurrence receipts must cover the supported retry horizon. Deploying an outbox switches the canonical publisher to occurrence INSERTs; stop aggregate publication to avoid two feeds. Do not mix occurrence events and aggregate snapshots under unspecified count semantics.

The publisher checks individual PutEvents entries and retries only failures with unchanged identities. Verify the configured bus exists and run an end-to-end canary: publishing to a nonexistent bus can return success while dropping the event [2]. Retain and reconcile source rows/outbox entries because streams expire after 24 hours. Recover from a failed publication destination using retained payloads, not only expired stream references.

## Attached listeners and actions

Attach each independent listener through its own bus rule, SQS queue, DLQ, and IAM identity. Sharing one queue between unrelated listeners load-balances events rather than broadcasting them.

| Listener | Subscription | Action |
| --- | --- | --- |
| operations | Production critical/error classifications | Open/update incident; notify owner; page under policy |
| triage | Unexpected or recurring error classifications | Create/update ticket with diagnostic references |
| security | Security-related classifications | Restricted security workflow and rate-based detection |
| analytics | All captured classifications | Metrics, trends, dashboards |
| recovery | Explicit allowlisted error codes only | Approved idempotent workflow with scoped credentials |

Illustrative production paging rule, with actual source/environment to be substituted:

```json
{
  "source": ["platform.centralized_logging"],
  "detail-type": ["critical_error"],
  "detail": {
    "event_type": ["critical_error"],
    "environment": ["production"],
    "severity": ["critical"]
  }
}
```

Ship this only after severity exists on all matched producers, or retain a temporary legacy rule. Route unknown schema versions and invalid messages to visible quarantine; do not silently filter them out everywhere. Subscribe the operations policy listener to error observations as well if it evaluates frequency thresholds. The paging rule above alone cannot detect those thresholds.

Every listener must atomically record its own receipt and pending action before acknowledging SQS. Deduplication keys include listener ID + event ID; incident grouping uses source identity + aggregate generation + CriticalErrorID. Persist a notification/action outbox with the incident state transition, then deliver using a stable provider idempotency key and save the receipt. A recovery worker retries abandoned pending actions. Partial-batch responses prevent successful messages being needlessly replayed.

For aggregate observations, store the highest received Count rather than summing absolute counts; never regress on reordered messages. Count differences over time provide approximate frequency only. Exact time-window rates require occurrence timestamps/records or metrics. Policy changes must preserve action escalation: a high-water mark alone is insufficient to discard a newly observed more severe event. Keep severity/impact evidence for the active incident; adjudicate stale evidence against the resolution boundary explicitly.

Proposed response policy: immediate page for critical production errors, triage for ordinary errors, 15-minute repeat summaries when counts rise, and escalation after 5 minutes without acknowledgment. Configure per service. Resolve explicitly using an authoritative occurrence/count boundary; late events before that boundary must not reopen the incident. New occurrences after it can. Do not infer recovery from quiet logs or TTL deletion. Scheduled processing handles escalation even without another error.

Recovery listeners must not run arbitrary commands, follow arbitrary URLs, or infer a replay request from error messages/Data. Route by trusted error-code registry to approved workflows. Require business-operation idempotency, retry limits, stop conditions, and outcome events. Unknown ownership routes to a central operations fallback.

## Verification and rollout

Run the dependency-free reference checks:

```powershell
dotnet run --project OperationalErrors.Checks/OperationalErrors.Checks.csproj
```

They cover classification fallback, expected validation, cancellation ambiguity, stable grouping, dataFactory failure, storage/fallback failure containment, bounded waits, repeated errors, invalid aggregate transitions, and reordering/deduplication count behavior. They do not verify AWS adapters or notification delivery.

Required integration tests before paging: concurrent identical captures increment once; concurrent distinct captures do not lose counts; ambiguous writes retry safely; stream/bus partial failures recover; missing bus is detected by canary; two listeners each receive the event; one listener's provider outage does not block the other; pending notifications recover after a crash; TTL/recreation and resolved incidents handle delayed events correctly; proxy-mode API errors generate events; independent alarms detect timeouts and failed capture.

Roll out classifier in shadow mode, harden shared handler, verify atomic persistence, then enable publisher and listeners in a test destination. Compare event counts/legacy classifications before switching production actions. Keep the independent CloudWatch/SNS fallback for capture failures, Lambda termination, queue delays, and alert-pipeline failures; do not route those failures recursively through the same capture path.

Remaining application inputs: Logger.LogCriticalAsync implementation, ResponseStatus domain codes and ShouldLogCriticalDefault, current bus envelope, environment values, and selected operations/incident provider. These are integration dependencies, not implemented adapters in this reference library.

## Sources

1. [DynamoDB transaction idempotency](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/transaction-apis.html)
2. [EventBridge PutEvents behavior](https://docs.aws.amazon.com/eventbridge/latest/userguide/eb-putevents.html)
