using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public enum SchedulePaymentProcessMode
    {
        Auto,
        ChargeRetry,
        NoChargeReprocess
    }
}
