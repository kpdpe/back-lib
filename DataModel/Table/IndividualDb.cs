using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{

    [Alias("Individual")]
    public class IndividualDb
    {
        [PrimaryKey]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastModifiedDate { get; set; } = DefaultValue.UtcNow();

        public string Settings { get; set; } = DefaultValue.EMPTY_STRING;

        public string Firstname { get; set; } = DefaultValue.EMPTY_STRING;

        public string Lastname { get; set; } = DefaultValue.EMPTY_STRING;

        public string Address { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        public string Tagline { get; set; } = "Need a lending hand to deal with life crisis.";

        public long Likes { get; set; } = 0;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string RevenueModel { get; set; } = TransactionRevenueType.TypeToString(TransactionRevenueType.Type.Tipping);

        public string Membership { get; set; } = SubscriptionType.TypeToString(SubscriptionType.Type.Basic);

        public string IntakeRules { get; set; } = "{\"require_email\":true,\"require_tips\":true}";

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;



    }
}
