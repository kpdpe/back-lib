# Operational error notifications — user guide

Prepared September 28, 2026 from the current PlatformLibrary and UtilityAPIOperationalErrorListeners source. The deployed stack was enabled and its manual end-to-end test delivered email. This does not prove every application Lambda has been rebuilt with the latest shared library.

## 1. How an application error becomes an email

```text
Application Lambda calls ProxyExecApiAsync
  -> an exception escapes the application action
  -> the handler decides whether to log it as critical
  -> Logger.LogCriticalAsync publishes critical_error to EventBridge
       -> existing error-ingestion listener writes the error tables
       -> classification listener publishes error_classified
            -> operations listener creates/updates an incident
                 -> SNS sends email to support@gogiveanywhere.com
```

The error-table write and classification are separate subscribers to the bus. In the implemented system, a new table row does not trigger notification. Editing or manually inserting a CriticalError row will not generate an email.

Current deployment configuration established in this session:

| Setting | Value |
| --- | --- |
| Region | us-east-1 |
| Stack | giveanywhere-operational-error-listeners-prod |
| Incoming bus | centralize-logging-bus |
| Incoming source | giveanywhere.platform |
| Incoming type | critical_error |
| Classified source | giveanywhere.platform.error-classification |
| Classified type | error_classified |
| Operations environment | gany_prod — exact match |
| Recipient | support@gogiveanywhere.com |
| RuleState | ENABLED |

Both SNS email subscriptions were verified confirmed. One topic delivers operational incidents; the other delivers CloudWatch alarms about failures in the notification pipeline.

## 2. What triggers capture

For the shared ProxyExecApiAsync handler:

- An ordinary exception escaping action(normalizedRequest) is eligible for critical capture by default.
- ResponseStatusException is eligible except for BAD_REQUEST, UNAUTHORIZED, FORBIDDEN, NOT_FOUND, CONFLICT, and TOO_MANY_REQUESTS by default.
- The optional shouldLogCritical callback overrides that eligibility. Returning false suppresses publication; returning true permits publication. If it throws, the guarded handler uses its default eligibility decision.
- A dataFactory failure is separately guarded so capture can continue without the extra data.
- A returned failure result that does not throw is not automatically a captured exception. An exception caught and swallowed inside application code also does not reach the wrapper.
- Logger.Error, Logger.Warn, and ordinary text log entries do not independently publish critical_error.

Logger.LogCriticalAsync additionally requires a Lambda context and ENABLE_CRITICAL_EVENT_PUBLISH enabled (default true). CENTRALIZE_LOGGING_BUS and CENTRALIZE_LOGGING_EVENT_SOURCE must match the listener's configured bus/source. The event environment comes from the invoked Lambda alias. Verify a producer emits gany_prod; a different alias will not notify this operations stack.

Direct capture is also possible:

```csharp
await Logger.LogCriticalAsync(
    caption: "PersistOrder failed",
    ex: exception,
    context: context,
    operation: "PersistOrder",
    correlationID: correlationId,
    serviceName: "orders");
```

Use one capture owner: if the wrapper will capture an exception, avoid explicitly logging it critically and then rethrowing it into the wrapper. Two capture calls create two occurrence IDs and count as two occurrences. Passing force:true to a direct call bypasses the logger's exception eligibility filter, but does not bypass disabled publishing or downstream classification.

The logger limits its publication attempt to at most two seconds and reserves execution time. A publish failure logs CRITICAL_PUBLISH_FAILED. This remains a best-effort producer path; process termination or unavailable EventBridge can prevent an alert. Keep independent Lambda/platform monitoring.

## 3. Current classifications

The listener matches the top-level error_code exactly. These are the rules actually implemented in Classification.cs:

