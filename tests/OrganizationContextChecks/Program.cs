using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; }
JObject Proxy(string pathKey, string value) => new JObject { ["httpMethod"]="GET", ["requestContext"]=new JObject(), ["pathParameters"]=new JObject { [pathKey]=value } };
foreach(string key in new[]{"accountid","account_id","accountId","AccountID"}) {
  var r=BaseLambdaClient.NormalizeRequest<OrganizationRequest>(Proxy(key,"org-A"));
  Check(r.AccountID=="org-A", "GET path "+key);
}
var staff=Proxy("organizationid","org-A"); staff["body"]="{\"account_id\":\"staff-A\"}";
var split=BaseLambdaClient.NormalizeRequest<OrganizationRequest>(staff);
Check(split.AccountID=="staff-A" && split.OrganizationID=="org-A", "Actor is separate from tenant");
var headers=Proxy("organizationid","org-A");headers["headers"]=new JObject{["account_id"]="attacker"};
Check(BaseLambdaClient.NormalizeRequest<OrganizationRequest>(headers).AccountID=="", "Untrusted header is not identity");
var query=Proxy("organizationid","org-A");query["queryStringParameters"]=new JObject{["organization_id"]="org-B"};
Check(BaseLambdaClient.NormalizeRequest<OrganizationRequest>(query).OrganizationID=="org-A", "Path before query");
Check(BaseLambdaClient.NormalizeRequest<OrganizationRequest>(JObject.Parse("{\"account_id\":\"org-A\"}")).AccountID=="org-A", "Legacy mapped request");
Check(BaseLambdaClient.NormalizeRequest<OrganizationRequest>(new JObject{["httpMethod"]="GET"}).AccountID=="", "No fabricated identity");
var encoded=Proxy("organizationid","org-A"); encoded["isBase64Encoded"]=true;encoded["body"]=Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("{\"account_id\":\"staff-A\"}"));
Check(BaseLambdaClient.NormalizeRequest<OrganizationRequest>(encoded).AccountID=="staff-A", "Base64 proxy body");
Check(BaseLambdaClient.NormalizeRequest<LegacyOrganizationRequest>(Proxy("organization-id","org-A")).AccountID=="org-A", "Opt-in organization alias");
Check(BaseLambdaClient.NormalizeRequest<OrganizationRequest>(Proxy("organization-id","org-A")).AccountID=="", "Ordinary account identity is not aliased");
Check(BaseLambdaClient.NormalizeRequest<LegacyOrganizationRequest>(JObject.Parse("{\"organization_id\":\"org-A\"}")).AccountID=="org-A", "Canonical mapped alias");
var canonicalBody=Proxy("unrelated","none");canonicalBody["body"]="{\"organization_id\":\"org-A\"}";
Check(BaseLambdaClient.NormalizeRequest<LegacyOrganizationRequest>(canonicalBody).AccountID=="org-A", "Canonical body alias");
var controls=Proxy("organizationid","org-A");controls["queryStringParameters"]=new JObject{["system_ping"]=true,["operator_id"]="attacker"};
var safe=BaseLambdaClient.NormalizeRequest<OrganizationRequest>(controls);
Check(!safe.SystemPing && safe.OperatorID=="", "Query must not supply trusted controls or actor");
Console.WriteLine($"{checks} local request-normalization checks passed. No AWS clients or handlers executed.");

public class OrganizationRequest:LambdaRequest {
 [JsonProperty("operator_id")] public string OperatorID {get;set;}="";
 [JsonProperty("account_id")] public string AccountID {get;set;}="";
 [JsonProperty("organization_id")] public string OrganizationID {get;set;}="";
}

public class LegacyOrganizationRequest:LambdaRequest { [OrganizationIdentity] [JsonProperty("account_id")] public string AccountID {get;set;}=""; }
