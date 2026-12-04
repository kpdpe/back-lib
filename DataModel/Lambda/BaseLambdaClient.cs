using Amazon.DynamoDBv2;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.StepFunctions.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using ServiceStack.Script;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Environment = System.Environment;

namespace ScanPay.DataModel.Model
{
    public class LambdaErrorResponse
    {
        [JsonProperty("errorType")]
        public string ErrorType { get; set; } = "";

        [JsonProperty("errorMessage")]
        public string ErrorMessageJson { get; set; } = "";

        [JsonProperty("stackTrace")]
        public List<string> StackTrace { get; set; } = new();

        [JsonIgnore]
        public ErrorDetails? ParsedErrorMessage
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
        public string Message { get; set; } = "";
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

        protected static async Task<LambdaClient?> GetClientAsync(
            BaseLambdaClient client,
            string countryCode,
            ILambdaContext? context)
        {
            AccountCredentials? countryCredentials = await client.GetCredentialsAsync(countryCode);
            return LambdaClient.GetInstance(countryCredentials, context);
        }

        protected virtual Task<AccountCredentials?> GetCredentialsAsync(
            string countryCode)
        {
            return Task.FromResult<AccountCredentials?>(null);
        }

        public static async Task<InvokeResponse> InvokeAsync(
            string lambdaFunc,
            string payloadJSON,
            ILambdaContext? context,
            string countryCode = "us",
            bool useLatestVersion = false)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(lambdaFunc);
            ArgumentNullException.ThrowIfNull(payloadJSON);
            ArgumentNullException.ThrowIfNull(context);

            string lambdaFuncAlias =
                lambdaFunc.Trim();

            try
            {
                if (useLatestVersion)
                {
                    lambdaFuncAlias =
                        BuildLambdaName(
                            lambdaFunc,
                            null);
                }
                else
                {
                    string runwayAlias =
                        RunwayType.TypeToString(
                            RunwayType.Type.Development);

                    string? fullAlias =
                        GetFullAlias(context);

                    if (!string.IsNullOrWhiteSpace(fullAlias))
                    {
                        runwayAlias =
                            fullAlias;
                    }

                    lambdaFuncAlias =
                        BuildLambdaName(
                            lambdaFunc,
                            runwayAlias);
                }

                Logger.Info(
                    $"Invoking Lambda: {lambdaFuncAlias}",
                    context);

                LambdaClient? client =
                    await GetClientAsync(
                        new BaseLambdaClient(context),
                        countryCode,
                        context);

                if (client == null)
                {
                    throw ResponseStatusFactory.Failed(
                        "Unable to create Lambda client.");
                }

                InvokeResponse? response =
                    await client.InvokeAsync(
                        lambdaFuncAlias,
                        payloadJSON);

                if (response == null)
                {
                    throw ResponseStatusFactory.Failed(
                        $"Lambda invocation returned no response. Function={lambdaFuncAlias}");
                }

                ThrowNotOkResponse(response);

                return response;
            }
            catch (Exception ex) when (
                ex is not ResponseStatusException)
            {
                Logger.Error(
                    $"BaseLambdaClient::InvokeAsync - lambdaFunc={lambdaFuncAlias}",
                    ex,
                    context);

                throw;
            }
        }
        public static async Task<InvokeResponse?> InvokeAliasAsync(
            string lambdaFunc,
            string payloadJSON,
            string alias,
            ILambdaContext context,
            string countryCode = "us")
        {
            string lambdaFuncAlias = BuildLambdaName(lambdaFunc, alias);

            try
            {
                InvokeResponse? response = null;

                Logger.Info($"Invoking Lambda: {lambdaFuncAlias}", context);

                LambdaClient? client = await GetClientAsync(new BaseLambdaClient(context), countryCode, context);
                if (client != null)
                {
                    response = await client.InvokeAsync(lambdaFuncAlias, payloadJSON);
                    ThrowNotOkResponse(response);
                }
                else
                {
                    throw ResponseStatusFactory.Failed("Unable to create Lambda client.");
                }

                return response;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseLambdaClient::InvokeAliasAsync - lambdaFunc={lambdaFuncAlias}", ex, context);
                throw;
            }
        }

