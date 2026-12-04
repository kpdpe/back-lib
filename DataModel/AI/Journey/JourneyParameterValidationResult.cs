using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class JourneyParameterValidationResult
    {
        public bool IsValid =>
            Errors.Count == 0;

        public Dictionary<string, string> Errors
        {
            get;
        } =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);
    }
}