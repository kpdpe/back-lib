using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class WorkflowInstanceDb
    {
        public string WorkflowID { get; set; } = DefaultValue.EMPTY_STRING;

        public string WorkflowType { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public List<string> TaskIDs { get; set; } = new();

        public DateTime CreateDate { get; set; }
    }
}
