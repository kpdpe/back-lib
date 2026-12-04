using Amazon.Lambda.Core;
using System;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Utility.Model.AWS
{
    public class AWSBaseClass
    {
        protected ILambdaContext? _context;
        protected Logger? _logger;

        protected AWSBaseClass()
        {
        }

        public AWSBaseClass(ILambdaContext? context)
        {
            _context = context;
            _logger = new Logger(context);
        }

        public void LogLine(string message)
        {
            _logger?.LogLine(message);
        }

        public void LogError(string caption, Exception ex)
        {
            _logger?.Error(caption, ex);
        }

        public void LogError(string caption, string message)
        {
            _logger?.Error(caption, message);
        }

        /// <summary>
        /// Legacy helper. Prefer logging in the catch block and then using plain "throw;" there.
        /// Preserves ResponseStatusException, otherwise maps to FAILED.
        /// </summary>
        [Obsolete("Prefer logging in the catch block and then using plain throw;")]
        public void LogErrorAndThrow(
            string caption,
            Exception ex)
        {
            LogError(
                caption,
                ex);

            if (ex is ResponseStatusException)
            {
                throw ex;
            }

            throw ResponseStatusFactory.Failed(
                ex.Message,
                ex);
        }
        
        /// <summary>
                 /// Legacy helper. Prefer logging in the catch block and then using plain "throw;" there.
                 /// Preserves ResponseStatusException, otherwise maps to FAILED.
                 /// </summary>
        [Obsolete("Prefer logging in the catch block and then using plain throw;")]
        public static void LogErrorAndThrow(Exception ex, ILambdaContext context)
        {
            if (ex is ResponseStatusException rse)
            {
                throw rse;
            }

            Logger.Error("Unhandled exception", ex, context);
            throw ResponseStatusFactory.Failed("Internal server error", ex);
        }

        /// <summary>
        /// Legacy helper. Prefer throwing ResponseStatusFactory.BadRequest(message) directly.
        /// </summary>
        [Obsolete("Prefer throwing ResponseStatusFactory.BadRequest(message) directly.")]
        public void LogErrorAndThrow(string caption, string message)
        {
            LogError(caption, message);
            throw ResponseStatusFactory.BadRequest(message);
        }

        /// <summary>
        /// Legacy helper. Prefer throwing ResponseStatusFactory.* directly.
        /// </summary>
        [Obsolete("Prefer throwing ResponseStatusFactory.* directly.")]
        public void LogErrorAndThrow(string caption, ResponseStatus.StatusCode statusCode, string message)
        {
            var ex = new ResponseStatusException(statusCode, message);
            LogError(caption, ex);
            throw ex;
        }

        public void LogTimeSpent(string caption, long milliseconds)
        {
            _logger?.TimeSpent(caption, milliseconds);
        }

        public void DebugTrace(string message)
        {
            LogLine(message);
        }

        public static string GetFullAlias(ILambdaContext? context, string defaultAlias = "")
        {
            string alias = defaultAlias;

            if (FormatValue.EmptyValue(alias))
            {
                alias = RunwayType.TypeToString(RunwayType.Type.Development);
            }

            if (context != null)
            {
                string arnInvokedFunc = context.InvokedFunctionArn;
                if (FormatValue.NotEmptyValue(arnInvokedFunc))
                {
                    string[] parts = arnInvokedFunc.Split(':');
                    if (parts.Length > 7)
                    {
                        alias = parts[7];
                    }
                }
            }

            return alias;
        }

        public static string GetAlias(ILambdaContext? context, string defaultAlias = "")
        {
            string alias = GetFullAlias(context, defaultAlias);
            if (FormatValue.NotEmptyValue(alias))
            {
                // alias format = app_runway
                string[] aliasParts = alias.Split('_');
                if (aliasParts.Length > 1)
                {
                    alias = aliasParts[1];
                }
            }

            return alias;
        }

        public static string GetAliasApp(ILambdaContext? context, string defaultApp = "gany")
        {
            string aliasApp = defaultApp;

            string alias = GetFullAlias(context);
            if (FormatValue.NotEmptyValue(alias))
            {
                // alias format = app_runway
                string[] aliasParts = alias.Split('_');
                if (aliasParts.Length > 1)
                {
                    aliasApp = aliasParts[0];
                }
            }

            return aliasApp;
        }

        public static string GetRegion(ILambdaContext? context, string defaultValue = "us-east-1")
        {
            string region = defaultValue;

            if (context != null)
            {
                string arnInvokedFunc = context.InvokedFunctionArn;
                if (FormatValue.NotEmptyValue(arnInvokedFunc))
                {
                    string[] parts = arnInvokedFunc.Split(':');
                    if (parts.Length > 3)
                    {
                        region = parts[3];
                    }
                }
            }

            return region;
        }

        public static string GetAccountNumber(ILambdaContext? context, string defaultValue = "145505076425")
        {
            string accountNumber = string.Empty;

            if (context != null)
            {
                string arnInvokedFunc = context.InvokedFunctionArn;
                if (FormatValue.NotEmptyValue(arnInvokedFunc))
                {
                    string[] parts = arnInvokedFunc.Split(':');
                    if (parts.Length > 4)
                    {
                        accountNumber = parts[4];
                    }
                }
            }

            if (FormatValue.EmptyValue(accountNumber))
            {
                accountNumber = defaultValue;
            }

            return accountNumber;
        }
    }
}