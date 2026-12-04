using ScanPay.DataModel.Model;
using ScanPay.QRCode.Model;
int passed = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); Console.WriteLine("PASS: " + name); passed++; }
bool Accept(CampaignDb row, string owner = "organization") => CampaignOperation.IsDashboardCampaignForOrganization(row, owner);
var row = new CampaignDb { CampaignID = "80982d62-07e9-4c3a-a9d3-cff45891c001", AccountID = "organization" };
Check(Accept(row), "accept valid organization campaign");
Check(!Accept(row, "other"), "reject mismatched owner despite index placement");
row.AccountID = "";
Check(!Accept(row), "reject ownerless partial record");
row.AccountID = "organization"; row.CampaignID = typeof(CampaignDb).FullName;
Check(!Accept(row), "reject serialized model type even with matching owner");
row.CampaignID = " ";
Check(!Accept(row), "reject missing campaign ID");
Check(!Accept(null), "reject missing record");
Check(!Accept(row, ""), "reject missing requested organization");
Console.WriteLine($"{passed} checks passed.");
