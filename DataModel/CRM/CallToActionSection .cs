using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CallToActionSection
    {
        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("actions")]
        public List<CallToAction> Actions { get; set; } = new List<CallToAction>();

        public string ToHtml(ILambdaContext context) 
        {
            string actionsHtml = "";
            foreach (var action in Actions)
            {
                actionsHtml += action.ToHtml(context);
            }

            return $"<tr><td colspan=\"5\"><h3><span><strong>{Title}</strong></span></h3>{actionsHtml}</td></tr>";
        }
    }
}
