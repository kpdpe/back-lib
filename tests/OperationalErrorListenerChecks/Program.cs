using Amazon;
using Amazon.EventBridge;
using Amazon.EventBridge.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Amazon.Runtime;
using Newtonsoft.Json;
using ScanPay.Lambda.OperationalErrors;
using ScanPay.Utility.Model;

int count = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name); count++;
}
async Task Reject(Func<Task> action, string name)
{
    try { await action(); } catch { Check(true, name); return; }
    throw new Exception("FAIL: " + name);
}
var clock = DateTimeOffset.Parse("2026-09-27T20:00:00Z").ToUnixTimeMilliseconds();
BusEnvelope<CriticalErrorEvent> Input(string occurrence = "occ1", string code = "") => new()
{
    Id = "bus-id", Account = "123456789012", Region = "us-west-2", Source = "giveanywhere.platform", DetailType = "critical_error",
    Detail = new() { EventID = occurrence, ErrorCode = code, CriticalErrorID = "ERR#group", TimestampUtc = DateTimeOffset.FromUnixTimeMilliseconds(clock).UtcDateTime,
        Environment = "prod", ServiceName = "orders", LambdaName = "save", Operation = "persist", ExceptionMessage = "secret", StackTrace = "secret", Data = new() { ["error_code"] = "VALIDATION_FAILED", ["secret"] = "secret" } }
};
ClassifiedError Error(string occurrence = "occ1", string code = "") => ClassificationService.Classify(Input(occurrence, code));
var first = Error();
Check(first.Severity == "critical" && first.SuggestedAction == "page", "legacy and unknown errors preserve critical treatment");
Check(Error("v", "VALIDATION_FAILED").SuggestedAction == "none", "trusted validation classification");
Check(Error("t", "DEPENDENCY_TIMEOUT").SuggestedAction == "triage", "timeout routes to triage");
Check(Error("d", "DATA_INTEGRITY_FAILURE").Category == "data_integrity", "snake_case category");
Check(!JsonConvert.SerializeObject(first).Contains("secret"), "classified event excludes raw diagnostic content");
Check(first.EventID == Error().EventID, "classification retries have stable event identity");
Check(first.EventID != Error("occ2").EventID, "repeated group has distinct occurrence identity");
var legacy = Input(); legacy.Detail!.EventID = ""; legacy.Detail.CriticalErrorID = "";
Check(ClassificationService.Classify(legacy).SourceEventID == "bus-id" && ClassificationService.Classify(legacy).CriticalErrorID.StartsWith("ERR#"), "legacy identity and grouping fallback");

var publisher = new FakePublisher();
var classification = new ClassificationService(publisher, "giveanywhere.platform");
await classification.HandleAsync(JsonConvert.SerializeObject(Input()), default);
Check(publisher.Sent == 1, "classification publishes valid envelope");
publisher.Fail = true;
await Reject(() => classification.HandleAsync(JsonConvert.SerializeObject(Input()), default), "publication failure remains retryable");
var wrong = Input(); wrong.Source = "wrong";
await Reject(() => classification.HandleAsync(JsonConvert.SerializeObject(wrong), default), "wrong source rejected");

