using System.Linq;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class Logger
    {
        private readonly ILambdaContext? _context;

        public Logger(ILambdaContext? context)
        {
            _context = context;
        }

        public void LogLine(string message)
        {
            string text = message ?? string.Empty;

            if (_context != null)
            {
                _context.Logger.LogLine(text);
            }
            else
            {
                Console.WriteLine(text);
            }
        }

        public void Debug(string message)
        {
            if (LambdaEnvironment.IsDebugEnabled(_context))
            {
                LogLine($"DEBUG: {message ?? string.Empty}");
            }
        }

        public void Info(string message)
        {
            if (LambdaEnvironment.IsInfoEnabled(_context))
            {
                LogLine($"INFO: {message ?? string.Empty}");
            }
        }

        public void Warn(string message)
        {
            if (LambdaEnvironment.IsWarnEnabled(_context))
            {
                LogLine($"WARN: {message ?? string.Empty}");
            }
        }

        public void Error(string caption, Exception ex)
        {
            LogLine($"ERROR: {caption}: {ex?.ToString() ?? "null"}");
        }

        public void Error(string caption, string message)
        {
            LogLine($"ERROR: {caption}: {message ?? string.Empty}");
        }

        public void TimeSpent(string caption, long milliseconds)
        {
            LogLine($"TIME: {caption}: {milliseconds} ms");
        }

        public void Enter(string operation, object? request = null)
        {
            if (_context == null)
                return;

            if (LambdaEnvironment.RequestPayloadLoggingEnabled(_context) && request != null)
            {
                LogLine($"ENTER {operation} - JSON={SafeSerialize(request)}");
            }
            else
            {
                LogLine($"ENTER {operation}");
            }
        }

        public void Exit(string operation, object? result = null)
        {
            if (_context == null)
                return;

            if (LambdaEnvironment.RequestPayloadLoggingEnabled(_context) && result != null)
            {
                LogLine($"EXIT {operation} - RESULT={SafeSerialize(result)}");
            }
            else
            {
                LogLine($"EXIT {operation}");
            }
        }

        public async Task LogCriticalAsync(
            string caption,
            Exception ex,
            string operation = "",
            string correlationID = "",
            string accountID = "",
            string serviceName = "",
            Dictionary<string, string>? data = null,
            bool? force = null,
            CancellationToken ct = default)
        {
            CriticalLoggingSafety.Log(() => Error(caption, ex));

            try
            {
                if (_context == null)
                    return;

                bool shouldLogCritical = force ?? IsCriticalException(ex);
                if (!shouldLogCritical)
                    return;

                if (!LambdaEnvironment.CriticalEventPublishEnabled(_context))
                    return;

                string runway = AWSBaseClass.GetAlias(_context);

                var evt = new CriticalErrorEvent
                {
                    EventID = Guid.NewGuid().ToString("N"),
                    TimestampUtc = DefaultValue.UtcNow(),
                    Environment = runway ?? string.Empty,
                    ServiceName = serviceName ?? string.Empty,
                    LambdaName = _context.FunctionName ?? string.Empty,
                    AwsRequestID = _context.AwsRequestId ?? string.Empty,
                    Operation = operation ?? string.Empty,
                    ExceptionType = ex?.GetType().FullName ?? "System.Exception",
                    ExceptionMessage = ex?.Message ?? string.Empty,
                    StackTrace = ex?.ToString() ?? string.Empty,
                    CorrelationID = correlationID ?? string.Empty,
                    AccountID = accountID ?? string.Empty,
                    Data = SanitizeData(data)
                };

                evt.CriticalErrorID = "ERR#" + ScanPay.DataModel.Model.CriticalErrorHash.Build(evt);
                if (ex is IClassifiedError classified)
                    evt.ErrorCode = classified.Classification.Code;

                using var budget = CancellationTokenSource.CreateLinkedTokenSource(ct);
                TimeSpan remaining = _context.RemainingTime - TimeSpan.FromMilliseconds(250);
                if (remaining <= TimeSpan.Zero)
                    throw new TimeoutException("Insufficient time to publish critical error.");
                budget.CancelAfter(remaining < TimeSpan.FromSeconds(2) ? remaining : TimeSpan.FromSeconds(2));
                await CentralizeLoggingEventPublisher.PublishAsync(evt, _context, budget.Token);
            }
            catch (Exception publishEx)
            {
                try { LogLine($"CRITICAL_PUBLISH_FAILED type={publishEx.GetType().Name}"); }
                catch { } // Do not recurse or replace the original application error.
            }
        }

        public static void LogLine(string message, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).LogLine(message);
            }
        }

        public static void Debug(string message, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).Debug(message);
            }
        }

        public static void Info(string message, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).Info(message);
            }
        }

        public static void Warn(string message, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).Warn(message);
            }
        }

        public static void Error(string caption, Exception ex, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).Error(caption, ex);
            }
        }

        public static void LogError(string caption, Exception ex, ILambdaContext? context)
        {
            Error(caption, ex, context);
        }

        public static void Error(string caption, string message, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).Error(caption, message);
            }
        }

        public static void LogError(string caption, string message, ILambdaContext? context)
        {
            Error(caption, message, context);
        }

        public static void TimeSpent(string caption, long milliseconds, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).TimeSpent(caption, milliseconds);
            }
        }

        public static void Enter(string operation, object? request, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).Enter(operation, request);
            }
        }

        public static void Exit(string operation, object? result, ILambdaContext? context)
        {
            if (context != null)
            {
                new Logger(context).Exit(operation, result);
            }
        }

        public static Task LogCriticalAsync(
            string caption,
            Exception ex,
            ILambdaContext context,
            string operation = "",
            string correlationID = "",
            string accountID = "",
            string serviceName = "",
            Dictionary<string, string>? data = null,
            bool? force = null,
            CancellationToken ct = default)
        {
            return new Logger(context).LogCriticalAsync(
                caption,
                ex,
                operation,
                correlationID,
                accountID,
                serviceName,
                data,
                force,
                ct);
        }

        private static bool IsCriticalException(Exception ex)
        {
            if (ex is ResponseStatusException rse)
            {
                if (rse.ResponseStatus == null)
                    return true;

                switch (rse.ResponseStatus.Status)
                {
                    case (int)ResponseStatus.StatusCode.BAD_REQUEST:
                    case (int)ResponseStatus.StatusCode.UNAUTHORIZED:
                    case (int)ResponseStatus.StatusCode.FORBIDDEN:
                    case (int)ResponseStatus.StatusCode.NOT_FOUND:
                    case (int)ResponseStatus.StatusCode.CONFLICT:
                    case (int)ResponseStatus.StatusCode.TOO_MANY_REQUESTS:
                        return false;

                    default:
                        return true;
                }
            }

            return true;
        }

        private static string SafeSerialize(object value)
        {
            if (value == null)
                return string.Empty;

            try
            {
                JToken token = value is JToken existing ? existing.DeepClone() : JToken.FromObject(value);
                RedactToken(token);
                return token.ToString(Formatting.None);
            }
            catch
            {
                try
                {
                    return "[Unserializable]";
                }
                catch
                {
                    return "[Unserializable]";
                }
            }
        }

        private static void RedactToken(JToken token)
        {
            if (token == null)
                return;

            if (token.Type == JTokenType.Object)
            {
                foreach (JProperty property in token.Children<JProperty>())
                {
                    if (ShouldRedact(property.Name) || new[] { "additional_info", "additional_information", "additionalinfo", "additionalinformationanswers", "paymentinfojson", "paymentjson", "item_data", "item_data_ext", "body", "file_content", "note", "description", "email", "phone", "address", "first_name", "last_name", "dob" }.Contains(property.Name.ToLowerInvariant()))
                    {
                        property.Value = "[REDACTED]";
                    }
                    else
                    {
                        RedactToken(property.Value);
                    }
                }
            }
            else if (token.Type == JTokenType.Array)
            {
                foreach (JToken child in token.Children())
                {
                    RedactToken(child);
                }
            }
        }

        private static bool ShouldRedact(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            return key.Contains("payment_url", StringComparison.OrdinalIgnoreCase)
                || key.Contains("paynow_url", StringComparison.OrdinalIgnoreCase)
                || key.Contains("token", StringComparison.OrdinalIgnoreCase)
                || key.Contains("secret", StringComparison.OrdinalIgnoreCase)
                || key.Contains("password", StringComparison.OrdinalIgnoreCase)
                || key.Contains("authorization", StringComparison.OrdinalIgnoreCase)
                || key.Contains("access_token", StringComparison.OrdinalIgnoreCase)
                || key.Contains("refresh_token", StringComparison.OrdinalIgnoreCase)
                || key.Contains("id_token", StringComparison.OrdinalIgnoreCase)
                || key.Contains("client_secret", StringComparison.OrdinalIgnoreCase)
                || key.Contains("pin", StringComparison.OrdinalIgnoreCase)
                || key.Contains("ssn", StringComparison.OrdinalIgnoreCase)
                || key.Contains("routing_number", StringComparison.OrdinalIgnoreCase)
                || key.Contains("account_number", StringComparison.OrdinalIgnoreCase)
                || key.Contains("card_number", StringComparison.OrdinalIgnoreCase)
                || key.Contains("cvc", StringComparison.OrdinalIgnoreCase)
                || key.Contains("cvv", StringComparison.OrdinalIgnoreCase)
                || key.Contains("security_code", StringComparison.OrdinalIgnoreCase);
        }

        private static Dictionary<string, string> SanitizeData(Dictionary<string, string>? data)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (data == null)
                return result;

            foreach (var kv in data)
            {
                string key = kv.Key ?? string.Empty;
                string value = kv.Value ?? string.Empty;

                result[key] = ShouldRedact(key) ? "[REDACTED]" : value;
            }

            return result;
        }
    }
}
