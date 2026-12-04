using Newtonsoft.Json;
using System;

namespace ScanPay.Utility.Model
{
    public static class LambdaResponseFactory
    {
        public static T Success<T>(
            Action<T> initializer,
            string message = "Function was successfully executed!",
            long code = 200)
            where T : LambdaResponse, new()
        {
            var response = Success<T>(message, code);
            initializer?.Invoke(response);
            return response;
        }

        public static T Success<T>(
            string message = "Function was successfully executed!",
            long code = 200)
            where T : LambdaResponse, new()
            => Create<T>(StatusStateType.Type.Success, message, code);

        public static T Failed<T>(
            string message = "Function failed to execute!",
            long code = 500)
            where T : LambdaResponse, new()
            => Create<T>(StatusStateType.Type.Failed, message, code);

        public static T BadRequest<T>(
            string message = "Request variables are empty or null!",
            long code = 400)
            where T : LambdaResponse, new()
            => Create<T>(StatusStateType.Type.BadRequest, message, code);

        private static T Create<T>(
            StatusStateType.Type statusType,
            string message,
            long code,
            object? data = null)
            where T : LambdaResponse, new()
        {
            return new T
            {
                Status = StatusStateType.StatusToString(statusType),
                Message = message,
                Code = code,
                Data = data
            };
        }

        public static TResponse FromResponseStatusException<TResponse>(
            ResponseStatusException ex)
            where TResponse : LambdaResponse, new()
        {
            long code = ex?.ResponseStatus?.Status ?? 500;

            return new TResponse
            {
                Status = StatusStateType.StatusToString(StatusStateType.Type.Failed),
                Message = ex?.Message ?? "Request failed.",
                Code = code,
                Data = null
            };
        }
    }

    public class LambdaResponse
    {
        private bool? _success = null;
        
        public LambdaResponse()
        {
        }

        public LambdaResponse(
            string status,
            string message,
            long code = 200,
            object? data = null)
        {
            Status = status;
            Message = message;
            Code = code;
            Data = data;
        }

        [JsonProperty("status")]
        public string Status { get; set; } =
            StatusStateType.StatusToString(StatusStateType.Type.Success);

        [JsonProperty("message")]
        public string Message { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("code")]
        public long Code { get; set; } = 200;

        [JsonProperty("data")]
        public object? Data { get; set; } = null;

        [JsonProperty("success")]

        public bool Success
        {
            get
            {
                if (_success.HasValue)
                    return _success.Value;

                return
                    string.Equals(Status, StatusStateType.StatusToString(StatusStateType.Type.Success), StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Status, "succeeded", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Status, "canceled", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Status, "pending", StringComparison.OrdinalIgnoreCase);
            }
            set
            {
                _success = value;
            }
        }
    }
}