        public async Task<StartExecutionResponse?> InvokeStepFunctionAsync(
            string stepFuncName,
            string payloadJSON,
            string countryCode = "us")
        {
            try
            {
                LambdaClient? client = await GetClientAsync(this, countryCode, _context);
                if (client == null)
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

        private static string BuildLambdaName(
            string function,
            string? alias)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(function);

            function = function
                .Trim()
                .TrimEnd(':');

            alias = alias?
                .Trim()
                .Trim(':');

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

        public static void ThrowNotOkResponse(InvokeResponse? response)
        {
            if (response == null)
            {
                throw ResponseStatusFactory.Failed("Lambda invocation returned no response.");
            }

            if (FormatValue.NotNull(response.FunctionError))
            {
                string payload = MemoryStreamToString(response.Payload, false);

                if (FormatValue.NotEmptyValue(payload))
                {
                    var errorResponse = JsonConvert.DeserializeObject<LambdaErrorResponse>(payload);

                    if (errorResponse != null)
                    {
                        throw ResponseStatusFactory.Failed(
                            errorResponse.ParsedErrorMessage?.Message ?? "Lambda invocation failed.");
                    }

                    throw ResponseStatusFactory.Failed(payload);
                }

                throw ResponseStatusFactory.Failed("Lambda invocation failed.");
            }
        }

        protected async Task<T?> ExecAsync<T>(
            ILambdaContext context,
            string operation,
            Func<Task<T>> action,
            object? request = null,
            Func<Dictionary<string, string>>? dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            if (request is LambdaRequest { SystemPing: true })
                return default;

            DateTime start = DateTime.UtcNow;

            Logger.Enter(
                operation,
                request,
                context);

            try
            {
                var db = new PocoDynamo(
                    new AmazonDynamoDBClient());

                DynamoTableRegistry.RegisterAll(
                    db,
                    context);

                T result = await action();

                LogExecSuccess(
                    operation,
                    result,
                    start,
                    context);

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
                    correlationID: ResolveCorrelationID(
                        correlationID,
                        context),
                    serviceName: serviceName,
                    shouldLogCritical: true);

                throw;
            }
        }

        protected async Task ExecAsync(
            ILambdaContext context,
            string operation,
            Func<Task> action,
            Func<Dictionary<string, string>>? dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            DateTime start = DateTime.UtcNow;

            Logger.Enter(
                operation,
                request: null,
                context);

            try
            {
                await action();

                LogExecSuccess(
                    operation,
                    result: null,
                    start,
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                await HandleExecExceptionAsync(
                    context: context,
                    operation: operation,
                    ex: ex,
                    dataFactory: dataFactory,
                    accountID: accountID,
                    correlationID: ResolveCorrelationID(
                        correlationID,
                        context),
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
            Func<Dictionary<string, string>>? dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            ArgumentNullException.ThrowIfNull(action);
            ArgumentNullException.ThrowIfNull(shouldLogCritical);

            DateTime start = DateTime.UtcNow;

            Logger.Enter(
                operation,
                request: null,
                context);

            try
            {
                T result = await action();

                LogExecSuccess(
                    operation,
                    result,
                    start,
                    context);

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
                    correlationID: ResolveCorrelationID(
                        correlationID,
                        context),
                    serviceName: serviceName,
                    shouldLogCritical: shouldLogCritical(ex));

                throw;
            }
        }

        protected async Task<T> ExecAsync<T>(
            ILambdaContext context,
            string operation,
            Func<Task<T>> action,
            Func<T, Task> onSuccess,
            Func<Dictionary<string, string>>? dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "")
        {
            ArgumentNullException.ThrowIfNull(action);
            ArgumentNullException.ThrowIfNull(onSuccess);

            DateTime start = DateTime.UtcNow;

            Logger.Enter(
                operation,
                request: null,
                context);

            try
            {
                T result = await action();

                await onSuccess(result);

                LogExecSuccess(
                    operation,
                    result,
                    start,
                    context);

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
                    correlationID: ResolveCorrelationID(
                        correlationID,
                        context),
                    serviceName: serviceName,
                    shouldLogCritical: true);

                throw;
            }
        }

        protected async Task<T?> ExecApiAsync<T>(
            ILambdaContext context,
            string operation,
            Func<Task<T?>> action,
            object? request = null,
            Func<Dictionary<string, string>>? dataFactory = null,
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
                throw ResponseStatusFactory.Failed(
                    "Internal server error.",
                    ex);
            }
        }

        public static async Task<object?> ProxyExecApiAsync<TRequest, TResponse>(
            ILambdaContext context,
            string operation,
            JObject request,
            Func<TRequest, Task<TResponse>> action,
            Func<Dictionary<string, string>>? dataFactory = null,
            string accountID = "",
            string correlationID = "",
            string serviceName = "",
            Func<Exception, bool>? shouldLogCritical = null,
            Action<ILambdaContext>? initialize = null)
            where TRequest : LambdaRequest, new()
            where TResponse : class
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(action);

            string correlationId =
                ResolveCorrelationID(
                    correlationID,
                    context);

            string resolvedServiceName =
                ResolveServiceName(serviceName);

            DateTime start = DateTime.UtcNow;
            bool proxyMode = IsProxyRequest(request);

            try
            {
                TRequest normalizedRequest = NormalizeRequest<TRequest>(request);
                CriticalLoggingSafety.Log(() => Logger.Enter(operation, request, context));
                if (normalizedRequest.SystemPing)
                    return CreateSystemPingResponse(proxyMode);

                if (initialize != null)
                {
                    initialize(context);
                }
                else
                {
                    var db = new PocoDynamo(new AmazonDynamoDBClient());
                    DynamoTableRegistry.RegisterAll(db, context);
                }

                TResponse result =
                    await action(normalizedRequest);

                LogExecSuccess(
                    operation,
                    result,
                    start,
                    context);

                return proxyMode
                    ? CreateApiSuccessResponse(result)
                    : result;
            }
            catch (ResponseStatusException ex)
            {
                CriticalLoggingSafety.Log(() => LogHandledResponseStatus(operation, ex, context));

                bool logCritical =
                    CriticalLoggingSafety.Evaluate(shouldLogCritical, ex, ShouldLogCriticalDefault(ex), context);

                if (logCritical)
                {
                    await LogCriticalAsync(
                        operation,
                        ex,
                        context,
                        correlationId,
                        accountID,
                        resolvedServiceName,
                        dataFactory);
                }

                if (proxyMode)
                {
                    return ApiGatewayResponseFactory.FromResponseStatus(
                        ex.ResponseStatus);
                }

                throw CreateNonProxyException(ex.ResponseStatus);
            }
            catch (Exception ex)
            {
                CriticalLoggingSafety.Log(() => Logger.Error($"ERROR: {operation}", ex, context));

                bool logCritical =
                    CriticalLoggingSafety.Evaluate(shouldLogCritical, ex, true, context);

                if (logCritical)
                {
                    await LogCriticalAsync(
                        operation,
                        ex,
                        context,
                        correlationId,
                        accountID,
                        resolvedServiceName,
                        dataFactory);
                }

                if (!proxyMode)
                    throw;

                ResponseStatus status =
                    TryParseResponseStatus(ex, context) ??
                    new ResponseStatus(
                        ResponseStatus.StatusCode.FAILED,
                        "Internal server error");

                return ApiGatewayResponseFactory.FromResponseStatus(
                    status);
            }
        }

