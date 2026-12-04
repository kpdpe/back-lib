using Amazon.Lambda.Core;
using ScanPay.Payment.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Payment.Model.SchedulePaymentChargeRequest;

namespace ScanPay.Payment.Model
{
    public interface ISchedulePaymentGateway
    {
        Task<SchedulePaymentChargeResult> ChargeAsync(SchedulePaymentChargeRequest request, ILambdaContext context);
    }
}
