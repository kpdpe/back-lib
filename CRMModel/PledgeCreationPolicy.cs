using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using static ScanPay.Utility.Model.ResponseStatusException;
namespace ScanPay.CRM.Model;
public static class PledgeCreationPolicy
{
    public static void ValidatePaymentSource(DonorPledge pledge)
    {
        if (pledge == null) throw ResponseStatusFactory.BadRequest("Donor pledge information is required.");
        if (pledge.EmailLink) {
            pledge.PaymentSourceID = "";
            pledge.PaymentSourceType = "";
            pledge.PaymentSourceName = "";
            return;
        }
        if (FormatValue.EmptyValue(pledge.PaymentSourceID) || FormatValue.EmptyValue(pledge.PaymentSourceType))
            throw ResponseStatusFactory.BadRequest("A payment source is required for automatic pledge deduction.");
    }
}
