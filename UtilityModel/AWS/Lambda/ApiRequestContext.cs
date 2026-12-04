using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class ApiRequestContext<TBody>
        where TBody : new()
    {
        public TBody Body { get; set; } = new TBody();

        public IDictionary<string, string>? Path { get; set; }
        public IDictionary<string, string>? Query { get; set; }
        public IDictionary<string, string>? Headers { get; set; }

        public string CorrelationId { get; set; } = "";
    }
}
