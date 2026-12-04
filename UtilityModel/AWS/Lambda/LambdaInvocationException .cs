using System;

namespace ScanPay.Utility.Model
{
    public sealed class LambdaInvocationException : Exception
    {
        public string FunctionName { get; }
        public string Alias { get; }
        public string FunctionError { get; }
        public string ResponsePayload { get; }

        public LambdaInvocationException(
            string functionName,
            string alias,
            string functionError,
            string responsePayload)
            : base(BuildMessage(
                functionName,
                alias,
                functionError,
                responsePayload))
        {
            FunctionName = functionName;
            Alias = alias;
            FunctionError = functionError;
            ResponsePayload = responsePayload;
        }

        private static string BuildMessage(
            string functionName,
            string alias,
            string functionError,
            string responsePayload)
        {
            var qualifiedFunctionName =
                string.IsNullOrWhiteSpace(alias)
                    ? functionName
                    : $"{functionName}:{alias}";

            return
                $"Lambda invocation failed. " +
                $"Function={qualifiedFunctionName}, " +
                $"Error={functionError}, " +
                $"Payload={responsePayload}";
        }
    }
}