        private static Task LogCriticalAsync(
            string operation,
            Exception ex,
            ILambdaContext context,
            string correlationID,
            string accountID,
            string serviceName,
            Func<Dictionary<string, string>>? dataFactory)
        {
            return Logger.LogCriticalAsync(
                caption: $"{operation} failed",
                ex: ex,
                context: context,
                operation: operation,
                correlationID: correlationID,
                accountID: accountID,
                serviceName: serviceName,
                data: CriticalLoggingSafety.Enrich(dataFactory, context),
                force: true);
        }

        private static Exception CreateNonProxyException(
            ResponseStatus? responseStatus)
        {
            ArgumentNullException.ThrowIfNull(responseStatus);

            ResponseStatus mappedStatus =
                JsonConvert.DeserializeObject<ResponseStatus>(
                    responseStatus.ToJson())
                ?? throw new InvalidOperationException(
                    "Failed to clone ResponseStatus.");

            mappedStatus.Status = 400;

            return new Exception(mappedStatus.ToJson());
        }

        private static async Task HandleExecExceptionAsync(
            ILambdaContext context,
            string operation,
            Exception ex,
            Func<Dictionary<string, string>>? dataFactory,
            string accountID,
            string correlationID,
            string serviceName,
            bool shouldLogCritical)
        {
            string resolvedServiceName =
                ResolveServiceName(serviceName);

            Logger.Error(
                $"ERROR: {operation}",
                ex,
                context);

            if (shouldLogCritical)
            {
                await Logger.LogCriticalAsync(
                    caption: $"{operation} failed",
                    ex: ex,
                    context: context,
                    operation: operation,
                    correlationID: ResolveCorrelationID(
                        correlationID,
                        context),
                    accountID: accountID,
                    serviceName: resolvedServiceName,
                    data: dataFactory?.Invoke());
            }
        }
        private static void LogExecSuccess(
            string operation,
            object? result,
            DateTime start,
            ILambdaContext context)
        {
            long duration = (long)(DateTime.UtcNow - start).TotalMilliseconds;

            if (LambdaEnvironment.TimeSpentLoggingEnabled(context))
            {
                Logger.TimeSpent(
                    operation,
                    duration,
                    context);
            }

            Logger.Exit(
                operation,
                result,
                context);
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

        private static object? CreateSystemPingResponse(
            bool proxyMode)
        {
            if (!proxyMode)
                return null;

            return new APIGatewayProxyResponse
            {
                StatusCode = 200,
                Headers = ApiGatewayResponseFactory.DefaultHeaders(),
                Body = string.Empty,
                IsBase64Encoded = false
            };
        }

        private static ResponseStatus? TryParseResponseStatus(
            Exception? ex,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(ex?.Message))
                return null;

            try
            {
                return JsonConvert.DeserializeObject<ResponseStatus>(
                    ex.Message);
            }
            catch (JsonException jsonEx)
            {
                Logger.Info(
                    $"Unable to parse ResponseStatus: {jsonEx.Message}",
                    context);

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

        private static JObject OrganizationParameters(JObject? values)
        {
            var identities = new JObject();
            if (values is null) return identities;
            foreach (JProperty property in values.Properties())
            {
                string key = property.Name.Replace("_", "").Replace("-", "").ToLowerInvariant();
                // Do not introduce query/header fallbacks for trusted actor IDs,
                // system flags, authorization fields or other request controls.
                if (key == "organizationid" || key == "accountid")
                    identities[property.Name] = property.Value.DeepClone();
            }
            return identities;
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

                string? body = apiRequest?.Body;
                if (apiRequest?.IsBase64Encoded == true && !string.IsNullOrWhiteSpace(body))
                {
                    body = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(body));
                }

                TRequest normalized = string.IsNullOrWhiteSpace(body)
                    ? new TRequest()
                    : JsonConvert.DeserializeObject<TRequest>(body) ?? new TRequest();

                // Proxy GETs have no body. Restore named path/query fields without
                // inventing AccountID/OrganizationID aliases or trusting headers.
                // Existing body values (including an acting staff account) remain intact.
                var parameters = new JObject
                {
                    ["pathParameters"] = OrganizationParameters(request["pathParameters"] as JObject),
                    ["queryStringParameters"] = OrganizationParameters(request["queryStringParameters"] as JObject),
                    ["body"] = body
                };
                return LambdaRequestHydrator.ApplyProxyFallbacks(parameters, normalized);
            }

            // Mapped/in-process requests retain their existing fields; annotated
            // organization aliases also work without an API Gateway envelope.
            var directValues = new JObject { ["body"] = request.ToString(Formatting.None) };
            return LambdaRequestHydrator.ApplyProxyFallbacks(directValues, request.ToObject<TRequest>() ?? new TRequest());
        }

