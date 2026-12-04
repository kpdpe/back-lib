using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

public class TransactionResult : ITransactionResult
{
    [JsonProperty("sponsorship_purchase", NullValueHandling = NullValueHandling.Ignore)]
    public SponsorshipPurchaseSummary SponsorshipPurchase { get; set; }
    [JsonProperty("status")]
    public string Status { get; set; } =
        TransactionStatus.StatusToString(TransactionStatus.Status.NA);

    [JsonProperty("status_message")]
    public string StatusMessage { get; set; } = DefaultValue.EMPTY_STRING;

    [JsonProperty("details")]
    public TransactionDetails Details { get; set; } = new TransactionDetails
    {
        Source = TransactionType.TypeToString(TransactionType.Type.NA)
    };

    public string GetStatusMessage() => StatusMessage;

    public string GetStatus() => Status;

    public TransactionDetails GetDetails() => Details;

    public bool IsBill() =>
        TransactionType.StringToType(Details.Source) == TransactionType.Type.Bill;

    public bool IsReceipt() =>
        TransactionType.StringToType(Details.Source) == TransactionType.Type.Receipt;

    public bool IsOffering() =>
        TransactionType.StringToType(Details.Source) == TransactionType.Type.Offering;

    public bool IsCampaign() =>
        TransactionType.StringToType(Details.Source) == TransactionType.Type.Campaign;
}
