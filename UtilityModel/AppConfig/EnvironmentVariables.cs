using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model
{
    public class EnvironmentVariables: AppConfigType
    {
        private Dictionary<string, string> _variables;

        // allow this to take in values for testing or other purposes.
        // if values is null, it will fetch it from Db
        public EnvironmentVariables(Dictionary<string, string>? values)
        {
            _variables = values ?? new Dictionary<string, string>();
        }

        public string? Get(string key, string? defaultValue = null)
        {
            if (_variables.TryGetValue(key, out var value))
                return value;

            return defaultValue;
        }

        public bool GetBool(string key, bool defaultValue = false)
        {
            if (_variables.TryGetValue(key, out var value))
            {
                if (bool.TryParse(value, out bool result))
                    return result;

                value = value.ToLowerInvariant();

                if (value == "1" || value == "yes" || value == "y")
                    return true;

                if (value == "0" || value == "no" || value == "n")
                    return false;
            }

            return defaultValue;
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            if (_variables.TryGetValue(key, out var value))
            {
                if (int.TryParse(value, out int result))
                    return result;
            }

            return defaultValue;
        }

        // db related methods

        public EnvironmentVariables(string appName, string environment, ILambdaContext? context = null)
            : base(context)
        {
            _variables = GetVariables(appName, environment);
        }

        public EnvironmentVariables(ILambdaContext? context = null)
            : base(context)
        {
            _variables = new Dictionary<string, string>();
        }

        public override string GetConfigType()
        {
            return "EnvironmentVariables";
        }

        public Dictionary<string, string> GetVariables(string appName, string environment)
        {
            Dictionary<string, string> variables = new Dictionary<string, string>();
            var elapsed = Stopwatch.StartNew();

            LambdaEnvironment.LogBootstrapDiagnostic(
                _context,
                $"EnvironmentVariables.GetVariablesByName.start app={appName} environment={environment}");

            try
            {
                AppConfigDb? dbItem = ConfigStore.GetAppConfig(appName, environment, _context);
                if (dbItem != null)
                {
                    if (FormatValue.NotNull(dbItem.EnvironmentVariables))
                    {
                        variables = dbItem.EnvironmentVariables ;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"EnvironmentVariables::GetVariables", ex, _context);
                throw;
            }
            finally
            {
                LambdaEnvironment.LogBootstrapDiagnostic(
                    _context,
                    $"EnvironmentVariables.GetVariablesByName.end elapsed_ms={elapsed.ElapsedMilliseconds} count={variables?.Count ?? 0}");
            }

            return variables;
        }

        public static Dictionary<string, string>? GetVariables(ILambdaContext? context)
        {
            Dictionary<string, string>? variables = null;
            var elapsed = Stopwatch.StartNew();

            try
            {
                string environment = AWSBaseClass.GetAlias(context);
                string app = AWSBaseClass.GetAliasApp(context, "gany");
                string fullAlias = AWSBaseClass.GetFullAlias(context);
                string cacheKey = MemcachedStore.GetCacheKey(MemcachedStore.ENVIRONMENT_VARIABLES_FORMAT_KEY, fullAlias);

                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"EnvironmentVariables.GetVariables.start app={app} environment={environment} full_alias={fullAlias}");

                variables = MemcachedStore.Get<Dictionary<string, string>>(cacheKey, context);
                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"EnvironmentVariables.GetVariables.cache_result hit={variables != null}");

                if (variables == null)
                {
                    // fetch it 
                    LambdaEnvironment.LogBootstrapDiagnostic(
                        context,
                        "EnvironmentVariables.GetVariables.config_store.start");

                    ConfigStore appConfig = new ConfigStore(app, environment, context);

                    if (appConfig != null)
                    {
                        EnvironmentVariables? environmentVariables = appConfig.EnvironmentVariables;
                        if (environmentVariables != null)
                        {
                            variables = environmentVariables._variables;
                        }
                    }

                    if (variables != null)
                    {
                        // add it to cache
                        LambdaEnvironment.LogBootstrapDiagnostic(
                            context,
                            $"EnvironmentVariables.GetVariables.cache_store.start count={variables.Count}");

                        MemcachedStore.AddOrUpdate<Dictionary<string, string>>(
                            cacheKey,
                            variables,
                            context);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ResponseStatusFactory.BadRequest(ex.Message);                
            }
            finally
            {
                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"EnvironmentVariables.GetVariables.end elapsed_ms={elapsed.ElapsedMilliseconds} count={variables?.Count ?? 0}");
            }

            return variables;
        }
    }
}
