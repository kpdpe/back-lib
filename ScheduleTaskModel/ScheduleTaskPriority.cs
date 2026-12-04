using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.TaskSchedule.Model
{
    public static class ScheduleTaskPriority
    {
        public const int Low = 100;

        public const int Normal = 500;

        public const int High = 1000;

        public const int Critical = 5000;
    }
}
