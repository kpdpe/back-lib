from pathlib import Path
import tempfile, subprocess
workspace=tempfile.TemporaryDirectory(prefix='group-cache-checks-')
p=Path(workspace.name)
(p/'Checks.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings></PropertyGroup></Project>')
source=(Path(__file__).resolve().parents[2]/'CRMModel'/'CRMOperation.cs').read_text(encoding='utf-8-sig')
start=source.index('        public static async Task<List<DonorContact>> GetContactsInGroupAsync(')
end=source.index('        public static async Task RefreshContactsInGroupCacheAsync',start)
method=source[start:end]
prefix='''using System.Collections.Generic;
class Program {
static void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
static async Task Main() {
 MemcachedStore.Data["group-g"] = new List<string>{"a","b","deleted"};
 DbCRUD<DonorContactDb>.Rows["a"] = new DonorContactDb{DonorContactID="a"};
 DbCRUD<DonorContactDb>.Rows["b"] = new DonorContactDb{DonorContactID="b"};
 MemcachedStore.Data["contact-a"] = new DonorContact{DonorContactID="a"};
 var result=await GetContactsInGroupAsync("org","g",null);
 Check(result.Count==2,"Partial cache must recover missing members and skip deleted records");
 Check(MemcachedStore.Data.ContainsKey("contact-b"),"Recovered contact must be cached");
 MemcachedStore.Data.Clear();
 MemcachedStore.Data["group-g"] = new List<string>{"a","b"};
 result=await GetContactsInGroupAsync("org","g",null);
 Check(result.Count==2,"Fully cold contact cache must not produce an empty group");
 MemcachedStore.Data.Clear();
 DbCRUD<DonorGroupContactDb>.Rows["a"]=new DonorGroupContactDb{ContactID="a",DonorGroupContactID="membership-a"};
 DbCRUD<DonorGroupContactDb>.Rows["b"]=new DonorGroupContactDb{ContactID="b",DonorGroupContactID="membership-b"};
 result=await GetContactsInGroupAsync("org","g",null);
 Check(result.Count==2 && MemcachedStore.Data.ContainsKey("contact-a") && MemcachedStore.Data.ContainsKey("contact-b"),"Cold group query must populate contact entries");
 DbCRUD<DonorContactDb>.Reads=0;
 result=await GetContactsInGroupAsync("org","g",null);
 Check(result.Count==2 && DbCRUD<DonorContactDb>.Reads==0,"Repeated warm lookup must retain all contacts without DB reads");
 MemcachedStore.Data.Clear();
 result=await GetContactsInGroupAsync("org","g",null,false);
 Check(result.Count==2 && MemcachedStore.Data.Count==0,"Cache bypass must remain uncached");
 MemcachedStore.Data.Clear(); DbCRUD<DonorGroupContactDb>.Rows.Clear(); for(int i=0;i<1025;i++){string id=i.ToString();DbCRUD<DonorContactDb>.Rows[id]=new(){DonorContactID=id};DbCRUD<DonorGroupContactDb>.Rows[id]=new(){ContactID=id,DonorGroupContactID=id};} DbCRUD<DonorContactDb>.Peak=0; result=await GetContactsInGroupAsync("org","g",null); Check(result.Count==1025 && result[1024].DonorContactID=="1024","Large group count and order"); Check(DbCRUD<DonorContactDb>.Peak>1 && DbCRUD<DonorContactDb>.Peak<=8,"Bounded parallel database reads"); MemcachedStore.Data.Clear();DbCRUD<DonorContactDb>.Fail=true;bool failed=false;try{await GetContactsInGroupAsync("org","g",null);}catch(Exception){failed=true;}Check(failed && !MemcachedStore.Data.ContainsKey("group-g"),"Storage failure must not return or cache partial membership"); Console.WriteLine("PASS: nine group-cache checks, including 1,025 contacts, concurrency bound, order, cache misses and failure propagation");
}
static DonorContact DonorContactFromDb(DonorContactDb db,ILambdaContext c)=>new(){DonorContactID=db.DonorContactID};
'''
suffix='''}
interface ILambdaContext {}
class DonorContact { public string DonorContactID; public string DonorGroupContactID; }
class DonorContactDb { public string DonorContactID; }
class DonorGroupContactDb { public string ContactID; public string DonorGroupContactID; }
class AttributeValue { public AttributeValue(string s){} }
class QueryRequest { public string TableName; public string IndexName; public string KeyConditionExpression; public Dictionary<string,AttributeValue> ExpressionAttributeValues; }
class ResponseStatusException:Exception {}
static class Logger { public static void Error(string m,Exception e,ILambdaContext c){} }
static class FormatValue { public static bool EmptyValue(string s)=>string.IsNullOrWhiteSpace(s); public static bool NotEmptyValue(string s)=>!string.IsNullOrWhiteSpace(s); public static bool NotNull(object o)=>o!=null; public static bool IsNull(object o)=>o==null; }
static class MemcachedStore {
 public const string GROUP_DONOR_CONTACTS_FORMAT_KEY="group-{0}",DONOR_CONTACT_FORMAT_KEY="contact-{0}";
 public static System.Collections.Concurrent.ConcurrentDictionary<string,object> Data=new();
 public static string GetCacheKey(string f,string id)=>string.Format(f,id);
 public static async Task<T> GetAsync<T>(string k,ILambdaContext c){await Task.Yield(); return Get<T>(k,c);} public static T Get<T>(string k,ILambdaContext c)=>Data.TryGetValue(k,out var v)?(T)v:default;
 public static void AddOrUpdate<T>(string k,T v,ILambdaContext c)=>Data[k]=v;
}
static class DbCRUD<T> {
 public static Dictionary<string,T> Rows=new(); public static int Reads; public static int Active,Peak; public static bool Fail;
 public static async Task<T> ReadAsync(string id,ILambdaContext c){System.Threading.Interlocked.Increment(ref Reads); int n=System.Threading.Interlocked.Increment(ref Active); lock(Rows){Peak=Math.Max(Peak,n);} try{await Task.Delay(5);if(Fail)throw new Exception("storage failure");return Rows.TryGetValue(id,out var v)?v:default;}finally{System.Threading.Interlocked.Decrement(ref Active);}}
 public static async IAsyncEnumerable<T> QueryAsync(QueryRequest r,ILambdaContext c){await Task.CompletedTask;foreach(var v in Rows.Values)yield return v;}
}
'''
(p/'Program.cs').write_text(prefix+method+suffix)

subprocess.run(['dotnet','run','--project',str(p/'Checks.csproj'),'--verbosity','quiet'],check=True)
workspace.cleanup()
