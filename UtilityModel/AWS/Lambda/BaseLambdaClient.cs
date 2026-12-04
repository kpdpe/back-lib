using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.StepFunctions.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Environment = System.Environment;

namespace ScanPay.Utility.Model
{
    public class LambdaErrorResponse
    {
        [JsonProperty("errorType")]
        public string ErrorType { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessageJson { get; set; }

        [JsonProperty("stackTrace")]
        public List<string> StackTrace { get; set; }

        [JsonIgnore]
        public ErrorDetails ParsedErrorMessage
        {
            get
            {
                try
                {
                    return JsonConvert.DeserializeObject<ErrorDetails>(ErrorMessageJson);
                }
                catch
                {
                    return new ErrorDetails
                    {
                        Status = 500,
                        Message = ErrorMessageJson
                    };
                }
            }
        }
    }

    public class ErrorDetails
    {
        [JsonProperty("Status")]
        public int Status { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }
    }

    public class BaseLambdaClient : AWSBaseClass
    {
        protected BaseLambdaClient()
            : base()
        {
        }

        public BaseLambdaClient(ILambdaContext context)
            : base(context)
        {
        }

        protected static async Task<LambdaClient> GetClientAsync(
            BaseLambdaClient client,
            string countryCode,
            ILambdaContext context)
        {
            AccountCredentials countryCredentials = await client.GetCredentialsAsync(countryCode);
            return LambdaClient.GetInstance(countryCredentials, context);
        }

        protected virtual Task<AccountCredentials> GetCredentialsAsync(string countryCode)
        {
            return Task.FromResult<AccountCredentials>(null);
        }

        public static async Task<InvokeResponse> InvokeAsync(
            string lambdaFunc,
            string payloadJSON,
            ILambdaContext context,
            string countryCode = "us",
            bool useLatestVersion = false)
        {
            string lambdaFuncAlias = lambdaFunc?.Trim() ?? string.Empty;

            try
            {
                if (useLatestVersion)
                {
                    lambdaFuncAlias = BuildLambdaName(lambdaFunc, null);
                }
                else
                {
                    string runwayAlias = RunwayType.TypeToString(RunwayType.Type.Development);
                    string fullAlias = GetFullAlias(context);

                    if (FormatValue.NotEmptyValue(fullAlias))
                    {
                        runwayAlias = fullAlias;
                    }

                    lambdaFuncAlias = BuildLambdaName(lambdaFunc, runwayAlias);
                }

                Logger.Info($"Invoking Lambda: {lambdaFuncAlias}", context);

                LambdaClient client = await GetClientAsync(new BaseLambdaClient(context), countryCode, context);
                if (FormatValue.IsNull(client))
                {
                    throw ResponseStatusFactory.Failed("Unable to create Lambda client.");
                }

                InvokeResponse response = await client.InvokeAsync(lambdaFuncAlias, payloadJSON);
                ThrowNotOkResponse(response);

                return response;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseLambdaClient::InvokeAsync - lambdaFunc={lambdaFuncAlias}", ex, context);
                throw;
            }
        }

        public static async Task<InvokeResponse> InvokeAliasAsync(
            string lambdaFunc,
            string payloadJSON,
            string alias,
            ILambdaContext context,
            string countryCode = "us")
        {
            string lambdaFuncAlias = BuildLambdaName(lambdaFunc, alias);

            try
            {
                Logger.Info($"Invoking Lambda: {lambdaFuncAlias}", context);

                LambdaClient client = await GetClientAsync(new BaseLambdaClient(context), countryCode, context);
                if (FormatValue.IsNull(client))
                {
                    throw ResponseStatusFactory.Failed("Unable to create Lambda client.");
                }

                InvokeResponse response = await client.InvokeAsync(lambdaFuncAlias, payloadJSON);
                ThrowNotOkResponse(response);

                return response;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseLambdaClient::InvokeAliasAsync - lambdaFunc={lambdaFuncAlias}", ex, context);
                throw;
            }
        }

        public async Task<StartExecutionResponse> InvokeStepFunctionAsync(
            string stepFuncName,
            string payloadJSON,
            string countryCode = "us")
        {
            try
            {
                LambdaClient client = await GetClientAsync(this, countryCode, _context);
                if (FormatValue.IsNull(client))
                {
                    throw ResponseStatusFactory.Failed("Unable to create Lambda client.");
                }

                return await client.InvokeStepFunctionAsync(stepFuncName, payloadJSON);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("BaseLambdaClient::InvokeStepFunctionAsync", ex, _context);
                throw;
            }
        }

