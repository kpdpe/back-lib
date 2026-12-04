using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ScanPay.DataModel.Model;
using ScanPay.QRCode.Model;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; }
var records = new Dictionary<string, CampaignDb>();
for (int i = 0; i < 265; i++) records[$"campaign-{i}"] = new CampaignDb { CampaignID = $"campaign-{i}", AccountID = "owner" };
int reads = 0, offeringReads = 0, mapped = 0, offeringMapped = 0;
CampaignInfo fund = new CampaignInfo { QRCodeID = "fund", OwnerID = "owner", Campaign = "General Fund" };
Task<CampaignInfo> Lookup(string owner, string id) => SelectedCampaignLookup.ReadAsync(owner, id,
    key => { reads++; return Task.FromResult(records.GetValueOrDefault(key)); },
    key => { offeringReads++; return Task.FromResult(key == "fund" ? new OfferingDb { OfferingID = "fund", AccountID = "owner" } : null); },
    row => { mapped++; return Task.FromResult(new CampaignInfo { QRCodeID = row.CampaignID, OwnerID = row.AccountID, Campaign = "Selected", GoalAmount = 123 }); },
    ownerId => { offeringMapped++; Check(ownerId == "owner", "Offering maps its stored owner"); return Task.FromResult(fund); });

var selected = await Lookup("owner", "campaign-264");
Check(selected?.QRCodeID == "campaign-264" && selected.GoalAmount == 123, "Selected campaign beyond first page preserves mapper output");
Check(reads == 1 && mapped == 1 && offeringReads == 0, "265 campaign organization requires one record read and one conversion");
Check(await Lookup("other", "campaign-264") == null && mapped == 1, "Reject cross-owner campaign before conversion");
Check((await Lookup(null, "campaign-0"))?.OwnerID == "owner", "ID-only lookup uses stored ownership");
Check((await Lookup("owner", "fund")) == fund, "General Fund uses existing mapper");
int before = offeringMapped;
Check(await Lookup("other", "fund") == null && offeringMapped == before, "Reject cross-owner General Fund before conversion");
Check(await Lookup("owner", "missing") == null && offeringMapped == before, "Unknown campaign cannot fall back to General Fund");
fund = new CampaignInfo { QRCodeID = "different-fund", OwnerID = "owner" };
Check(await Lookup("owner", "fund") == null, "Reject stale General Fund mapping");
fund = new CampaignInfo { QRCodeID = "fund", OwnerID = "other" };
Check(await Lookup("owner", "fund") == null, "Reject mapped General Fund from another owner");
int previousReads = reads;
Check(await Lookup("owner", " ") == null && reads == previousReads, "Blank ID does no database work");
records["orphan"] = new CampaignDb { CampaignID = "orphan", AccountID = "" };
Check(await Lookup(null, "orphan") == null, "Reject ownerless campaign");
try {
    await SelectedCampaignLookup.ReadAsync(null, "broken", _ => throw new InvalidOperationException("database unavailable"),
        _ => Task.FromResult<OfferingDb>(null), _ => Task.FromResult<CampaignInfo>(null), _ => Task.FromResult<CampaignInfo>(null));
    throw new Exception("Database failure was swallowed");
} catch (InvalidOperationException) { checks++; }
Console.WriteLine($"{checks} selected-campaign checks passed. No AWS requests or data mutations.");
