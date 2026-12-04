using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Class.Model
{
    public class EnrollmentDashboardInfo : LambdaResponse
    {
        // list of available classes
        [JsonProperty("classes")]
        public List<DataModel.Model.Class> Classes { get; set; } = null;

        // list of class enrollments for a given class id
        [JsonProperty("class_enrollment")]
        public Dictionary<string, List<ActiveClass>> ClassEnrollments { get; set; } = null;
    }
}
