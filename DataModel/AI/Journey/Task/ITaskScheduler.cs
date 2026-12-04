using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public interface ITaskScheduler
    {
        Task ScheduleAsync(
            TaskScheduleDb task);

        Task<TaskScheduleDb> GetTaskAsync(
            string taskID);

        Task CompleteTaskAsync(
            string taskID);

        Task FailTaskAsync(
            string taskID,
            string reason);
    }
}
