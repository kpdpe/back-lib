using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace ScanPay.CRM.Model
{
    public static class SenderAddressUpdate
    {
        // Missing/null properties retain legacy partial-update behavior. Only an
        // explicitly supplied blank string clears optional sender metadata.
        public static ISet<string> ClearedFields(JObject emailInfo)
        {
            var fields = new HashSet<string>(StringComparer.Ordinal);
            foreach (var name in new[] { "first_name", "last_name", "title" })
            {
                var value = emailInfo?[name];
                if (value?.Type == JTokenType.String && string.IsNullOrWhiteSpace((string)value))
                    fields.Add(name);
            }
            return fields;
        }

        public static string Resolve(string field, string incoming, string existing, ISet<string> clearedFields)
        {
            if (clearedFields?.Contains(field) == true) return string.Empty;
            return string.IsNullOrWhiteSpace(incoming) ? existing : incoming;
        }
    }
}

