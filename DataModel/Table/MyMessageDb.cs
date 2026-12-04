using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("MyMessage")]
    public class MyMessageDb
    {
        [PrimaryKey]
        public string MessageID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FromAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string FromAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        public string TemplateType { get; set; } = DefaultValue.EMPTY_STRING;

        public string TokenKeyValues { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
