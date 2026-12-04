using Amazon.Lambda.Core;
using System;

namespace ScanPay.Utility.Model
{
    public class TimeSpent
    {
        private readonly string _caption;
        private readonly ILambdaContext _context;
        private readonly DateTime _startUtc;
        private bool _stopped;

        public TimeSpent(string operation, ILambdaContext context)
        {
            _caption = operation ?? "";
            _context = context;
            _startUtc = DateTime.UtcNow;
            _stopped = false;
        }

        public void Stop()
        {
            if (_stopped)
            {
                return;
            }

            _stopped = true;

            long elapsedMs = (long)(DateTime.UtcNow - _startUtc).TotalMilliseconds;

            // Backward compatible behavior:
            // if ENABLE_TIME_SPENT_LOGGING is missing, LambdaEnvironment defaults to true
            if (LambdaEnvironment.TimeSpentLoggingEnabled(_context))
            {
                Logger.LogLine($"TIMESPENT {_caption}: {elapsedMs} milliseconds", _context);
            }

            // Optional: if you later want metrics, keep this hook
            if (LambdaEnvironment.MetricsEnabled(_context))
            {
                // Future metric publishing hook can go here
            }
        }
    }
}