var db = new MemoryStore(); var notifier = new FakeNotifier();
var service = new OperationsService(db, notifier, new RouteRegistry(), "prod", () => clock);
string id = Ids.Incident(first);
await service.RecordAsync(first, default);
await service.RecordAsync(first, default);
Check((await db.ReadAsync(id, default))!.Count == 1, "duplicate receipt does not increment incident");
await service.DispatchAsync(id, default);
Check(notifier.Sent.Count == 1 && notifier.Sent[0].Reason == "opened", "first occurrence notifies immediately");
await service.DispatchAsync(id, default);
Check(notifier.Sent.Count == 1, "duplicate dispatch does not resend completed notification");
await Task.WhenAll(Enumerable.Range(2, 4).Select(n => service.RecordAsync(Error("occ" + n), default)));
Check((await db.ReadAsync(id, default))!.Count == 5, "concurrent distinct occurrences retain counts");
await service.DispatchAsync(id, default);
Check(notifier.Sent.Count == 1, "storm coalesces notification");
clock += 300_001;
await service.DispatchAsync(id, default);
Check(notifier.Sent.Last().Reason == "unacknowledged", "escalation occurs without another event");
var state = (await db.ReadAsync(id, default))!;
await service.ControlAsync(id, state.Generation, "acknowledge", "operator", default);
Check((await db.ReadAsync(id, default))!.Status == "ACKNOWLEDGED", "operator can acknowledge incident");
await service.RecordAsync(Error("after-ack"), default);
clock += 900_001;
await service.DispatchAsync(id, default);
Check(notifier.Sent.Last().Reason == "recurrence_summary", "acknowledged recurrence produces summary not escalation");
await service.ControlAsync(id, state.Generation, "resolve", "operator", default);
var late = Error("late"); late.TimestampUtc = DateTimeOffset.FromUnixTimeMilliseconds(clock - 1000).UtcDateTime;
await service.RecordAsync(late, default);
Check((await db.ReadAsync(id, default))!.Status == "RESOLVED", "late pre-resolution occurrence does not reopen");
clock += 1000;
await service.RecordAsync(Error("new-after-resolution"), default);
Check((await db.ReadAsync(id, default))!.Generation != state.Generation, "new occurrence reopens fresh generation");
await Reject(() => service.ControlAsync(id, state.Generation, "resolve", "operator", default), "stale control cannot close new generation");

notifier.Fail = true;
await Reject(() => service.DispatchAsync(id, default), "provider outage leaves notification retryable");
Check((await db.ReadAsync(id, default))!.DueAt != null, "failed notification remains durable due work");
notifier.Fail = false; clock += 120_001;
await service.DispatchAsync(id, default);
Check((await db.ReadAsync(id, default))!.LastNotifiedCount == 1, "scheduled recovery completes abandoned lease");

var staging = Error("staging"); staging.Environment = "staging";
await service.RecordAsync(staging, default);
Check(await db.ReadAsync(Ids.Incident(staging), default) is null, "nonproduction does not open operations incident");
var none = Error("expected", "VALIDATION_FAILED"); none.CriticalErrorID = "ERR#validation";
await service.RecordAsync(none, default);
Check(await db.ReadAsync(Ids.Incident(none), default) is null, "no-action classification produces no incident");
Check(new RouteRegistry().Get("unknown").Owner == "central-operations", "unknown ownership uses fallback");
await Reject(() => { _ = new RouteRegistry("{\"x\":{\"Owner\":\"a\",\"RunbookUrl\":\"javascript:bad\"}}"); return Task.CompletedTask; }, "untrusted runbook schemes rejected");

var client = new FakeEventBridge();
await CentralizeLoggingEventPublisher.PublishAsync(client, "bus", "source", "critical_error", new { }, DateTime.UtcNow);
client.Fail = true;
await Reject(() => CentralizeLoggingEventPublisher.PublishAsync(client, "bus", "source", "critical_error", new { }, DateTime.UtcNow), "HTTP-success EventBridge entry failure rejected");

var context = new TestContext();
Check(CriticalLoggingSafety.Enrich(() => throw new Exception(), context) is null, "throwing enrichment permits minimal capture");
Check(CriticalLoggingSafety.Evaluate(_ => throw new Exception(), new Exception(), true, context), "throwing critical policy retains default capture");
Check(!CriticalLoggingSafety.Evaluate(_ => false, new Exception(), true, context), "explicit policy suppression is preserved");
var batch = new SQSEvent { Records = new() { new() { MessageId = "ok", Body = "ok" }, new() { MessageId = "bad", Body = "bad" } } };
var result = await SqsBatch.ProcessAsync(batch, (body, _) => body == "bad" ? Task.FromException(new Exception()) : Task.CompletedTask, context, default);
Check(result.BatchItemFailures.Count == 1 && result.BatchItemFailures[0].ItemIdentifier == "bad", "partial batch response retries only failed message");

