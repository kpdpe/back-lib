using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.SponsorshipPackage.Model
{
    public class UpdateSponsorshipPackageRequest : LambdaRequest
    {
        public void ValidateAndNormalize()
        {
            if (string.IsNullOrWhiteSpace(AccountID) || string.IsNullOrWhiteSpace(SponsorshipPackageID) || SponsorshipPackage == null)
                throw ResponseStatusException.ResponseStatusFactory.BadRequest("AccountID, SponsorshipPackageID, and SponsorshipPackage are required fields.");

            if (string.IsNullOrWhiteSpace(EventID))
                EventID = SponsorshipPackage.EventID;
            else if (!string.IsNullOrWhiteSpace(SponsorshipPackage.EventID) && !FormatValue.IsEqual(EventID, SponsorshipPackage.EventID))
                throw ResponseStatusException.ResponseStatusFactory.BadRequest("EventID must match sponsorship_package.event_id.");

            if (string.IsNullOrWhiteSpace(EventID))
                throw ResponseStatusException.ResponseStatusFactory.BadRequest("EventID or sponsorship_package.event_id is required.");
        }

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsorship_package_id")]
        public string SponsorshipPackageID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsorship_package")]
        public DataModel.Model.SponsorshipPackage SponsorshipPackage { get; set; } = null;
    }
}
