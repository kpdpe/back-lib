using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using Newtonsoft.Json;
using ScanPay.CRM.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ServiceStack.Aws.DynamoDb;

int checks = 0;
void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    checks++;
}

var existing = new CallToActionSection
{
    Title = "Saved actions",
    Actions = new() { new CallToAction { Name = "Old action", ActionID = "old-action" } }
};
var omitted = JsonConvert.DeserializeObject<CRMEmailTemplate>("{}");
Check(ReferenceEquals(ActionChecks.Select(omitted.ActionSection, existing), existing), "Omitted section must preserve existing actions.");
var explicitNull = JsonConvert.DeserializeObject<CRMEmailTemplate>("{\"action_section\":null}");
Check(ReferenceEquals(ActionChecks.Select(explicitNull.ActionSection, existing), existing), "Null section must retain backward-compatible preservation.");
var empty = JsonConvert.DeserializeObject<CRMEmailTemplate>("{\"action_section\":{\"title\":\"Updated title\",\"actions\":[]}}");
var cleared = ActionChecks.Select(empty.ActionSection, existing);
Check(cleared.Actions.Count == 0 && cleared.Title == "Updated title", "Explicit empty actions must replace saved actions.");
Check(existing.Actions.Count == 1, "Selection must not mutate the loaded database record.");
Check(ReferenceEquals(await ActionChecks.Format(cleared), cleared), "Empty sections must format without any AWS/default-action lookup.");
Check(await ActionChecks.Format(null) == null, "Omitted sections must format without lookup.");
var replacement = new CallToActionSection { Title = "Replacement", Actions = new() { new CallToAction { ActionID = "replacement" } } };
Check(ReferenceEquals(ActionChecks.Select(replacement, existing), replacement), "Nonempty replacements must remain supported.");
try
{
    ActionChecks.Select(new CallToActionSection { Actions = null }, existing);
    throw new Exception("Null action arrays must be rejected.");
}
catch (ResponseStatusException) { checks++; }

using var client = new CapturingDynamoClient();
var database = new PocoDynamo(client).RegisterTable<CRMEmailTemplateDb>();
await database.UpdateItemAsync<CRMEmailTemplateDb>("local-template", put: () => new CRMEmailTemplateDb { ActionSection = cleared });
Check(client.Update != null, "The persistence serializer must include an update.");
var serialized = JsonConvert.SerializeObject(client.Update);
Check(serialized.Contains("ActionSection") && serialized.Contains("Updated title"), "The action section must be included in the DynamoDB update.");
Check(!serialized.Contains("old-action") && !serialized.Contains("Old action"), "The serialized update must not restore deleted actions.");
var reusable = new EmailDocument { Blocks = new() { new EmailDocumentBlock { Id = "resource", Type = "campaign-summary", ResourceType = "campaign" } } };
var reusableJson = EmailDocumentRenderer.Serialize(reusable, allowUnboundResources: true);
Check(EmailDocumentRenderer.Parse(reusableJson, allowUnboundResources: true).Blocks[0].ResourceId == "", "Saving must retain an empty resource slot.");
await EmailDocumentResources.ResolveAsync(reusable, "org", null, allowUnboundResources: true);
Check(!string.IsNullOrEmpty(EmailDocumentRenderer.Render(reusable, allowUnboundResources: true)), "Reusable design must render safely without a resource.");
bool rejected = false;
try { EmailDocumentRenderer.Parse(reusableJson); } catch (ArgumentException) { rejected = true; }
Check(rejected, "Publishing and sending must still reject unbound resources.");
reusable.Blocks[0].Url = "javascript:alert(1)";
rejected = false;
try { EmailDocumentRenderer.Serialize(reusable, allowUnboundResources: true); } catch (ArgumentException) { rejected = true; }
Check(rejected, "Reusable designs must still reject unsafe URLs.");

Console.WriteLine($"Passed {checks} email-template action checks. DynamoDB requests captured locally; no AWS calls or email sent.");

public class ActionChecks : CRMOperation
{
    public static CallToActionSection Select(CallToActionSection requested, CallToActionSection existing) => SelectUpdatedActionSection(requested, existing);
    public static Task<CallToActionSection> Format(CallToActionSection section) => FormatCallToActionSectionAsync(section, null);
}

public sealed class CapturingDynamoClient : AmazonDynamoDBClient
{
    public UpdateItemRequest Update { get; private set; }
    public CapturingDynamoClient() : base(new AnonymousAWSCredentials(), new AmazonDynamoDBConfig { ServiceURL = "http://127.0.0.1:1" }) { }
    public override Task<UpdateItemResponse> UpdateItemAsync(UpdateItemRequest request, CancellationToken cancellationToken = default)
    {
        Update = request;
        return Task.FromResult(new UpdateItemResponse());
    }
}
