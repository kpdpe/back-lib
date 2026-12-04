using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class JourneyParameterDefinition
    {
        public string Name { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public string FieldType { get; set; } =
            JourneyFormFieldType.Text;

        public bool Required { get; set; }

        public object? DefaultValue { get; set; }

        public string Placeholder { get; set; } = string.Empty;

        public string HelpText { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public bool IncludeInForm { get; set; } = true;

        public List<JourneyFormOption> Options { get; set; } = new();

        public JourneyFieldValidation? Validation { get; set; }

        public Func<object, bool>? HasValue { get; set; }
    }
}