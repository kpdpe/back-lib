using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public class ConfigStore: AWSBaseClass
    {
        protected const string HASH_KEY = "AppName";
        protected const string FILTER_KEY = "Environment";

        protected string _appName = DefaultValue.EMPTY_STRING;
        protected string _environment = DefaultValue.EMPTY_STRING;

        protected AppSettings? _appSettings = null;
        protected EnvironmentVariables? _environmentVariables = null;

        public ConfigStore(ILambdaContext? context=null)
            : base(context)
        {
        }

        public ConfigStore(string appName, string environment, ILambdaContext? context)
            : base(context)
        {
            _appName = appName;
            _environment = environment;

            Load();
        }

        public AppSettings? AppSettings
        {
            get => _appSettings;
            set
            {
                _appSettings = value;

                if (value is not null)
                {
                    Update(
                        value.GetConfigType(),
                        value.Settings ?? new Hashtable());
                }
            }
        }

        public EnvironmentVariables? EnvironmentVariables
        {
            get
            {
                return _environmentVariables;
            }
        }


        protected void Load()
        {
            if (_appSettings == null)
            {
                _appSettings = new AppSettings(_appName, _environment, _context);
            }

            if (_environmentVariables == null)
            {
                _environmentVariables = new EnvironmentVariables(_appName, _environment, _context);
            }
        }

        public static AppConfigDb? GetAppConfig(string appName, string environment, ILambdaContext? context=null, bool consistentRead=false)
        {
            AppConfigDb? dbItem = null;
            var elapsed = Stopwatch.StartNew();

            if (context == null) 
            {
                return null;
            }
            
            try
            {
                if (FormatValue.EmptyValue(appName) || FormatValue.EmptyValue(environment))
                {
                    return null;
                }

                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"ConfigStore.GetAppConfig.start app={appName} environment={environment}");

                var attrValues = new Dictionary<string, AttributeValue>()
                {
                    { ":v_AppName", new AttributeValue(appName) },
                    { ":v_Environment", new AttributeValue(environment) }
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "AppConfig",
                    ConsistentRead = consistentRead,
                    KeyConditionExpression = "AppName = :v_AppName AND Environment = :v_Environment",
                    ExpressionAttributeValues = attrValues
                };

                IEnumerable<AppConfigDb> dbItems = DbCRUD<AppConfigDb>.Query(request, context);
                if (FormatValue.NotNull(dbItems))
                {
                    List<AppConfigDb> environments = dbItems.ToList();
                    dbItem = environments.Count > 0
                        ? environments[0]
                        : null;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"ConfigStore.GetAppConfig.error app={appName} environment={environment} elapsed_ms={elapsed.ElapsedMilliseconds} error={ex.GetType().Name}");

                ConfigStore configStore = new ConfigStore(context);
                Logger.Error($"ConfigStore::GetAppConfig - appName={appName} environment={environment}", ex, context);
                throw;
            }
            finally
            {
                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"ConfigStore.GetAppConfig.end app={appName} environment={environment} found={dbItem != null} elapsed_ms={elapsed.ElapsedMilliseconds}");
            }

            return dbItem;
        }


        public static ConfigStore CreateAppConfig(string appName, string environment, ILambdaContext context)
        {
            ConfigStore configStore = new ConfigStore(context);

            try
            {
                if (FormatValue.EmptyValue(appName) || FormatValue.EmptyValue(environment))
                {
                    return configStore;
                }

                AppConfigDb? dbAppConfigItem = GetAppConfig(appName, environment, context);
                if (dbAppConfigItem != null)
                {
                    throw ResponseStatusFactory.BadRequest($"{appName} - {environment} already exists!");
                }

                AppConfigDb dbConfig = new AppConfigDb()
                {
                    AppName = appName,
                    Environment = environment,
                    CreateDate = DefaultValue.UtcNow(),
                    AppSettings = JsonConvert.SerializeObject(new Hashtable())
                };

                AppConfigDb dbItem = DbCRUD<AppConfigDb>.Create(dbConfig, context);
                if (FormatValue.NotNull(dbItem))
                {
                    configStore = new ConfigStore(appName, environment, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigStore::Execute", ex, context);
                throw;
            }

            return configStore;
        }

        protected void ExecutePut( Hashtable hashSettings )
        {
            try
            {
                AppConfigDb? dbItem = ConfigStore.GetAppConfig(_appName, _environment, _context);
                if (dbItem != null)
                {
                    string SettingsString = JsonConvert.SerializeObject(hashSettings);
                    DbCRUD<AppConfigDb>.Update(dbItem.AppName, _context, dbItem.Environment, 
                        put: () => new AppConfigDb 
                        { 
                            AppSettings = SettingsString
                        });
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ConfigStore::Execute", ex, _context);
                throw;
            }
        }

        public Hashtable? ExecuteGet()
        {
            if (_appSettings == null)
            {
                _appSettings = new AppSettings(_appName, _environment, _context);
            }

            return _appSettings.Settings;
        }

        public void Update(string attributeName, Hashtable hashSettings)
        {
            ExecutePut(hashSettings);
        }
    }
}