// Simulate send success followed by storage completion failure: pending lease survives.
clock += 1000;
var crashError = Error("crash"); crashError.CriticalErrorID = "ERR#crash";
await service.RecordAsync(crashError, default);
db.FailCompletion = true;
await Reject(() => service.DispatchAsync(Ids.Incident(crashError), default), "crash after provider acceptance leaves recovery state");
db.FailCompletion = false; clock += 120_001;
await service.DispatchAsync(Ids.Incident(crashError), default);
var attempts = notifier.Sent.Where(s => s.Id == Ids.Incident(crashError)).ToArray();
Check(attempts.Length == 2 && attempts[0].DeliveryId == attempts[1].DeliveryId, "provider retry reuses stable delivery key");
Console.WriteLine($"All {count} checks passed.");

// Manual cases preserve the listener pipeline and use its existing atomic version/audit writer.
var caseBody = Newtonsoft.Json.Linq.JObject.Parse("""
{"request_id":"11111111-1111-4111-8111-111111111111","case_type":"channel","channel":"event","organization_id":"22222222-2222-4222-8222-222222222222","record_id":"33333333-3333-4333-8333-333333333333","title":"Registration assistance","description":"Review registration setup","severity":"warning"}
""");
var manual = SupportCases.Prepare(caseBody, "operator", "gany_dev", clock);
Check(manual.Id.StartsWith("SUP#gany_dev#") && manual.CaseType == "channel" && manual.DueAt == null, "Manual case has separate identity and no notification schedule");
Check(manual.PendingActivity?.Actor == "operator" && manual.PendingActivity.Action == "create", "Manual creation prepares an audit entry");
Check(SupportCases.MatchesOwner("org", "org", "", "dev"), "Legacy child inherits verified parent environment");
Check(!SupportCases.MatchesOwner("other", "org", "dev", "dev") && !SupportCases.MatchesOwner("org", "org", "prod", "dev"), "Foreign owner and explicit foreign environment rejected");
foreach (var entry in new[] { ("case_type", "listener"), ("channel", "unknown"), ("organization_id", "bad-id"), ("record_id", ""), ("severity", "invented"), ("title", "") })
{
    var invalid = (Newtonsoft.Json.Linq.JObject)caseBody.DeepClone(); invalid[entry.Item1] = entry.Item2;
    await Reject(() => Task.FromResult(SupportCases.Prepare(invalid, "operator", "gany_dev", clock)), "Manual case rejects invalid " + entry.Item1);
}
var manualStore = new MemoryStore();
await manualStore.SaveAsync(manual, 0, default);
var workflow = new SupportWorkflow(manualStore, () => clock + 1000);
var resolvedCase = await workflow.UpdateAsync(manual.Id, manual.Generation, 1, "status", "Resolved", "operator", default);
Check(resolvedCase.ResolvedAt > 0 && resolvedCase.DueAt == null, "Manual resolution does not schedule notifications");
var reopenedCase = await workflow.UpdateAsync(manual.Id, manual.Generation, resolvedCase.Version, "status", "Open", "operator", default);
Check(reopenedCase.ResolvedAt == 0 && reopenedCase.DueAt == null, "Manual case can reopen without a fake listener occurrence");
await Reject(() => workflow.UpdateAsync(manual.Id, manual.Generation, 1, "note", "stale update", "operator", default), "Stale manual-case updates rejected");
Check(!SupportReader.Matches(reopenedCase, new Dictionary<string, string> { ["organization"] = "foreign" }), "Organization case filter is exact");
Check(!SupportReader.Matches(reopenedCase, new Dictionary<string, string> { ["case_type"] = "listener" }), "Manual cases excluded from listener-only view");
Check(!DynamoIncidentStore.Item(reopenedCase).ContainsKey("due_bucket"), "Manual case never enters due-index");
var manualView = Newtonsoft.Json.Linq.JObject.FromObject(SupportReader.View(reopenedCase));
Check((bool)manualView["is_manual"]! && manualView["event_data"]!.ToString() == "{}", "Manual view has no fabricated listener event data");
Console.WriteLine($"All {count} checks passed including manual support cases.");