        private static string BuildLambdaName(string function, string alias)
        {
            function = (function ?? string.Empty).Trim().TrimEnd(':');
            alias = (alias ?? string.Empty).Trim().Trim(':');

            if (string.IsNullOrWhiteSpace(function))
            {
                throw ResponseStatusFactory.BadRequest("Function name is required.");
            }

            return string.IsNullOrWhiteSpace(alias)
                ? function
                : $"{function}:{alias}";
        }

        public static string MemoryStreamToString(MemoryStream stream, bool replaceDoubleBackslashes = false)
        {
            if (stream == null)
            {
                return string.Empty;
            }

            string response;
            using (StreamReader sr = new StreamReader(stream))
            {
                response = sr.ReadToEnd();
            }

            response = response.TrimStart('\"').TrimEnd('\"');

            if (replaceDoubleBackslashes)
            {
                response = response.Replace("\\", "");
            }

            return response;
        }

        public static void ThrowNotOkResponse(InvokeResponse response)
        {
            if (FormatValue.IsNull(response))
            {
                throw ResponseStatusFactory.Failed("Lambda invocation returned no response.");
            }

            if (FormatValue.NotNull(response.FunctionError))
            {
                string payload = MemoryStreamToString(response.Payload, false);

                if (FormatValue.NotEmptyValue(payload))
                {
                    var errorResponse = JsonConvert.DeserializeObject<LambdaErrorResponse>(payload);

                    if (FormatValue.NotNull(errorResponse))
                    {
                        throw ResponseStatusFactory.Failed(
                            errorResponse.ParsedErrorMessage?.Message ?? "Lambda invocation failed.");
                    }

                    throw ResponseStatusFactory.Failed(payload);
                }

                throw ResponseStatusFactory.Failed("Lambda invocation failed.");
            }
        }

        protected async Task<T> ExecAsync<T>(
            ILambdaContext context,
            string operation,
            Func<Task<T>> action,
            object request = null,
            Func<Dictionary<string, string>> dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            if (request is LambdaRequest lambdaRequest && lambdaRequest.SystemPing)
            {
                return default;
            }

            DateTime start = DateTime.UtcNow;
            Logger.Enter(operation, request, context);

            try
            {
                T result = await action();
                LogExecSuccess(operation, result, start, context);
                return result;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                await HandleExecExceptionAsync(
                    context: context,
                    operation: operation,
                    ex: ex,
                    dataFactory: dataFactory,
                    accountID: accountID,
                    correlationID: ResolveCorrelationID(correlationID, context),
                    serviceName: serviceName,
                    shouldLogCritical: true);

                throw;
            }
        }

