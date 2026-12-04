using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public interface IErrorHandler
    {
        void HandleError(Exception ex, ILambdaContext? context);
    }

    public class TaskErrorHandler : IErrorHandler
    {
        public void HandleError(Exception ex, ILambdaContext? context=null)
        {
            Logger.Error("Task Error", ex, context);
        }
    }

    public static class SafeTask
    {
#pragma warning disable RECS0165 // Asynchronous methods should return a Task instead of void
        public static async void FireAndForgetSafeAsync(this Task task, IErrorHandler? handler = null)
#pragma warning restore RECS0165 // Asynchronous methods should return a Task instead of void
        {
            try
            {
                await task;
            }
            catch (Exception ex)
            {
                handler?.HandleError(ex,null);
            }
        }
    }
}
