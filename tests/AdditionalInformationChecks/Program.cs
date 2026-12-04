using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.Store.Model;
using ScanPay.Utility.Model;

int checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    checks++;
}
void Reject(Action action, string name)
{
    try { action(); }
    catch (ResponseStatusException) { checks++; return; }
    throw new Exception("Expected rejection: " + name);
}
DataField Field(string type, bool required = true) => new() {
    DataFieldID = "field-1", Label = "Attendee response", Type = type, Required = required,
};
List<DataFieldItem> Answer(string value) => new() {
    new() { DataFieldID = "field-1", Data = value, Label = "untrusted", Required = false },
};
Reject(() => AdditionalInformationValidator.Validate(new[] { Field("Text") }, null), "missing required field");
Reject(() => AdditionalInformationValidator.Validate(new[] { Field("Text") }, Answer("  ")), "blank required field");
Check(AdditionalInformationValidator.Validate(new[] { Field("Text", false) }, null).Count == 0, "optional blank accepted");
Check(AdditionalInformationValidator.Validate(new[] { Field("Boolean") }, Answer("false"))[0].Data == "false", "false is an answer");
Check(AdditionalInformationValidator.Validate(new[] { Field("Numeric") }, Answer("0"))[0].Data == "0", "zero is an answer");
Reject(() => AdditionalInformationValidator.Validate(new[] { Field("Numeric") }, Answer("abc")), "invalid number");
Reject(() => AdditionalInformationValidator.Validate(new[] { Field("Email") }, Answer("not-an-email")), "invalid email");
Reject(() => AdditionalInformationValidator.Validate(Array.Empty<DataField>(), Answer("unexpected")), "foreign or disabled field");
var duplicate = Answer("first"); duplicate.Add(Answer("second")[0]);
Reject(() => AdditionalInformationValidator.Validate(new[] { Field("Text") }, duplicate), "duplicate answer");
var canonical = AdditionalInformationValidator.Validate(new[] { Field("Text") }, Answer(" hello "))[0];
Check(canonical.Label == "Attendee response" && canonical.Required && canonical.Data == "hello", "server metadata wins");
var numeric = Field("Numeric"); numeric.MinNumber = 5; numeric.MaxNumber = 10;
Reject(() => AdditionalInformationValidator.Validate(new[] { numeric }, Answer("4")), "numeric minimum");
Reject(() => AdditionalInformationValidator.Validate(new[] { numeric }, Answer("11")), "numeric maximum");
var text = Field("Text"); text.MinLen = 2; text.MaxLen = 4;
Reject(() => AdditionalInformationValidator.Validate(new[] { text }, Answer("long text")), "text maximum");
var list = Field("List"); list.ListItems.Add(new DataFieldListItem { ListItemText = "Morning", DataExt = "EARLY", DataExtType = "promocode" });
Reject(() => AdditionalInformationValidator.Validate(new[] { list }, Answer("Evening")), "invalid choice");
Check(AdditionalInformationValidator.Validate(new[] { list }, Answer("Morning"))[0].DataExt == "EARLY", "server option extension");
var store = JsonConvert.DeserializeObject<StoreFront>("{\"require_additional_info\":true,\"data_fields\":[{\"datafield_id\":\"field-1\"}]}")!;
Check(store.RequireAdditionalInfo && store.DataFields.Count == 1, "store details contract");
Check(JsonConvert.DeserializeObject<UpdateStoreFrontRequest>("{}")!.RequireAdditionalInfo == null, "old clients preserve store setting");
Check(JsonConvert.DeserializeObject<UpdateStoreFrontRequest>("{\"require_additional_info\":false}")!.RequireAdditionalInfo == false, "explicit off persists");
Check(JsonConvert.DeserializeObject<CreateEventRequest>("{\"require_additional_info\":true}")!.RequireAdditionalInfo, "event create accepts flag");
var command = JsonConvert.DeserializeObject<UpdateEventRequest>("{\"data_field_changes\":{\"action\":\"delete\",\"datafield_id\":\"field-1\"}}")!;
Check(command.DataFieldChanges.FieldID == "field-1", "field-only event update contract");
var order = new StoreFrontOrder { AdditionalInfo = Answer("hello") };
Check(JsonConvert.DeserializeObject<StoreFrontOrder>(JsonConvert.SerializeObject(order))!.AdditionalInfo[0].Data == "hello", "order answers round trip");
Console.WriteLine($"{checks} additional-information checks passed.");
