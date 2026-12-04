using ScanPay.DataModel.Model;

int passed = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); passed++; }
void Reject(Action action, string name) { try { action(); } catch { passed++; return; } throw new Exception(name); }
var campaignOwner = DonationIntakeOwner.FromRecords(new CampaignDb { AccountID = "campaign-org", Runway = "dev" }, null);
Check(campaignOwner?.AccountID == "campaign-org" && campaignOwner.Runway == "dev", "campaign intake ownership");
var offeringOwner = DonationIntakeOwner.FromRecords(null, new OfferingDb { AccountID = "home-org", Runway = "dev" });
Check(offeringOwner?.AccountID == "home-org" && offeringOwner.Runway == "dev", "home intake ownership");
Check(DonationIntakeOwner.FromRecords(null, null) == null, "missing intake owner rejected");
var preferredOwner = DonationIntakeOwner.FromRecords(new CampaignDb { AccountID = "campaign-org", Runway = "stage" }, new OfferingDb { AccountID = "home-org", Runway = "dev" });
Check(preferredOwner?.AccountID == "campaign-org" && preferredOwner.Runway == "stage", "campaign ownership is not overridden by offering");
var field = new DataField { DataFieldID = Guid.NewGuid().ToString(), Label = "Size", Type = "List", Required = true, DisplayOrder = 1,
    ListItems = new() { new() { ListItemText = "Small" }, new() { ListItemText = "Large" } } };
var config = new CampaignIntakeConfiguration { Enabled = true, Fields = new() { field } };
CampaignIntakeValidation.ValidateConfiguration(config);
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new()), "required missing");
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "Unknown" } }), "unknown option");
var canonical = CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "Large", Label = "Injected label" } });
Check(canonical.Single().Label == "Size", "server-owned historical label");
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = "unknown", Data = "Large" } }), "unknown identifier");
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new() { canonical[0], canonical[0] }), "duplicate identifier");
field.Enabled = false;
Check(CampaignIntakeValidation.ValidateAnswers(config, new()).Count == 0, "disabled required question");
field.Enabled = true;
field.Type = "Boolean";
field.RequireTrue = true;
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "false" } }), "required acknowledgment");
field.RequireTrue = false;
Check(CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "false" } }).Count == 1, "required yes/no accepts no");
field.Type = "MultipleChoice";
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "[\"Large\",\"Large\"]" } }), "duplicate selections");
Check(CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "[\"Large\"]" } }).Count == 1, "multiple choice");
field.Type = "Address";
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "{}" } }), "required address");
field.Required = false;
Check(CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = "{}" } }).Count == 0, "optional address");
field.Label = "Social security number";
Reject(() => CampaignIntakeValidation.ValidateConfiguration(config), "sensitive data definition");
field.Label = "<script>alert(1)</script>";
Reject(() => CampaignIntakeValidation.ValidateConfiguration(config), "HTML definition");
field.Label = "Notes";
field.Type = "Text";
Reject(() => CampaignIntakeValidation.ValidateAnswers(config, new() { new() { DataFieldID = field.DataFieldID, Data = new string('x', 40000) } }), "payload limit");
Console.WriteLine($"{passed} campaign intake checks passed.");
