using Amazon.Lambda.Core;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ScanPay.Utility.Model
{
    /// <summary>
    /// This class provides a centralized way to access environment variables and configuration settings for AWS Lambda functions. 
    /// It supports lazy loading of environment variables, allowing you to initialize them from the Lambda context when needed. 
    /// It also includes properties for common configuration settings like log level, metrics enablement, and cold start detection. 
    /// This design helps ensure that your Lambda functions can easily 
    /// access configuration settings while maintaining flexibility and performance.
    /// 
    /// This class is designed to use EnvironmentVariables from dynamodb and defaults to actual environment variables if not set, 
    /// allowing for dynamic configuration without redeploying the Lambda function.
    /// </summary>
    public static class LambdaEnvironment
    {
        private static EnvironmentVariables? _variables;
        private static bool _isColdStart = true;

        public static void SetEnvironmentVariables(EnvironmentVariables variables)
        {
            _variables = variables ?? new EnvironmentVariables((Dictionary<string, string>?)null);
        }

        // Lazy-load from your existing config/memcached pipeline
        public static void Initialize(ILambdaContext? context)
        {
            if (_variables == null)
            {
                var elapsed = Stopwatch.StartNew();
                LogBootstrapDiagnostic(context, "LambdaEnvironment.Initialize.start");

                try
                {
                    _variables = new EnvironmentVariables(EnvironmentVariables.GetVariables(context));
                }
                finally
                {
                    LogBootstrapDiagnostic(
                        context,
                        $"LambdaEnvironment.Initialize.end elapsed_ms={elapsed.ElapsedMilliseconds} loaded={_variables != null}");
                }
            }
        }

        public static void LogBootstrapDiagnostic(ILambdaContext? context, string message)
        {
            string? disabled =
                System.Environment.GetEnvironmentVariable(
                    "DISABLE_BOOTSTRAP_DIAGNOSTICS");

            if (string.Equals(
                    disabled,
                    "true",
                    StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string text = $"DIAG bootstrap: {message}";

            if (context != null)
            {
                context.Logger.LogLine(text);
                return;
            }

            Console.WriteLine(text);
        }

        private static string? GetValue(string key, string? defaultValue = null)
        {
            if (_variables != null)
            {
                return _variables.Get(key, defaultValue);
            }

            return Environment.GetEnvironmentVariable(key) ?? defaultValue;
        }

        private static bool GetBoolValue(string key, bool defaultValue = false)
        {
            if (_variables != null)
            {
                return _variables.GetBool(key, defaultValue);
            }

            string? envValue = Environment.GetEnvironmentVariable(key);
            return FormatValue.GetBool(envValue, defaultValue);
        }

        private static int GetIntValue(string key, int defaultValue = 0)
        {
            if (_variables != null)
            {
                return _variables.GetInt(key, defaultValue);
            }

            string? envValue = Environment.GetEnvironmentVariable(key);
            if (int.TryParse(envValue, out int value))
            {
                return value;
            }

            return defaultValue;
        }


        public static LogLevel CurrentLogLevel(ILambdaContext? context, string defaultValue="INFO")
        {
            Initialize(context);

            string? raw = GetValue("LOG_LEVEL", defaultValue);
            return Enum.TryParse(raw, true, out LogLevel level)
                ? level
                : LogLevel.INFO;
        }

        public static string? CentralizeLoggingBus(ILambdaContext? context, string defaultValue = "centralize-logging-bus")
        {
            Initialize(context);

            return GetValue("CENTRALIZE_LOGGING_BUS", defaultValue);
        }

        public static string? CentralizeLoggingEventSource(ILambdaContext context, string defaultValue = "giveanywhere.platform")
        {
            Initialize(context);

            return GetValue("CENTRALIZE_LOGGING_EVENT_SOURCE", defaultValue);
        }

        public static bool MetricsEnabled(ILambdaContext? context, bool defaultValue = false)
        {
            Initialize(context);

            return GetBoolValue("ENABLE_METRICS", defaultValue);
        }

        public static bool CriticalEventPublishEnabled(ILambdaContext? context, bool defaultValue = true)
        {
            Initialize(context);

            return GetBoolValue("ENABLE_CRITICAL_EVENT_PUBLISH", defaultValue);
        }

        public static bool VerboseLoggingEnabled(ILambdaContext? context, bool defaultValue = false)
        {
            Initialize(context);

            return GetBoolValue("ENABLE_VERBOSE_LOGGING", defaultValue);
        }

        public static bool RequestPayloadLoggingEnabled(ILambdaContext? context, bool defaultValue = false)
        {
            Initialize(context);

            return GetBoolValue("ENABLE_REQUEST_PAYLOAD_LOGGING", defaultValue);
        }

        public static bool TimeSpentLoggingEnabled(ILambdaContext? context, bool defaultValue = true)
        {
            Initialize(context);

            return GetBoolValue("ENABLE_TIME_SPENT_LOGGING", defaultValue);
        }

        // 1 hour - operational cache policy... like login info, in hours. This is for data that is operational critical and can be cached for short
        // period of time to improve performance, such as token validation results.
        public static int OperationalCachePolicy(ILambdaContext? context, int defaultValue = 1)
        {
            Initialize(context);

            return GetIntValue("OPERATIONAL_CACHE_POLICY", defaultValue);
        }

        // 1 day - object and attributes cache policy, in hours. This is for data that is not operational critical
        // but can be expensive to fetch and compute, such as dashboard data.
        public static int ConfigurationCachePolicy(ILambdaContext? context, int defaultValue = 24)
        {
            Initialize(context);

            return GetIntValue("CONFIGURATION_CACHE_POLICY", defaultValue);
        }

        // 3 days - dashboard related cache policy, in hours. This is for data that is not operational critical
        // but can be expensive to fetch and compute, such as dashboard data.
        public static int ReferenceCachePolicy(ILambdaContext? context, int defaultValue = 72)
        {
            Initialize(context);

            return GetIntValue("REFERENCE_CACHE_POLICY", defaultValue);
        }

        public static bool IsColdStart => _isColdStart;

        public static bool IsDebugEnabled(ILambdaContext? context)
        {
            Initialize(context);

            return CurrentLogLevel(context, "INFO") <= LogLevel.DEBUG;
        }

        public static bool IsInfoEnabled(ILambdaContext? context)
        {
            Initialize(context);

            return CurrentLogLevel(context, "INFO") <= LogLevel.INFO;
        }

        public static bool IsWarnEnabled(ILambdaContext? context)
        {
            Initialize(context);

            return CurrentLogLevel(context, "INFO") <= LogLevel.WARN;
        }

        public static bool IsErrorEnabled(ILambdaContext? context)
        {
            Initialize(context);

            return CurrentLogLevel(context, "INFO") <= LogLevel.ERROR;
        }


        public static void MarkWarm()
        {
            _isColdStart = false;
        }

        public static void LogColdStart(ILambdaContext context)
        {
            if (_isColdStart)
            {
                context.Logger.LogLine("ColdStart=true");
                _isColdStart = false;
            }
            else
            {
                context.Logger.LogLine("ColdStart=false");
            }
        }

        public static bool NonProductionRunway(ILambdaContext context)
        {
            string runway = AWSBaseClass.GetAlias(context);
            return RunwayType.StringToType(runway) != RunwayType.Type.Prod;
        }
    }

    public enum LogLevel
    {
        DEBUG = 0,
        INFO = 1,
        WARN = 2,
        ERROR = 3
    }
}
