using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Queue.Model
{
    public class DeployBuildPayloadData
    {
        [JsonProperty("package_type")]
        public string PackageType { get; set; } = ArtifactType.TypeToString(ArtifactType.Type.NA);

        [JsonProperty("package_name")]
        public string PackageName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("build_number")]
        public string BuildNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("force_delete")]
        public bool ForceDelete { get; set; } = false;

        [JsonProperty("build_request")]
        public DeployBuildRequest BuildRequest { get; set; } = new DeployBuildRequest();
    }
}
