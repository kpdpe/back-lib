using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class JourneyParameterHelper
    {
        public static List<string> GetMissingParameters(
            Dictionary<string, object> parameters,
            List<string> requiredParameters)
        {
            return requiredParameters
                .Where(parameter =>
                    !parameters.ContainsKey(parameter) ||
                    parameters[parameter] == null ||
                    string.IsNullOrWhiteSpace(parameters[parameter].ToString()))
                .ToList();
        }

        public static int GetCompletionPercent(
            Dictionary<string, object> parameters,
            List<string> requiredParameters)
        {
            if (requiredParameters.Count == 0)
            {
                return 0;
            }

            var missingCount = GetMissingParameters(
                parameters,
                requiredParameters).Count;

            var completedCount = requiredParameters.Count - missingCount;

            return (int)Math.Round(
                completedCount * 100.0 / requiredParameters.Count);
        }
    }
}
