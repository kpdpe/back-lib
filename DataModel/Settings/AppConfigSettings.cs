using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack;
using ServiceStack.Html;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using ResponseStatus = ScanPay.Utility.Model.ResponseStatus;

namespace ScanPay.DataModel.Model
{
    public class AppConfigSettings
    {
        public static readonly string APP_NAME = "gany";
        public static readonly string MASTER_ACCOUNT_ID = "00000000-0000-0000-0000-000000000000";
        public static readonly string DEFAULT_REFERRAL_PROGRAM_ID = "00000000-0000-0000-0000-000000000000";

        public static readonly string LOCAL_TIMEZONE = "America/Tijuana";
        public static readonly string MASTER_LOGO_URL = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/logo/image/logo_small.png";
        public static readonly string MASTER_BANNER_LOGO_URL = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/logo/image/logo.png";
        public static readonly string DARK_DONATE_LOGO_URL = "https://gany-content-145505076425.s3.amazonaws.com/message-content/image/dark-donate-logo.png";
        public static readonly string LIGHT_DONATE_LOGO_URL = "https://gany-content-145505076425.s3.amazonaws.com/message-content/image/light-donate-logo.png";
        public static readonly string DARK_DONATE_IMAGE_URL = "https://gany-content-145505076425.s3.amazonaws.com/message-content/image/dark-donate.png";
        public static readonly string LIGHT_DONATE_IMAGE_URL = "https://gany-content-145505076425.s3.amazonaws.com/message-content/image/light-donate.png";

        public static readonly string SUPPORT_EMAIL = "Support@GoGiveAnywhere.com";
        public static readonly string EMAIL_TRACKING_ID = "email_tracking_id";

        public static readonly string PRIMARY_COLOR_PURPLE = "#502488";
        public static readonly string PRIMARY_COLOR_GREEN = "#3AB04C";
        public static readonly string PRIMARY_COLOR_WHITE = "#FFFFFF";
        public static readonly string PRIMARY_COLOR_BLACK = "#000000";

        private static List<NameValue>? _cognitoSettings = null;
        private static List<DataSource>? _dataSourceSettings = null;
        private static List<NameValue>? _locationServiceSettings = null;
        private static Dictionary<string, AIServiceProvider>? _aiServiceProviders = null;


        private static readonly ConcurrentDictionary<
            string,
            Dictionary<string, ServiceProvider>>
            SearchServiceProvidersByRunway =
                new(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> EncryptedCognitoSettingNames =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "app_id",
                "app_secret",
                "web_app_id",
                "web_app_secret"
            };

        protected static Hashtable? GetConfig(
            ILambdaContext? context, string? runwayOverride = null)
        {
            try
            {
                string fullAlias = AWSBaseClass.GetFullAlias(context);
                string environment = AWSBaseClass.GetAlias(context);
                string app = AWSBaseClass.GetAliasApp(context, APP_NAME);
                if (!string.IsNullOrWhiteSpace(runwayOverride))
                {
                    string[] aliasParts = runwayOverride.Trim().Split('_', 2);
                    if (aliasParts.Length != 2 || aliasParts.Any(string.IsNullOrWhiteSpace))
                        throw new InvalidOperationException("POD configuration runway must use app_environment format.");
                    fullAlias = runwayOverride.Trim();
                    app = aliasParts[0];
                    environment = aliasParts[1];
                }
                string cacheKey =
                    MemcachedStore.GetCacheKey(
                        MemcachedStore.APP_CONFIG_SETTINGS_FORMAT_KEY,
                        fullAlias);

                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"AppConfigSettings.GetConfig.start app={app} environment={environment} full_alias={fullAlias}");

                Hashtable? config =
                    MemcachedStore.Get<Hashtable>(
                        cacheKey,
                        context);

                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"AppConfigSettings.GetConfig.cache_result hit={config != null}");

                if (config != null)
                {
#if DEBUG

                    Logger.Info(
                        $"GetConfig: Cache hit. Keys=[{GetConfigKeys(config)}]",
                        context);
#endif

                    return config;
                }

#if DEBUG

                Logger.Info(
                    $"GetConfig: Cache miss. " +
                    $"App='{app}', Environment='{environment}', " +
                    $"FullAlias='{fullAlias}'",
                    context);
#endif

                var configStore =
                    new ConfigStore(
                        app,
                        environment,
                        context);