        public static string GetCorrelationID(
            JObject? request,
            ILambdaContext context)
        {
            try
            {
                if (request == null)
                    return ResolveCorrelationID(string.Empty, context);

                bool isApiGatewayRequest =
                    request["httpMethod"] != null;

                if (!isApiGatewayRequest)
                {
                    return GetCorrelationIDValue(request)
                        ?? ResolveCorrelationID(string.Empty, context);
                }

                APIGatewayProxyRequest? apiRequest =
                    request.ToObject<APIGatewayProxyRequest>();

                string? headerCorrelationId =
                    GetHeaderValue(
                        apiRequest?.Headers,
                        "x-correlation-id");

                if (!string.IsNullOrWhiteSpace(headerCorrelationId))
                    return headerCorrelationId;

                if (!string.IsNullOrWhiteSpace(apiRequest?.Body))
                {
                    JObject body = JObject.Parse(apiRequest.Body);

                    string? bodyCorrelationId =
                        GetCorrelationIDValue(body);

                    if (!string.IsNullOrWhiteSpace(bodyCorrelationId))
                        return bodyCorrelationId;
                }
            }
            catch (JsonException ex)
            {
                Logger.Info(
                    $"Unable to parse correlation ID: {ex.Message}",
                    context);
            }

            return ResolveCorrelationID(string.Empty, context);
        }

        private static string? GetCorrelationIDValue(
    JObject source)
        {
            return source.GetValue(
                       "correlation_id",
                       StringComparison.OrdinalIgnoreCase)
                   ?.ToString()
                   ?? source.GetValue(
                       "CorrelationID",
                       StringComparison.OrdinalIgnoreCase)
                   ?.ToString();
        }

        private static string? GetHeaderValue(
            IDictionary<string, string>? headers,
            string name)
        {
            if (headers == null)
                return null;

            return headers
                .FirstOrDefault(header =>
                    string.Equals(
                        header.Key,
                        name,
                        StringComparison.OrdinalIgnoreCase))
                .Value;
        }
    }
}