sealed class FakePublisher : IClassifiedPublisher
{
    public bool Fail; public int Sent;
    public Task PublishAsync(ClassifiedError error, CancellationToken ct)
    { if (Fail) throw new IOException(); Sent++; return Task.CompletedTask; }
}
sealed class FakeNotifier : IOperationsNotifier
{
    public bool Fail;
    public List<(string Id, string Reason, string DeliveryId)> Sent = new();
    public Task<string> SendAsync(Incident incident, string reason, string deliveryId, CancellationToken ct)
    {
        if (Fail) throw new IOException();
        Sent.Add((incident.Id, reason, deliveryId)); return Task.FromResult("sns-receipt");
    }
}
sealed class MemoryStore : IIncidentStore
{
    private readonly object gate = new();
    private readonly Dictionary<string, Incident> items = new();
    private readonly HashSet<string> receipts = new();
    public bool FailCompletion;
    public Task<Incident?> ReadAsync(string id, CancellationToken ct)
    { lock (gate) return Task.FromResult(items.GetValueOrDefault(id)?.Copy()); }
    public Task<bool> HasReceiptAsync(string id, CancellationToken ct)
    { lock (gate) return Task.FromResult(receipts.Contains(id)); }
    public async Task<bool> CommitOccurrenceAsync(Incident i, long expectedVersion, string receiptId, CancellationToken ct)
    {
        await Task.Yield(); // Force competing callers to observe stale versions and retry.
        lock (gate)
        {
            if (receipts.Contains(receiptId) || (items.GetValueOrDefault(i.Id)?.Version ?? 0) != expectedVersion) return false;
            items[i.Id] = i.Copy(); receipts.Add(receiptId); return true;
        }
    }
    public Task<bool> SaveAsync(Incident i, long expectedVersion, CancellationToken ct)
    {
        if (FailCompletion && i.Lease == "") throw new IOException();
        lock (gate)
        {
            if ((items.GetValueOrDefault(i.Id)?.Version ?? 0) != expectedVersion) return Task.FromResult(false);
            items[i.Id] = i.Copy(); return Task.FromResult(true);
        }
    }
    public Task<IReadOnlyList<string>> DueAsync(long now, CancellationToken ct)
    { lock (gate) return Task.FromResult<IReadOnlyList<string>>(items.Values.Where(i => i.DueAt <= now).Select(i => i.Id).ToArray()); }
}
sealed class FakeEventBridge : AmazonEventBridgeClient
{
    public bool Fail;
    public FakeEventBridge() : base(new BasicAWSCredentials("test", "test"), RegionEndpoint.USWest2) { }
    public override Task<PutEventsResponse> PutEventsAsync(PutEventsRequest request, CancellationToken ct = default)
        => Task.FromResult(new PutEventsResponse { FailedEntryCount = Fail ? 1 : 0,
            Entries = new() { new() { EventId = Fail ? null : "accepted", ErrorCode = Fail ? "InternalFailure" : null } } });
}
sealed class TestContext : ILambdaContext
{
    public string AwsRequestId => "test"; public IClientContext ClientContext => null!;
    public string FunctionName => "test"; public string FunctionVersion => "1";
    public ICognitoIdentity Identity => null!; public string InvokedFunctionArn => "test";
    public ILambdaLogger Logger { get; } = new TestLogger(); public string LogGroupName => "test";
    public string LogStreamName => "test"; public int MemoryLimitInMB => 512;
    public TimeSpan RemainingTime => TimeSpan.FromSeconds(30);
}
sealed class TestLogger : ILambdaLogger
{
    public void Log(string message) { }
    public void LogLine(string message) { }
}
