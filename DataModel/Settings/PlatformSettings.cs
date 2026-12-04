using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{

    public class PlatformSettings
    {
        [JsonProperty("master_account_id")]
        public string MasterAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prod_processor_account_id")]
        public string ProdProcessorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dev_processor_account_id")]
        public string DevProcessorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prod_processor_custodial_account_id")]
        public string ProdProcessorCustodialAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dev_processor_custodial_account_id")]
        public string DevProcessorCustodialAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_transfer_fee")]
        public FeeStructure BankTransferFee { get; set; } = new FeeStructure() { PerTransactionAmount = 0, PerTransactionPercent = .25M };

        [JsonProperty("build_number")]
        public string BuildNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("deploy_build_request")]
        public DeployBuildRequest? DeployBuildRequest { get; set; } = null;

        [JsonProperty("licenses")]
        public List<NameValue> Licenses { get; set; } = new List<NameValue>();

        [JsonProperty("qrcode_data_format")]
        public string QRCodeDataFormat { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default_poster_imageurl")]
        public string DefaultPosterImageUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