| error_code | Category | Severity | Action | Email behavior |
| --- | --- | --- | --- | --- |
| VALIDATION_FAILED | validation | info | none | No operations incident/email |
| BUSINESS_RULE_REJECTED | business_rule | warning | none | No operations incident/email |
| DEPENDENCY_TIMEOUT | timeout | error | triage | Initial operations email; recurrence summaries; no unacknowledged-page escalation |
| CONFIGURATION_MISSING | configuration | critical | page | Initial operations email; one unacknowledged escalation; recurrence summaries |
| DATA_INTEGRITY_FAILURE | data_integrity | critical | page | Initial operations email; one unacknowledged escalation; recurrence summaries |
| Missing or unrecognized code | unexpected | critical | page | Becomes UNCLASSIFIED_CRITICAL; same critical email behavior |

Severity describes importance. Action selects the operations response. Currently both triage and page deliver to the same SNS operations topic. There is no external ticket creation, phone/SMS paging, automatic remediation, or on-call roster integration. Only DEPENDENCY_TIMEOUT is marked retryable; that flag is advisory and does not replay work.

A TimeoutException by itself does not automatically become DEPENDENCY_TIMEOUT in the bus listener. ExceptionMessage text is not used for classification. Data["error_code"] is deliberately ignored. Although ErrorPolicy.cs contains more general categories and a local classifier, those are not additional deployed bus-listener rules.

## 4. How developers select a classification

The current Logger copies a code from an exception implementing IClassifiedError. The listener independently maps that code to the table above; the exception's severity/action fields do not override the listener's policy.

Example:

```csharp
using System;
using ScanPay.Utility.Model;

public sealed class DependencyTimeoutException : Exception, IClassifiedError
{
    public DependencyTimeoutException(Exception inner)
        : base("The order dependency timed out.", inner) { }

    public ErrorClassification Classification { get; } = new(
        "DEPENDENCY_TIMEOUT",
        ErrorCategory.Timeout,
        ErrorSeverity.Error,
        SuggestedAction.Triage,
        true,
        "A required dependency timed out.");
}
```

Throw that exception from the action executed by ProxyExecApiAsync when the failure is known to be a dependency timeout. Do not label every TaskCanceledException a timeout: distinguish caller cancellation from an actual dependency deadline.

For code that constructs CriticalErrorEvent directly, set ErrorCode to the trusted application code before publishing. Do not let a caller supply a code that downgrades operational severity.

Adding a new classification requires adding its mapping in Classification.cs, testing it, and deploying the classifier. Merely adding an enum value or sending a new string does not install a rule; unknown codes remain critical. Application Lambdas must rebuild/redeploy with the updated library to use the typed ErrorCode property and stable occurrence IDs. Legacy events still work through fallback identities/classification.

## 5. What happens after notification

| Situation | Behavior |
| --- | --- |
| First actionable occurrence | Opens an incident and attempts an email immediately |
| Same event delivered again | Does not increase the count or repeat completed action |
| Another occurrence in the same error group | Increments count; coalesces emails |
| Page incident still OPEN after five minutes | Sends one unacknowledged escalation email |
| Further occurrences after a notification | Sends a recurrence summary when 15 minutes have elapsed since the last notification |
| No further occurrences | No recurrence summary solely because time passed |
| ACKNOWLEDGED | Stops unacknowledged escalation; continuing errors can still produce summaries |
| RESOLVED | Stops scheduled notifications for that incident |
| New failure after resolution | Opens a new generation and can notify again |

The dispatcher runs every minute, so scheduled actions are approximate and retries can delay them. SNS can deliver duplicate emails after a send/state-write failure; delivery_id helps identify repeats. An email already in flight may arrive after acknowledgment/resolution.

The error hash currently groups environment, service, operation, exception type, and normalized exception message. Operations also separates by AWS account, region, and Lambda. Thus changing message wording can split incidents even when error codes match. The count is the number of unique received occurrences in the current incident generation, not a guaranteed count of affected customers or a lifetime CriticalError table count.

Three IDs serve different purposes:

- event_id identifies a delivery/occurrence for deduplication.
- critical_error_id identifies the error group and helps locate original diagnostic records.
- incident_id plus generation identifies the operational incident you can acknowledge or resolve.

