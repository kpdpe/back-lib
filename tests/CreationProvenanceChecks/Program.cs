using Newtonsoft.Json;
using ScanPay.DataModel.Model;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; }
void Reject(Action action, string name) { try { action(); } catch (ArgumentException) { checks++; return; } throw new Exception(name); }
foreach (string channel in new[] { "campaign", "event", "raffle", "auction", "store", "class" })
{
    var recommendation = new AIRecommendationDb { RecommendationID = "rec", AccountID = "owner", Channel = channel == "class" ? "workshop" : channel, ResultJson = "{\"name\":\"Applied draft\"}", JourneyInstanceID = "journey" };
    var journey = new AIJourneyStateDb { JourneyInstanceID = "journey", AccountID = "owner", Channel = channel,
        RecommendationID = "rec", CreationSource = "ai_guided", CreatedByAccountID = "actor" };
    CreationProvenance Resolve(string? source, string owner = "owner") => CreationProvenance.Validate(owner, channel, source, "rec", "journey", "spoofed", recommendation, journey);
    Check(Resolve("ai_guided").CreatedByUserID == "actor", channel + " takes the saved journey actor");
    Reject(() => Resolve("ai_guided", "other"), channel + " rejects another organization");
    Reject(() => Resolve("ai_assistant_journey"), channel + " rejects changing the saved entry source");
    recommendation.Channel = "unrelated";
    Reject(() => Resolve("ai_guided"), channel + " rejects another channel's recommendation");
    recommendation.Channel = channel;
    recommendation.ResultJson = "";
    Reject(() => Resolve("ai_guided"), channel + " requires generated content");
    Check(Resolve(null).Source == null, channel + " legacy remains unknown");
    Reject(() => Resolve("onboarding_ai_recommendation"), channel + " rejects organization onboarding proxy");
    Reject(() => Resolve("expert"), channel + " rejects Expert carrying an AI journey");
}
Check(CreationProvenance.JourneyEntrySource(null) == "ai_assistant_journey", "chat entry default");
Check(CreationProvenance.JourneyEntrySource("ai_guided") == "ai_guided", "guided entry preserved");
Reject(() => CreationProvenance.JourneyEntrySource("expert"), "reject invalid AI entry");
Check(CreationProvenance.Validate("owner", "campaign", "expert", null, null, "actor", null, null).CreatedByUserID == "actor", "expert creation has authenticated actor");
var direct = new AIRecommendationDb { RecommendationID = "rec", AccountID = "owner", Channel = "campaign", ResultJson = "{}" };
Check(CreationProvenance.Validate("owner", "campaign", "ai_guided", "rec", null, "actor", direct, null).RecommendationID == "rec", "direct Campaign Guided supports content recommendation without a journey");
Reject(() => CreationProvenance.Validate("owner", "campaign", "ai_assistant_journey", "rec", null, "actor", direct, null), "chat requires a journey");
var saved = new EventDb { EventID = "event", CreationSource = "ai_guided", SourceRecommendationID = "rec", SourceJourneyID = "journey", CreatedByUserID = "actor" };
var restored = JsonConvert.DeserializeObject<EventDb>(JsonConvert.SerializeObject(saved))!;
Check(restored.SourceRecommendationID == "rec" && restored.CreationSource == "ai_guided", "source survives storage round trip");
Check(new ClassDb().CreationSource == null && new StoreFrontDb().CreationSource == null, "legacy defaults remain absent");
Console.WriteLine($"{checks} creation provenance checks passed.");
