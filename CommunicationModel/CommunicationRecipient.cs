using ScanPay.Utility.Model;

namespace ScanPay.Communication.Model
{
    public class CommunicationRecipient
    {
        public string AccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ContactID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string Address { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string DisplayName { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
