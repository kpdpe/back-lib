using Geocoding.MapQuest;
using System;
using System.Globalization;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Payment.Model
{
    public static class SchedulePaymentHelper
    {
        private const string DueDateFormat = "yyyy-MM-dd";

        public static string BuildDueDate(DateTime dueDateUtc)
        {
            return dueDateUtc.ToUniversalTime().ToString(DueDateFormat, CultureInfo.InvariantCulture);
        }

        public static string NormalizeDueDate(string dueDate)
        {
            if (string.IsNullOrWhiteSpace(dueDate))
                throw ResponseStatusFactory.BadRequest("dueDate is required.");

            dueDate = dueDate.Trim();

            if (!DateTime.TryParseExact(
                    dueDate,
                    DueDateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsed))
            {
                throw ResponseStatusFactory.BadRequest($"dueDate must be in {DueDateFormat} format.");
            }

            return parsed.ToString(DueDateFormat, CultureInfo.InvariantCulture);
        }

        public static string BuildLogicalChargeKey(string schedulePaymentId, string dueDate)
        {
            if (string.IsNullOrWhiteSpace(schedulePaymentId))
                throw ResponseStatusFactory.BadRequest("schedulePaymentId is required.");

            string normalizedDueDate = NormalizeDueDate(dueDate);

            return $"sched:{schedulePaymentId.Trim()}:due:{normalizedDueDate}";
        }

        public static string BuildIdempotencyKey(string schedulePaymentTransactionId, int attemptNumber)
        {
            if (string.IsNullOrWhiteSpace(schedulePaymentTransactionId))
                throw ResponseStatusFactory.BadRequest("schedulePaymentTransactionId is required.");

            if (attemptNumber <= 0)
                throw ResponseStatusFactory.BadRequest("attemptNumber must be greater than 0.");

            return $"schedpaytxn:{schedulePaymentTransactionId.Trim()}:try:{attemptNumber}";
        }
    }
}