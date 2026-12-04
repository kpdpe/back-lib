using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("ReloadableCardProgram")]

    public class ReloadableCardProgramDb
    {
        [PrimaryKey]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        public FeeStructure FeeStructure { get; set; } = new FeeStructure();

        public LoadSourceSettings LoadSourceSettings { get; set; } = new LoadSourceSettings();

        public ReloadableCardRules CardRules { get; set; } = new ReloadableCardRules();

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
