using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class TaskExtensions
    {
        public static void FireAndForget(this Task task, Action<Exception>? onError = null)
        {
            task.ContinueWith(t =>
            {
                if (t.Exception != null)
                {
                    onError?.Invoke(t.Exception);
                }
            }, TaskContinuationOptions.OnlyOnFaulted);
        }
    }
}