                config =
                    configStore.AppSettings?.Settings;

                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"AppConfigSettings.GetConfig.config_store_result found={config != null} count={config?.Count ?? 0}");

                if (config == null)
                {
                    Logger.Error(
                        "AppConfigSettings::GetConfig",
                        $"Configuration settings were not found. " +
                        $"App='{app}', Environment='{environment}', " +
                        $"FullAlias='{fullAlias}'",
                        context);

                    return null;
                }

#if DEBUG

                Logger.Info(
                    $"GetConfig: Loaded configuration. " +
                    $"Keys=[{GetConfigKeys(config)}]",
                    context);
#endif

                MemcachedStore.AddOrUpdate(
                    cacheKey,
                    config,
                    context);

                LambdaEnvironment.LogBootstrapDiagnostic(
                    context,
                    $"AppConfigSettings.GetConfig.end count={config.Count}");

                return config;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(
                    "AppConfigSettings::GetConfig",
                    ex.ToString(),
                    context);

                throw ResponseStatusFactory.BadRequest(
                    $"Unable to load application configuration: {ex.Message}");
            }
        }

        protected static Hashtable? GetConfig(
            string runway)
        {
            if (string.IsNullOrWhiteSpace(runway))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Runway is required.");
            }

            try
            {
                string normalizedRunway =
                    runway.Trim();

                string[] parts =
                    normalizedRunway.Split(
                        '_',
                        2,
                        StringSplitOptions.TrimEntries);

                if (parts.Any(string.IsNullOrWhiteSpace))
                {
                    throw ResponseStatusFactory.BadRequest(
                        $"Invalid runway format: '{normalizedRunway}'.");
                }

                string app =
                    parts.Length == 2
                        ? parts[0]
                        : APP_NAME;

                string environment =
                    parts.Length == 2
                        ? parts[1]
                        : parts[0];

                string cacheKey =
                    MemcachedStore.GetCacheKey(
                        MemcachedStore.APP_CONFIG_SETTINGS_FORMAT_KEY,
                        normalizedRunway);

                LambdaEnvironment.LogBootstrapDiagnostic(
                    null,
                    $"AppConfigSettings.GetConfigRunway.start runway={normalizedRunway} app={app} environment={environment}");

                Hashtable? config =
                    MemcachedStore.Get<Hashtable>(
                        cacheKey,
                        null);

                LambdaEnvironment.LogBootstrapDiagnostic(
                    null,
                    $"AppConfigSettings.GetConfigRunway.cache_result runway={normalizedRunway} hit={config != null}");

                if (config != null)
                {
#if DEBUG

                    Logger.Info(
                        $"GetConfig: Cache hit. " +
                        $"Runway='{normalizedRunway}', " +
                        $"Keys=[{GetConfigKeys(config)}]",
                        null);
#endif

                    return config;
                }

#if DEBUG

                Logger.Info(
                    $"GetConfig: Cache miss. " +
                    $"Runway='{normalizedRunway}', " +
                    $"App='{app}', Environment='{environment}'",
                    null);
#endif

                var configStore =
                    new ConfigStore(
                        app,
                        environment,
                        null);

                config =
                    configStore.AppSettings?.Settings;

                LambdaEnvironment.LogBootstrapDiagnostic(
                    null,
                    $"AppConfigSettings.GetConfigRunway.config_store_result runway={normalizedRunway} found={config != null} count={config?.Count ?? 0}");

                if (config == null)
                {
                    Logger.Error(
                        "AppConfigSettings::GetConfig",
                        $"Configuration settings were not found. " +
                        $"Runway='{normalizedRunway}', " +
                        $"App='{app}', Environment='{environment}'",
                        null);

                    return null;
                }

#if DEBUG

                Logger.Info(
                    $"GetConfig: Loaded configuration. " +
                    $"Runway='{normalizedRunway}', " +
                    $"Keys=[{GetConfigKeys(config)}]",
                    null);
#endif

                MemcachedStore.AddOrUpdate(
                    cacheKey,
                    config,
                    null);

                LambdaEnvironment.LogBootstrapDiagnostic(
                    null,
                    $"AppConfigSettings.GetConfigRunway.end runway={normalizedRunway} count={config.Count}");

                return config;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(
                    "AppConfigSettings::GetConfig",
                    ex.ToString(),
                    null);

                throw ResponseStatusFactory.BadRequest(
                    $"Unable to load configuration for runway " +
                    $"'{runway}': {ex.Message}");
            }
        }

        protected static async Task UpdateAppConfigAsync(Hashtable htbAppConfig, ILambdaContext? context)
        {
            if (FormatValue.IsNull(htbAppConfig))
            {
                return;
            }

            try
            {
                string alias = AWSBaseClass.GetAlias(context);
                string app = AWSBaseClass.GetAliasApp(context);

                UpdateAppConfigRequest request = new UpdateAppConfigRequest()
                {
                    AppName = app,
                    Environment = alias,
                    Settings = htbAppConfig
                };

                InvokeResponse response = await BaseLambdaClient.InvokeAsync("scanpay_update_app_config", JsonConvert.SerializeObject(request), context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AppConfigSettings::UpdateAppConfigAsync", ex.Message, context);
                throw;
            }
        }

        public static PlatformSettings? GetPlatformSettings(
            ILambdaContext? context)
        {
            try
            {
                return GetSetting<PlatformSettings>(
                    AppConfig.PLATFORM_SETTINGS,
                    context);
            }
            catch (Exception ex) when (
                ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetPlatformSettings",
                    ex.ToString(),
                    context);

                throw;
            }
        }

        public static ApplicationSettings? GetApplicationSettings(
            ILambdaContext? context)
        {
            try
            {
                return GetSetting<ApplicationSettings>(
                    AppConfig.APPLICATION_SETTINGS,
                    context);
            }
            catch (Exception ex) when (
                ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetApplicationSettings",
                    ex.ToString(),
                    context);

                throw;
            }
        }

        /// <summary>
        /// Read rollout controls consistently, bypassing the general three-day cache.
        /// Missing or malformed settings fail closed; Lambda environment flags are not used.
        /// </summary>
        public static EmailEditorProposalSettings GetEmailEditorProposalSettings(ILambdaContext context)
        {
            string environment = AWSBaseClass.GetAlias(context);
            if (environment != "dev") return new EmailEditorProposalSettings();

            string app = AWSBaseClass.GetAliasApp(context, APP_NAME);
            var config = ConfigStore.GetAppConfig(app, environment, context, consistentRead: true);
            return ParseEmailEditorProposalSettings(config?.AppSettings);
        }

        public static EmailEditorProposalSettings ParseEmailEditorProposalSettings(string? appSettings)
        {
            if (string.IsNullOrWhiteSpace(appSettings)) return new EmailEditorProposalSettings();
            try
            {
                var settings = JsonConvert.DeserializeObject<Hashtable>(appSettings);
                return DeserializeSetting<ApplicationSettings>(settings, AppConfig.APPLICATION_SETTINGS)
                    ?.EmailEditorProposals ?? new EmailEditorProposalSettings();
            }
            catch (JsonException)
            {
                return new EmailEditorProposalSettings();
            }
        }

        // AppConfig is scoped by the invoking Lambda alias (development/dev/prod).
        // Retain the Lambda environment variable for deployments without this setting.
        public static string GetMarketingJobTable(ILambdaContext? context)
        {
            string? configured = GetApplicationSettings(context)?.MarketingJobTable;
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.Trim();

            string? legacy = System.Environment.GetEnvironmentVariable("MARKETING_JOB_TABLE");
            if (!string.IsNullOrWhiteSpace(legacy))
                return legacy.Trim();

            throw new InvalidOperationException(
                "Set application_settings.marketing_job_table in AppConfig or MARKETING_JOB_TABLE in the Lambda environment.");
        }

        public static string GetIncidentTable(ILambdaContext? context)
        {
            string? configured = GetApplicationSettings(context)?.IncidentTable;
            if (string.IsNullOrWhiteSpace(configured) && context != null)
            {
                // Direct AppConfig updates can leave an older alias-scoped cache entry.
                string cacheKey = MemcachedStore.GetCacheKey(
                    MemcachedStore.APP_CONFIG_SETTINGS_FORMAT_KEY,
                    AWSBaseClass.GetFullAlias(context));
                MemcachedStore.Delete(cacheKey, context);
                configured = GetApplicationSettings(context)?.IncidentTable;
            }
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.Trim();

            string? legacy = System.Environment.GetEnvironmentVariable("INCIDENT_TABLE");
            if (!string.IsNullOrWhiteSpace(legacy))
                return legacy.Trim();

            throw new InvalidOperationException(
                "Set application_settings.incident_table in AppConfig or INCIDENT_TABLE in the Lambda environment.");
        }

        public static async Task SetApplicationSettingsAsync(
            ApplicationSettings settings,
            ILambdaContext? context)
        {
            try
            {
                await SetSettingAsync(
                    AppConfig.APPLICATION_SETTINGS,
                    settings,
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::SetApplicationSettingsAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        private static T? GetSetting<T>(
            string key,
            ILambdaContext? context)
        {
            Hashtable? config =
                GetConfig(context);

            return DeserializeSetting<T>(
                config,
                key);
        }


        private static async Task SetSettingAsync<T>(
            string key,
            T settings,
            ILambdaContext? context)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            ArgumentNullException.ThrowIfNull(settings);

            Hashtable config =
                GetConfig(context)
                ?? throw ResponseStatusFactory.BadRequest(
                    "Application configuration was not found.");

            config[key] =
                settings;

            await UpdateAppConfigAsync(
                config,
                context);

            string fullAlias =
                AWSBaseClass.GetFullAlias(context);

            string cacheKey =
                MemcachedStore.GetCacheKey(
                    MemcachedStore.APP_CONFIG_SETTINGS_FORMAT_KEY,
                    fullAlias);

            MemcachedStore.AddOrUpdate(
                cacheKey,
                config,
                context);
        }


        public static async Task SetPlatformSettingsAsync(
            PlatformSettings settings,
            ILambdaContext? context)
        {
            try
            {
                await SetSettingAsync(
                    AppConfig.PLATFORM_SETTINGS,
                    settings,
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::SetPlatformSettingsAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        protected static async Task<List<DataModel.Model.Processor>> DecryptAsync(List<DataModel.Model.Processor> processors, ILambdaContext? context)
        {
            List<DataModel.Model.Processor> decryptedProcessors = new List<DataModel.Model.Processor>(processors);
            foreach (DataModel.Model.Processor processor in decryptedProcessors)
            {
                if (FormatValue.NotEmptyValue(processor.Credentials.Key))
                {
                    // decrypt it 
                    processor.Credentials.Key = await DataOperation.DecryptDataAsync(processor.Credentials.Key, "", context);
                }

                if (FormatValue.NotEmptyValue(processor.Credentials.Phrase))
                {
                    // decrypt it 
                    processor.Credentials.Phrase = await DataOperation.DecryptDataAsync(processor.Credentials.Phrase, "", context);
                }

                if (FormatValue.NotEmptyValue(processor.Credentials.Secret))
                {
                    // decrypt it 
                    processor.Credentials.Secret = await DataOperation.DecryptDataAsync(processor.Credentials.Secret, "", context);
                }
            }

            return decryptedProcessors;
        }

        public static async Task<ProcessorSettings?> GetProcessorSettingsAsync(
            ILambdaContext? context)
        {
            try
            {
                ProcessorSettings? settings =
                    GetSetting<ProcessorSettings>(
                        AppConfig.PROCESSOR_SETTINGS,
                        context);

                if (settings == null)
                    return null;

                // GetConfig is already cached by full app/environment alias. Never
                // cache decrypted credentials in a process-wide singleton: one warm
                // Lambda process may serve different aliases. Clone before decryption
                // so the shared configuration retains its encrypted values.
                settings = JsonConvert.DeserializeObject<ProcessorSettings>(
                    JsonConvert.SerializeObject(settings))!;
                settings.Processors =
                    await DecryptAsync(
                        settings.Processors,
                        context);

                return settings;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetProcessorSettingsAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        private static void DumpHashtable(Hashtable htbl, ILambdaContext? context)
        {
            Logger.LogLine($"DumpHashtable", context);
            foreach (string key in htbl.Keys)
            {
                Logger.LogLine($"Key={key} | Value={htbl[key]}", context);
            }
        }

        public static async Task<List<NameValue>> GetCognitoSettingsAsync(
            ILambdaContext? context)
        {
            try
            {
                if (_cognitoSettings != null)
                    return _cognitoSettings;

                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                List<NameValue>? cognitoSettings =
                    cloudSettings?.AWS?.CognitoSettings;

                if (cognitoSettings == null)
                    return new List<NameValue>();

                foreach (NameValue setting in cognitoSettings)
                {
                    if (setting == null ||
                        !EncryptedCognitoSettingNames.Contains(setting.Name))
                    {
                        continue;
                    }

                    setting.Value =
                        await DataOperation.DecryptDataAsync(
                            setting.Value,
                            string.Empty,
                            context);
                }

                _cognitoSettings = cognitoSettings;

                return _cognitoSettings;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetCognitoSettingsAsync",
                    ex.Message,
                    context);

                throw;
            }
        }
        public static async Task<List<NameValue>?> GetLocationServiceSettingsAsync(
            ILambdaContext? context)
        {
            try
            {
                if (_locationServiceSettings != null)
                    return _locationServiceSettings;

                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                List<NameValue>? locationSettings =
                    cloudSettings?.LocationServices;

                if (locationSettings == null)
                    return null;

                foreach (NameValue service in locationSettings)
                {
                    if (service == null ||
                        FormatValue.EmptyValue(service.Value))
                    {
                        continue;
                    }

                    service.Value =
                        await DataOperation.DecryptDataAsync(
                            service.Value,
                            string.Empty,
                            context);
                }

                _locationServiceSettings = locationSettings;

                return _locationServiceSettings;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetLocationServiceSettingsAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        public static PrintOnDemandPublishingResources GetPrintOnDemandPublishingResources(ILambdaContext context)
        {
            string environment = AWSBaseClass.GetAlias(context);
            string scope = AWSBaseClass.GetAliasApp(context, APP_NAME) + "_" + environment;
            var cloud = DeserializeSetting<CloudServicesSettings>(GetConfig(context, scope), AppConfig.CLOUD_SERVICES);
            var resources = cloud?.PrintOnDemand?.PublishingResources
                ?? throw new InvalidOperationException("POD publishing resources are not configured.");
            resources.Validate(scope, environment);
            return resources;
        }

        public static async Task<Dictionary<string, PrintOnDemandProviderSettings>> GetPrintOnDemandProvidersAsync(
            string accountID, ILambdaContext? context, string? runway = null, bool forPublishing = false)
        {
            // Reuse the platform cache/invalidation; do not keep a second static cache of decrypted tokens.
            var cloud = DeserializeSetting<CloudServicesSettings>(GetConfig(context, runway), AppConfig.CLOUD_SERVICES);
            var settings = cloud?.PrintOnDemand ?? new PrintOnDemandSettings();
            return await settings.ResolveAccountAsync(accountID,
                token => DataOperation.DecryptDataAsync(token, string.Empty, context), forPublishing);
        }

        public static async Task<Dictionary<string, AIServiceProvider>?> GetAIServiceProvidersAsync(
            ILambdaContext? context)
        {
            try
            {
                if (_aiServiceProviders != null)
                    return _aiServiceProviders;

                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                Dictionary<string, AIServiceProvider>? providers =
                    cloudSettings?.AIServiceProviders;

                if (providers == null)
                    return null;

                foreach (AIServiceProvider provider in providers.Values)
                {
                    if (provider == null ||
                        FormatValue.EmptyValue(provider.SecretKey))
                    {
                        continue;
                    }

                    provider.SecretKey =
                        await DataOperation.DecryptDataAsync(
                            provider.SecretKey,
                            string.Empty,
                            context);
                }

                _aiServiceProviders = providers;

                return _aiServiceProviders;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetAIServiceProvidersAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        public static async Task<Dictionary<string, SocialServiceProvider>?> GetSocialServiceProvidersAsync(
            ILambdaContext? context)
        {
            try
            {
                // Use the shared configuration cache so invalidation reaches warm Lambdas.

                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                Dictionary<string, SocialServiceProvider>? providers =
                    cloudSettings?.SocialServiceProviders;

                if (providers == null)
                    return null;

                foreach (SocialServiceProvider provider in providers.Values)
                {
                    if (provider != null &&
                        LooksEncrypted(provider.ClientID))
                    {
                        provider.ClientID =
                            await DataOperation.DecryptDataAsync(
                                provider.ClientID,
                                string.Empty,
                                context);
                    }

                    if (provider == null ||
                        !LooksEncrypted(provider.ClientSecret))
                    {
                        continue;
                    }

                    provider.ClientSecret =
                        await DataOperation.DecryptDataAsync(
                            provider.ClientSecret,
                            string.Empty,
                            context);
                }

                return providers;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetSocialServiceProvidersAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        private static bool LooksEncrypted(
            string value)
        {
            return FormatValue.NotEmptyValue(value) &&
                   value.StartsWith(
                       "ARAA",
                       StringComparison.Ordinal);
        }


        public static Task<Dictionary<string, ServiceProvider>?>
            GetSearchServiceProvidersAsync(
                ILambdaContext? context)
        {
            string runway =
                AWSBaseClass.GetFullAlias(context);

            return GetSearchServiceProvidersInternalAsync(
                runway,
                context);
        }

        public static Task<Dictionary<string, ServiceProvider>?>
            GetSearchServiceProvidersAsync(
                string runway)
        {
            return GetSearchServiceProvidersInternalAsync(
                runway,
                null);
        }

        private static async Task<Dictionary<string, ServiceProvider>?>
            GetSearchServiceProvidersInternalAsync(
                string runway,
                ILambdaContext? context)
        {
            if (string.IsNullOrWhiteSpace(runway))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Runway is required.");
            }

            string normalizedRunway =
                runway.Trim();

            try
            {
                if (SearchServiceProvidersByRunway.TryGetValue(
                        normalizedRunway,
                        out Dictionary<string, ServiceProvider>? cached))
                {
                    return cached;
                }

                CloudServicesSettings? cloudSettings =
                    context != null
                        ? GetSetting<CloudServicesSettings>(
                            AppConfig.CLOUD_SERVICES,
                            context)
                        : GetSetting<CloudServicesSettings>(
                            AppConfig.CLOUD_SERVICES,
                            normalizedRunway);

                Dictionary<string, ServiceProvider>? providers =
                    cloudSettings?.SearchServiceProviders;

                if (providers == null)
                {
                    return null;
                }

                foreach (ServiceProvider provider in providers.Values)
                {
                    if (provider == null ||
                        FormatValue.EmptyValue(provider.SecretKey))
                    {
                        continue;
                    }

                    provider.SecretKey =
                        await DataOperation.DecryptDataAsync(
                            provider.SecretKey,
                            string.Empty,
                            context);
                }

                SearchServiceProvidersByRunway[normalizedRunway] =
                    providers;

                return providers;
            }
            catch (Exception ex) when (
                ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetSearchServiceProvidersAsync",
                    ex.ToString(),
                    context);

                throw;
            }
        }

        private static T? GetSetting<T>(
            string key,
            string runway)
        {
            Hashtable? config =
                GetConfig(runway);

            return DeserializeSetting<T>(
                config,
                key);
        }

        private static T? DeserializeSetting<T>(
            Hashtable? config,
            string key)
        {
            if (config == null ||
                string.IsNullOrWhiteSpace(key))
            {
                return default;
            }

            object? value =
                GetConfigValue(
                    config,
                    key);

            if (value == null)
            {
                return default;
            }

            if (value is T typedValue)
            {
                return typedValue;
            }

            if (value is string json)
            {
                if (string.IsNullOrWhiteSpace(json))
                {
                    return default;
                }

                return JsonConvert.DeserializeObject<T>(
                    json);
            }

            string serializedValue =
                JsonConvert.SerializeObject(value);

            return JsonConvert.DeserializeObject<T>(
                serializedValue);
        }

        private static object? GetConfigValue(
            Hashtable config,
            string key)
        {
            if (config.ContainsKey(key))
            {
                return config[key];
            }

            foreach (DictionaryEntry entry in config)
            {
                if (string.Equals(
                        entry.Key?.ToString(),
                        key,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return entry.Value;
                }
            }

            return null;
        }

        private static string GetConfigKeys(
            Hashtable config)
        {
            return string.Join(
                ", ",
                config.Keys
                    .Cast<object>()
                    .Select(key => key.ToString())
                    .Where(key =>
                        !string.IsNullOrWhiteSpace(key)));
        }

        public static async Task<List<DataSource>?>
            GetCloudDataSourcesSettingsAsync(
                ILambdaContext? context)
        {
            try
            {
                if (_dataSourceSettings != null)
                    return _dataSourceSettings;

                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                List<DataSource>? dataSources =
                    cloudSettings?.AWS?.DataSources;

                if (dataSources == null)
                    return null;

                foreach (DataSource dataSource in dataSources)
                {
                    if (dataSource == null)
                        continue;

                    if (FormatValue.NotEmptyValue(dataSource.AccessKey))
                    {
                        dataSource.AccessKey =
                            await DataOperation.DecryptDataAsync(
                                dataSource.AccessKey,
                                string.Empty,
                                context);
                    }

                    if (FormatValue.NotEmptyValue(dataSource.AccessSecret))
                    {
                        dataSource.AccessSecret =
                            await DataOperation.DecryptDataAsync(
                                dataSource.AccessSecret,
                                string.Empty,
                                context);
                    }
                }

                _dataSourceSettings = dataSources;

                return _dataSourceSettings;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetCloudDataSourcesSettingsAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        public static AccountCredentials? GetDevOpsSettings(
            ILambdaContext? context)
        {
            try
            {
                return GetSetting<AccountCredentials>(
                    AppConfig.DEVOPS,
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetDevOpsSettings",
                    ex.Message,
                    context);

                throw;
            }
        }
        public static QueueSettings? GetQueueSettings(
            ILambdaContext? context)
        {
            try
            {
                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                SQSSettings? sqsSettings =
                    cloudSettings?.AWS?.SQSSettings;

                if (sqsSettings == null)
                    return null;

                Dictionary<string, string> queues =
                    sqsSettings.Queues.ToDictionary(
                        q => q.Name,
                        q => q.Value,
                        StringComparer.OrdinalIgnoreCase);

                string baseUrl = sqsSettings.BaseQueueUrl;

                return new QueueSettings
                {
                    BaseQueueUrl = baseUrl,
                    MessageHandling =
                        $"{baseUrl}{queues["message_queue"]}",
                    Processing =
                        $"{baseUrl}{queues["processing_queue"]}",
                    ProcessAccount =
                        $"{baseUrl}{queues["process_account_queue"]}",
                    ProcessNotification =
                        $"{baseUrl}{queues["process_notification_queue"]}",
                    ProcessPayment =
                        $"{baseUrl}{queues["process_payment_queue"]}",
                    ProcessCRM =
                        $"{baseUrl}{queues["process_crm_queue"]}"
                };
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetQueueSettings",
                    ex.Message,
                    context);

                throw;
            }
        }

        public static SMSSettings? GetSMSSettings(
            ILambdaContext? context)
        {
            try
            {
                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                SMSSettings? smsSettings =
                    cloudSettings?.AWS?.SMSSettings;

                if (smsSettings == null)
                    return null;

                return new SMSSettings
                {
                    TextMessagingPoolID = smsSettings.TextMessagingPoolID,
                    PlatformPoolID = smsSettings.PlatformPoolID
                };
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetSMSSettings",
                    ex.Message,
                    context);

                throw;
            }
        }

        public static async Task<List<DataSourceSetting>>
            GetDataSourceSettingsAsync(
                ILambdaContext? context)
        {
            try
            {
                List<DataSource>? dataSources =
                    await GetCloudDataSourcesSettingsAsync(context);

                return dataSources?
                    .Where(dataSource => dataSource != null)
                    .Select(dataSource => new DataSourceSetting
                    {
                        Name = dataSource.Name,
                        Region = dataSource.Region,
                        AccessKey = dataSource.AccessKey,
                        AccessSecret = dataSource.AccessSecret,
                        Database = dataSource.Database,
                        OutputLocation = dataSource.OutputLocation
                    })
                    .ToList()
                    ?? new List<DataSourceSetting>();
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetDataSourceSettingsAsync",
                    ex.Message,
                    context);

                throw;
            }
        }

        public static List<RelationalDataSourceSetting>
            GetRelationalDataSourceSettings(
                ILambdaContext? context)
        {
            try
            {
                CloudServicesSettings? cloudSettings =
                    GetSetting<CloudServicesSettings>(
                        AppConfig.CLOUD_SERVICES,
                        context);

                List<RelationalDataSource>? dataSources =
                    cloudSettings?.AWS?.RelationalDataSources;

                return dataSources?
                    .Where(dataSource => dataSource != null)
                    .Select(dataSource => new RelationalDataSourceSetting
                    {
                        Name = dataSource.Name,
                        Database = dataSource.Database,
                        Host = dataSource.Host,
                        Password = dataSource.Password,
                        Port = dataSource.Port,
                        Username = dataSource.Username
                    })
                    .ToList()
                    ?? new List<RelationalDataSourceSetting>();
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "AppConfigSettings::GetRelationalDataSourceSettings",
                    ex.Message,
                    context);

                throw;
            }
        }
    }
}
