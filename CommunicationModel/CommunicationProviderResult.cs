using ScanPay.Utility.Model;

namespace ScanPay.Communication.Model
{
    public class CommunicationProviderResult
    {
        public string ChannelType { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string Provider { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ProviderMessageID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string Status { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ErrorCode { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ErrorMessage { get; set; } =
            DefaultValue.EMPTY_STRING;

        public bool IsSuccess =>
            FormatValue.EmptyValue(ErrorCode) &&
            FormatValue.EmptyValue(ErrorMessage);
    }
}