## 6. Responding to an email

1. Read environment, service, Lambda, operation, summary, severity, and count.
2. Acknowledge when you start investigating.
3. Use correlation_id, critical_error_id, timestamps, and the Lambda logs/error records to investigate. Raw stack traces and arbitrary Data are intentionally omitted from the operations email. The current notification provides identifiers, not automatically generated direct log links.
4. Follow the runbook if configured, determine customer impact, and fix the underlying fault.
5. Resolve after verifying recovery. Resolution changes incident state; it does not repair code or retry failed business transactions.

The current service registry defaults to central-operations and an empty runbook URL. Configure ServiceRoutesJson with service-owner/runbook mappings if needed; that metadata alone does not create a different email destination.

## 7. Acknowledge or resolve in the AWS console

1. Select us-east-1 in the AWS console.
2. Open the CloudFormation stack, then Outputs, and find IncidentControlFunction. Open that Lambda function.
3. Open Test and create a private test event.
4. Copy incident_id and generation from the latest incident email:

```json
{
  "incident_id": "INC#COPY_FROM_EMAIL",
  "generation": "COPY_FROM_EMAIL",
  "action": "acknowledge",
  "actor": "Joe"
}
```

5. Run Test and verify the execution succeeds.
6. After the issue is fixed, change action to resolve and run again.

The only actions are acknowledge and resolve. A stale generation is rejected so an old email cannot close a newly reopened incident. AWS IAM controls access to this function; actor is an audit annotation, not authentication. Replying to the SNS email does not acknowledge or resolve anything. Resolution uses occurrence timestamps to distinguish late old events from new failures; producer clocks must be accurate.

## 8. Troubleshooting

| Symptom | Check |
| --- | --- |
| Error in logs but no email | Was LogCriticalAsync called, or only Logger.Error? Did a returned failure actually throw? |
| Wrapper catches error but no event | Check shouldLogCritical/default exclusions and ENABLE_CRITICAL_EVENT_PUBLISH |
| Event published but no operations incident | Confirm bus/source/type, gany_prod environment, and action not none |
| Everything becomes UNCLASSIFIED_CRITICAL | Producer is missing a recognized typed error_code; generic exceptions take the fallback |
| Repeated failures produce few emails | Expected grouping and 15-minute summaries; inspect count |
| Pending or missing delivery | Check SQS age/DLQs, classifier and operations logs, dispatcher errors, and SNS subscription status |
| VPC timeouts | Verify outbound access to EventBridge, DynamoDB, and SNS via NAT or endpoints |
| Test passed but one application never alerts | Verify that application's deployed library version, alias, publish configuration, and IAM events:PutEvents permission |

Pipeline alarm emails concern the alerting infrastructure itself: processing failures, queues/DLQs, bus delivery failures, and Lambda errors. Investigate these because application alerts may be delayed. A controlled EventBridge test proves the bus-to-email route; it does not test a particular application's handler, eligibility filter, or publication permissions.

## 9. Where to change behavior

| Concern | Source |
| --- | --- |
| Capture eligibility and handler integration | PlatformLibrary/DataModel/Lambda/BaseLambdaClient.cs |
| Publish flags and event creation | PlatformLibrary/UtilityModel/Logging/Logger.cs and LambdaEnbvironment.cs |
| Classification mapping | PlatformUtilityAPI/UtilityAPIOperationalErrorListeners/Classification.cs |
| Grouping, recurrence, escalation, acknowledgment/resolution | PlatformUtilityAPI/UtilityAPIOperationalErrorListeners/Incidents.cs |
| Email content and Lambda entry points | PlatformUtilityAPI/UtilityAPIOperationalErrorListeners/Functions.cs |
| Bus rules, queues, networking, alarms | PlatformUtilityAPI/UtilityAPIOperationalErrorListeners/template.json |

Code changes require rebuild and deployment of the affected producer or listener. Saving a local source file does not change the running Lambda.
