using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class ResponseStatus
    {
        public enum StatusCode
        {
            OK = 200,
            SUCCESS = 200,
            BAD_REQUEST = 400,
            UNAUTHORIZED = 401,
            FORBIDDEN = 403,
            NOT_FOUND = 404,
            CONFLICT = 409,
            TOO_MANY_REQUESTS = 429,
            BAD_GATEWAY = 502,
            GATEWAY_TIMEOUT = 504,
            FAILED = 500,
            INTERNAL_SERVER_ERROR = 500,
            SERVICE_UNAVAILABLE = 503
        };

        public ResponseStatus()
        {
            Status = (int)StatusCode.OK;
            Message = "";
        }

        public ResponseStatus(Exception ex)
        {
            Status = FromHResult(ex.HResult);
            Message = ex.Message;
        }

        public ResponseStatus(StatusCode code, string message)
        {
            Status = (int)code;
            Message = message;
        }

        protected int FromHResult(int hresult)
        {
            // TODO: Map HResult to status code
            return (int)StatusCode.BAD_REQUEST;
        }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }

        public int Status { get; set; } = 0;

        public string Message { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
