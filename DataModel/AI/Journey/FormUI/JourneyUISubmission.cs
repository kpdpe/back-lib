using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class JourneyUISubmission
    {
        /// <summary>
        /// Values collected by the reusable dynamic journey form.
        ///
        /// This object intentionally contains only form data. The parent
        /// chat component already owns the journey instance ID and submit
        /// action returned by the backend.
        /// </summary>
        [JsonProperty("data")]
        public Dictionary<string, object?> Data { get; set; } =
            new(
                StringComparer.OrdinalIgnoreCase);
    }
}
