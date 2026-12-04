using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Html;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CallToAction
    {
        [JsonProperty("action_id")]
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_label")]
        public string ActionLabel { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_url")]
        public string ActionUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("trackable")]
        public bool Trackable { get; set; } = false;

        protected string AppendTrackingVariables(string targetUrl) 
        {
            string appendUrl = "";

#if false
            if (!ActionUrl.Contains(ContentToken.TypeToToken(ContentToken.Type.EmailTrackingID)))
            {
                appendUrl = $"emailid={ContentToken.TypeToToken(ContentToken.Type.EmailTrackingID)}&actionid={ActionID}";
            }
#endif
            if (FormatValue.NotEmptyValue(targetUrl))
            {
                appendUrl = $"emailid={ContentToken.TypeToToken(ContentToken.Type.EmailTrackingID)}&actionid={ActionID}&targetUrl={targetUrl}";
            }
            else 
            {
                appendUrl = $"emailid={ContentToken.TypeToToken(ContentToken.Type.EmailTrackingID)}&actionid={ActionID}";
            }

            return appendUrl;
        }

        public string ToHtml(ILambdaContext context) 
        {
            string actionUrl = ActionUrl;
            string encodedTargetUrl = "";
            if (!Trackable)
            {

                if (FormatValue.NotEmptyValue(actionUrl))
                {
                    // if the action URL is not trackable, we need to prepend internal url for the redirect url so we can account for click through properly.  
                    // https://gogiveanywhere.com/redirect and set the actionurl as trageturl for redirection. 
                    if (!IsToken(actionUrl))
                    {
                        encodedTargetUrl = Uri.EscapeDataString(actionUrl);
                    }
                    else 
                    {
                        // leave it as a token
                        encodedTargetUrl = actionUrl;
                    }

                    string runway = AWSBaseClass.GetAlias(context);
                    if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
                    {
                        actionUrl = $"https://gogiveanywhere.com/redirect";

                    }
                    else 
                    {
                        actionUrl = $"https://stage.gogiveanywhere.com/redirect";
                    }
                }
            }

            return $"<div style=\"margin-bottom: 10px;\"><b>{Name}</b><div style=\"\">{Description}</div><a target=\"blank\" href=\"{FormatValue.AppendQueryString(actionUrl, AppendTrackingVariables(encodedTargetUrl))}\" style=\"color: #fff !important; background: #5D3CD9 !important; font-size: 14px; font-weight: 600; line-height: 1.8572em; outline: none; padding: 2px 20px; text-align: center; text-decoration: none; text-transform: none; -webkit-user-select: none; vertical-align: middle; white-space: nowrap;\">{ActionLabel}</a>\r\n</div>";
        } 

        protected bool IsToken(string value)
        {
            bool isToken = false;
            if (FormatValue.NotEmptyValue(value))
            {
                if (value.StartsWith("[") && value.EndsWith("]"))
                {
                    isToken = true;
                }
            }
            return isToken;
        }
    }
}
