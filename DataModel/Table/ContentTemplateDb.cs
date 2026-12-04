using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ContentTemplate")]
    public class ContentTemplateDb
    {
        [PrimaryKey]
        public string ContentTemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        public List<string> TokenKeys { get; set; } = new List<string>();

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
