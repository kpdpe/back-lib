using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ConcurrencyConfig
    {
        [JsonProperty("set_provision_currency")]
        public bool SetProvisionConcurrency { get; set; } = false;

        [JsonProperty("provisioned_concurrency")]
        public ProvisionConcurrency ProvisionConcurrency { get; set; } = new ProvisionConcurrency();

        [JsonProperty("non_provision_concurrency")]
        public NonProvisionConcurrency NonProvisionConcurrency { get; set; } = new NonProvisionConcurrency();
    }

    public class NonProvisionConcurrency
    {
        // use a general pool of unreserved 
        [JsonProperty("use_unreserved")]
        public bool UseUnreserved { get; set; } = false;

        // reserved
        [JsonProperty("reserved_currency")]
        public int ReservedConcurrency { get; set; } = 20;
    }

    // setting for auto-scaling provisioned concurrency
    public class ProvisionConcurrency
    {
        // max # of concurrency - min concurrency is assumed to be 1
        [JsonProperty("provisioned_instances")]
        public int ProvisionedInstances { get; set; } = 20;

        // .7 = 70% utilization of the running  instances
        [JsonProperty("new_instance_threshold")]
        public double NewInstanceThreshold { get; set; } = 0.7;
    }

    public class DeployBuildRequest
    {
        [JsonProperty("runway_account_id")]
        public string RunwayAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_name")]
        public string App { get; set; } = AppNames.NameToString(AppNames.Name.ScanPay);

        [JsonProperty("runway_type")]
        public string Type { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        [JsonProperty("region")]
        public string Region { get; set; } = "us-east-1";

        // sync method = true will uses a lambda trigger attach to scanpay-deploy-acct# to put zip files into a deployment queue
        [JsonProperty("sync_method")]
        public bool SyncMethod { get; set; } = true;

        // when set, will use this as source for zip files to deploy
        [JsonProperty("source_bucket")]
        public string SourceBucket { get; set; } = "";

        [JsonProperty("source_key")]
        public string SourceKey { get; set; } = "";

        [JsonProperty("concurrency_config")]
        public ConcurrencyConfig ConcurrencyConfig { get; set; } = new ConcurrencyConfig();
    }

    public class BuildRequestConfiguration
    {
        [JsonProperty("build_number")]
        public string BuildNumber { get; set; } = "000.000.000";

        [JsonProperty("build_request")]
        public DeployBuildRequest Request { get; set; } = new DeployBuildRequest();
    }

    public class BuildSettings
    {
    }
}