        protected async Task ExecAsync(
            ILambdaContext context,
            string operation,
            Func<Task> action,
            Func<Dictionary<string, string>> dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            DateTime start = DateTime.UtcNow;
            Logger.Enter(operation, null, context);

            try
            {
                await action();
                LogExecSuccess(operation, null, start, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                await HandleExecExceptionAsync(
                    context: context,
                    operation: operation,
                    ex: ex,
                    dataFactory: dataFactory,
                    accountID: accountID,
                    correlationID: ResolveCorrelationID(correlationID, context),
                    serviceName: serviceName,
                    shouldLogCritical: true);

                throw;
            }
        }

        protected async Task<T> ExecAsync<T>(
            ILambdaContext context,
            string operation,
            Func<Task<T>> action,
            Func<Exception, bool> shouldLogCritical,
            Func<Dictionary<string, string>> dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            DateTime start = DateTime.UtcNow;
            Logger.Enter(operation, null, context);

            try
            {
                T result = await action();
                LogExecSuccess(operation, result, start, context);
                return result;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                await HandleExecExceptionAsync(
                    context: context,
                    operation: operation,
                    ex: ex,
                    dataFactory: dataFactory,
                    accountID: accountID,
                    correlationID: ResolveCorrelationID(correlationID, context),
                    serviceName: serviceName,
                    shouldLogCritical: shouldLogCritical?.Invoke(ex) ?? true);

                throw;
            }
        }

        protected async Task<T> ExecAsync<T>(
            ILambdaContext context,
            string operation,
            Func<Task<T>> action,
            Func<T, Task> onSuccess,
            Func<Dictionary<string, string>> dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            DateTime start = DateTime.UtcNow;
            Logger.Enter(operation, null, context);

            try
            {
                T result = await action();

                if (onSuccess != null)
                {
                    await onSuccess(result);
                }

                LogExecSuccess(operation, result, start, context);
                return result;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                await HandleExecExceptionAsync(
                    context: context,
                    operation: operation,
                    ex: ex,
                    dataFactory: dataFactory,
                    accountID: accountID,
                    correlationID: ResolveCorrelationID(correlationID, context),
                    serviceName: serviceName,
                    shouldLogCritical: true);

                throw;
            }
        }

        protected async Task<T> ExecApiAsync<T>(
            ILambdaContext context,
            string operation,
            Func<Task<T>> action,
            object request = null,
            Func<Dictionary<string, string>> dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            try
            {
                return await ExecAsync(
                    context: context,
                    operation: operation,
                    action: action,
                    request: request,
                    dataFactory: dataFactory,
                    accountID: accountID,
                    correlationID: correlationID,
                    serviceName: serviceName);
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw ResponseStatusFactory.Failed("Internal server error", ex);
            }
        }

        public static async Task<object> ProxyExecApiAsync<TRequest, TResponse>(
            ILambdaContext context,
            string operation,
            JObject request,
            Func<TRequest, Task<TResponse>> action,
            Func<Dictionary<string, string>> dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "",
            Func<Exception, bool> shouldLogCritical = null)
            where TRequest : LambdaRequest, new()
            where TResponse : class
        {
            string corrId = ResolveCorrelationID(correlationID, context);

            DateTime start = DateTime.UtcNow;
            bool proxyMode = IsProxyRequest(request);
            TRequest normalizedRequest = NormalizeRequest<TRequest>(request);

            Logger.Enter(operation, request, context);

            try
            {
                if (normalizedRequest.SystemPing)
                {
                    return CreateSystemPingResponse(proxyMode);
                }

                TResponse result = await action(normalizedRequest);

                LogExecSuccess(operation, result, start, context);

                if (!proxyMode)
                {
                    return result;
                }

                return CreateApiSuccessResponse(result);
            }
            catch (ResponseStatusException ex)
            {
                LogHandledResponseStatus(operation, ex, context);

                bool logCritical = shouldLogCritical?.Invoke(ex) ?? ShouldLogCriticalDefault(ex);
                if (logCritical)
                {
                    await Logger.LogCriticalAsync(
                        caption: $"{operation} failed",
                        ex: ex,
                        context: context,
                        operation: operation,
                        correlationID: corrId,
                        accountID: accountID,
                        serviceName: ResolveServiceName(serviceName),
                        data: dataFactory?.Invoke());
                }

                if (!proxyMode)
                {
                    //DEBT!!!! I am only tracking 400 response so map everything to it for now.  Otherwise, I will need to add for all methods. 
                    ResponseStatus responseStatus = ex.ResponseStatus;
                    responseStatus.Status = 400;
                    throw new Exception(responseStatus.ToJson());
                }

                return ApiGatewayResponseFactory.FromResponseStatus(ex.ResponseStatus);
            }
            catch (Exception ex)
            {
                Logger.Error($"ERROR: {operation}", ex, context);

                bool logCritical = shouldLogCritical?.Invoke(ex) ?? true;
                if (logCritical)
                {
                    await Logger.LogCriticalAsync(
                        caption: $"{operation} failed",
                        ex: ex,
                        context: context,
                        operation: operation,
                        correlationID: corrId,
                        accountID: accountID,
                        serviceName: ResolveServiceName(serviceName),
                        data: dataFactory?.Invoke());
                }

                ResponseStatus status = TryParseResponseStatus(ex, context);
                if (status == null)
                {
                    status = new ResponseStatus(
                        ResponseStatus.StatusCode.FAILED,
                        "Internal server error");
                }

                if (!proxyMode)
                {
                    throw;
                }

                return ApiGatewayResponseFactory.FromResponseStatus(status);
            }
        }

        private static async Task HandleExecExceptionAsync(
            ILambdaContext context,
            string operation,
            Exception ex,
            Func<Dictionary<string, string>> dataFactory,
            string accountID,
            string correlationID,
            string serviceName,
            bool shouldLogCritical)
        {
            string resolvedServiceName = ResolveServiceName(serviceName);

            Logger.Error($"ERROR: {operation}", ex, context);

            if (shouldLogCritical)
            {
                await Logger.LogCriticalAsync(
                    caption: $"{operation} failed",
                    ex: ex,
                    context: context,
                    operation: operation,
                    correlationID: ResolveCorrelationID(correlationID, context),
                    accountID: accountID,
                    serviceName: resolvedServiceName,
                    data: dataFactory?.Invoke());
            }
        }

        private static void LogExecSuccess(
            string operation,
            object result,
            DateTime start,
            ILambdaContext context)
        {
            long duration = (long)(DateTime.UtcNow - start).TotalMilliseconds;

            if (LambdaEnvironment.TimeSpentLoggingEnabled(context))
            {
                Logger.TimeSpent(operation, duration, context);
            }

            Logger.Exit(operation, result, context);
        }

        private static void LogHandledResponseStatus(
            string operation,
            ResponseStatusException ex,
            ILambdaContext context)
        {
            if (ShouldLogCriticalDefault(ex))
            {
                Logger.Error($"ERROR: {operation}", ex, context);
                return;
            }

            Logger.Warn($"{operation}: {ex?.ResponseStatus?.Status}: {ex?.Message}", context);
        }

        private static object CreateSystemPingResponse(bool proxyMode)
        {
            if (!proxyMode)
            {
                return null;
            }

            return new APIGatewayProxyResponse
            {
                StatusCode = 200,
                Headers = ApiGatewayResponseFactory.DefaultHeaders(),
                Body = "",
                IsBase64Encoded = false
            };
        }

        private static ResponseStatus TryParseResponseStatus(Exception ex, ILambdaContext context)
        {
            Logger.Info($"message - {ex.Message}", context);
            if (ex == null || string.IsNullOrWhiteSpace(ex.Message))
            {
                return null;
            }

            try
            {
                Logger.Info($"message - {ex.Message}", context);
                return JsonConvert.DeserializeObject<ResponseStatus>(ex.Message);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static string ResolveCorrelationID(string correlationID, ILambdaContext context)
        {
            return FormatValue.NotEmptyValue(correlationID)
                ? correlationID
                : context?.AwsRequestId ?? Guid.NewGuid().ToString();
        }

        private static string ResolveServiceName(string serviceName)
        {
            return !string.IsNullOrWhiteSpace(serviceName)
                ? serviceName
                : Environment.GetEnvironmentVariable("SERVICE_NAME") ?? string.Empty;
        }

        private static bool ShouldLogCriticalDefault(ResponseStatusException ex)
        {
            if (ex?.ResponseStatus == null)
            {
                return true;
            }

            switch (ex.ResponseStatus.Status)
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

        private static APIGatewayProxyResponse CreateApiSuccessResponse(object result)
        {
            if (result is APIGatewayProxyResponse proxyResponse)
            {
                return proxyResponse;
            }

            if (result is ResponseStatus responseStatus)
            {
                return ApiGatewayResponseFactory.FromResponseStatus(responseStatus);
            }

            if (result is LambdaResponse lambdaResponse)
            {
                return new APIGatewayProxyResponse
                {
                    StatusCode = NormalizeHttpStatusCode(lambdaResponse.Code),
                    Headers = ApiGatewayResponseFactory.DefaultHeaders(),
                    Body = JsonConvert.SerializeObject(lambdaResponse),
                    IsBase64Encoded = false
                };
            }

            return new APIGatewayProxyResponse
            {
                StatusCode = 200,
                Headers = ApiGatewayResponseFactory.DefaultHeaders(),
                Body = JsonConvert.SerializeObject(result),
                IsBase64Encoded = false
            };
        }

        private static int NormalizeHttpStatusCode(long code)
        {
            if (code >= 100 && code <= 599)
            {
                return (int)code;
            }

            return 200;
        }

        public static bool IsProxyRequest(JObject input)
        {
            return input?["requestContext"] != null && input?["httpMethod"] != null;
        }

        public static TRequest NormalizeRequest<TRequest>(JObject request)
            where TRequest : LambdaRequest, new()
        {
            if (request == null)
            {
                return new TRequest();
            }

            if (IsProxyRequest(request))
            {
                var apiRequest = request.ToObject<APIGatewayProxyRequest>();

                if (string.IsNullOrWhiteSpace(apiRequest?.Body))
                {
                    return new TRequest();
                }

                return JsonConvert.DeserializeObject<TRequest>(apiRequest.Body) ?? new TRequest();
            }

            return request.ToObject<TRequest>() ?? new TRequest();
        }

        public static string GetCorrelationID(JObject request, ILambdaContext context)
        {
            try
            {
                if (request != null)
                {
                    if (request["httpMethod"] != null)
                    {
                        var apiRequest = request.ToObject<APIGatewayProxyRequest>();

                        if (apiRequest?.Headers != null &&
                            apiRequest.Headers.TryGetValue("x-correlation-id", out var headerId) &&
                            !string.IsNullOrWhiteSpace(headerId))
                        {
                            return headerId;
                        }

                        if (!string.IsNullOrWhiteSpace(apiRequest?.Body))
                        {
                            var body = JObject.Parse(apiRequest.Body);
                            string id = body?["correlation_id"]?.ToString()
                                     ?? body?["CorrelationID"]?.ToString();

                            if (!string.IsNullOrWhiteSpace(id))
                            {
                                return id;
                            }
                        }
                    }
                    else
                    {
                        string id = request["correlation_id"]?.ToString()
                                 ?? request["CorrelationID"]?.ToString();

                        if (!string.IsNullOrWhiteSpace(id))
                        {
                            return id;
                        }
                    }
                }
            }
            catch
            {
            }

            return ResolveCorrelationID(string.Empty, context);
        }
    }
}