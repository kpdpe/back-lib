using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{

    public class ResponseStatusException : Exception
    {
        public ResponseStatus? ResponseStatus { get; }

        public ResponseStatusException(ResponseStatus responseStatus)
            : base(responseStatus?.Message)
        {
            ResponseStatus = responseStatus;
        }

        public ResponseStatusException(ResponseStatus.StatusCode statusCode, string message)
            : this(new ResponseStatus(statusCode, message))
        {
        }

        public ResponseStatusException(ResponseStatus.StatusCode statusCode, string message, Exception inner)
         : base(message, inner)
        {
            ResponseStatus = new ResponseStatus(statusCode, message);
        }

        public override string ToString()
        {
            return $"{ResponseStatus?.Status}: {ResponseStatus?.Message}\n{base.ToString()}";
        }

        public static int MapStatusCode(ResponseStatus? status)
        {
            if (status == null)
            {
                return 500;
            }

            switch (status.Status)
            {
                case (int) ResponseStatus.StatusCode.BAD_REQUEST:
                    return 400;
                case (int)ResponseStatus.StatusCode.UNAUTHORIZED:
                    return 401;
                case (int)ResponseStatus.StatusCode.FORBIDDEN:
                    return 403;
                case (int) ResponseStatus.StatusCode.NOT_FOUND:
                    return 404;
                case (int)ResponseStatus.StatusCode.FAILED:
                    return 500;
                case (int)ResponseStatus.StatusCode.CONFLICT:
                    return 409;
                case (int)ResponseStatus.StatusCode.TOO_MANY_REQUESTS:
                    return 429;
                default:
                    return 500;
            }
        }

        public static class ResponseStatusFactory
        {
            public static ResponseStatusException BadRequest(string message)
                => Create(ResponseStatus.StatusCode.BAD_REQUEST, message);

            public static ResponseStatusException Unauthorized(string message = "Unauthorized")
                => Create(ResponseStatus.StatusCode.UNAUTHORIZED, message);

            public static ResponseStatusException Forbidden(string message = "Forbidden")
                => Create(ResponseStatus.StatusCode.FORBIDDEN, message);

            public static ResponseStatusException NotFound(string message = "Resource not found")
                => Create(ResponseStatus.StatusCode.NOT_FOUND, message);

            public static ResponseStatusException Conflict(string message)
                => Create(ResponseStatus.StatusCode.CONFLICT, message);

            public static ResponseStatusException Failed(string message = "Internal server error")
                => Create(ResponseStatus.StatusCode.FAILED, message);

            public static ResponseStatusException TooManyRequests(string message)
                => Create(ResponseStatus.StatusCode.TOO_MANY_REQUESTS, message);

            public static ResponseStatusException Failed(string message, Exception ex)
                => new ResponseStatusException(ResponseStatus.StatusCode.FAILED, message, ex);

            private static ResponseStatusException Create(ResponseStatus.StatusCode code, string message)
            {
                return new ResponseStatusException(code, message);
            }
        }
    }
}
