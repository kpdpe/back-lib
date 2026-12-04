using Amazon.Lambda;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class LambdaInvoker
    {
        private static readonly TimeSpan DefaultTimeout =
            TimeSpan.FromSeconds(29);

        public static async Task<TResponse?> InvokeAsync<
            TRequest,
            TResponse>(
            string functionName,
            TRequest request,
            ILambdaContext? context = null,
            string? alias = null,
            TimeSpan? timeout = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(functionName))
            {
                throw new ArgumentException(
                    "Function name is required.",
                    nameof(functionName));
            }

            var effectiveTimeout =
                NormalizeTimeout(
                    timeout);

            var lambdaConfig =
                new AmazonLambdaConfig
                {
                    Timeout =
                        effectiveTimeout
                };

            using var lambdaClient =
                new AmazonLambdaClient(
                    lambdaConfig);

            var payload =
                JsonConvert.SerializeObject(
                    request);

            Logger.LogLine(
                $"Invoking Lambda. " +
                $"function={functionName}, " +
                $"alias={alias ?? string.Empty}, " +
                $"timeout_seconds={effectiveTimeout.TotalSeconds}",
                context);

            InvokeResponse? response;

            try
            {
                response =
                    await lambdaClient.InvokeAsync(
                        new InvokeRequest
                        {
                            FunctionName =
                                functionName,

                            Qualifier =
                                string.IsNullOrWhiteSpace(alias)
                                    ? null
                                    : alias.Trim(),

                            InvocationType =
                                InvocationType.RequestResponse,

                            Payload =
                                payload
                        },
                        cancellationToken);
            }
            catch (TaskCanceledException ex)
                when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException(
                    $"Lambda invocation timed out after " +
                    $"{effectiveTimeout.TotalSeconds:0} seconds. " +
                    $"Function={functionName}.",
                    ex);
            }

            ValidateInvokeResponse(
                functionName,
                response);

            var responseJson =
                await ReadPayloadAsync(
                    response.Payload,
                    cancellationToken);

            if (string.IsNullOrWhiteSpace(
                responseJson))
            {
                return default;
            }

            try
            {
                return JsonConvert.DeserializeObject<TResponse>(
                    responseJson);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    $"Unable to deserialize the response from " +
                    $"Lambda '{functionName}' to " +
                    $"'{typeof(TResponse).Name}'. " +
                    $"Response={responseJson}",
                    ex);
            }
        }

        public static async Task InvokeAsync<TRequest>(
            string functionName,
            TRequest request,
            ILambdaContext? context = null,
            string? alias = null,
            TimeSpan? timeout = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(functionName))
            {
                throw new ArgumentException(
                    "Function name is required.",
                    nameof(functionName));
            }

            var effectiveTimeout =
                NormalizeTimeout(
                    timeout);

            var lambdaConfig =
                new AmazonLambdaConfig
                {
                    Timeout =
                        effectiveTimeout
                };

            using var lambdaClient =
                new AmazonLambdaClient(
                    lambdaConfig);

            var payload =
                JsonConvert.SerializeObject(
                    request);

            Logger.LogLine(
                $"Invoking Lambda without response. " +
                $"function={functionName}, " +
                $"alias={alias ?? string.Empty}, " +
                $"timeout_seconds={effectiveTimeout.TotalSeconds}",
                context);

            InvokeResponse response;

            try
            {
                response =
                    await lambdaClient.InvokeAsync(
                        new InvokeRequest
                        {
                            FunctionName =
                                functionName,

                            Qualifier =
                                string.IsNullOrWhiteSpace(alias)
                                    ? null
                                    : alias.Trim(),

                            InvocationType =
                                InvocationType.RequestResponse,

                            Payload =
                                payload
                        },
                        cancellationToken);
            }
            catch (TaskCanceledException ex)
                when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException(
                    $"Lambda invocation timed out after " +
                    $"{effectiveTimeout.TotalSeconds:0} seconds. " +
                    $"Function={functionName}.",
                    ex);
            }

            ValidateInvokeResponse(
                functionName,
                response);
        }

        private static TimeSpan NormalizeTimeout(
            TimeSpan? timeout)
        {
            var effectiveTimeout =
                timeout ?? DefaultTimeout;

            if (effectiveTimeout <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(timeout),
                    "Lambda invocation timeout must be greater than zero.");
            }

            return effectiveTimeout;
        }

        private static void ValidateInvokeResponse(
            string functionName,
            InvokeResponse response)
        {
            if (response == null)
            {
                throw new InvalidOperationException(
                    $"Lambda '{functionName}' returned no invocation response.");
            }

            if (!string.IsNullOrWhiteSpace(
                response.FunctionError))
            {
                var errorPayload =
                    ReadPayload(
                        response.Payload);

                throw new InvalidOperationException(
                    $"Lambda '{functionName}' failed. " +
                    $"FunctionError={response.FunctionError}. " +
                    $"Payload={errorPayload}");
            }

            if (response.StatusCode < 200 ||
                response.StatusCode >= 300)
            {
                throw new InvalidOperationException(
                    $"Lambda '{functionName}' invocation failed. " +
                    $"StatusCode={response.StatusCode}.");
            }
        }

        private static async Task<string> ReadPayloadAsync(
            MemoryStream payload,
            CancellationToken cancellationToken)
        {
            if (payload == null)
                return string.Empty;

            payload.Position =
                0;

            using var reader =
                new StreamReader(
                    payload,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: true,
                    bufferSize: 1024,
                    leaveOpen: true);

            return await reader.ReadToEndAsync(
                cancellationToken);
        }

        private static string ReadPayload(
            MemoryStream payload)
        {
            if (payload == null)
                return string.Empty;

            payload.Position =
                0;

            using var reader =
                new StreamReader(
                    payload,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: true,
                    bufferSize: 1024,
                    leaveOpen: true);

            return reader.ReadToEnd();
        }
    }
}