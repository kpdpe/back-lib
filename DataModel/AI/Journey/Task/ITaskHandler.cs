using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public interface ITaskHandler
    {
        string TaskType { get; }

        Task ExecuteAsync(
            TaskExecutionContext context);
    }
}
