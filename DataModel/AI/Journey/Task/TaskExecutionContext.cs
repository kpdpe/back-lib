using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TaskExecutionContext
    {
        public ChatService ChatService { get; set; }

        public InvocationContext InvocationContext { get; set; }

        public ILambdaContext LambdaContext { get; set; }
    }
}
