using ScanPay.Communication.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public static class TextMessageStatus
    {
        public const string Created =
            CommunicationStatus.Created;

        public const string Queued =
            CommunicationStatus.Queued;

        public const string Scheduled =
            CommunicationStatus.Scheduled;

        public const string Sending =
            CommunicationStatus.Sending;

        public const string Sent =
            CommunicationStatus.Sent;

        public const string Delivered =
            CommunicationStatus.Delivered;

        public const string Failed =
            CommunicationStatus.Failed;

        public const string Canceled =
            CommunicationStatus.Canceled;

        public static bool IsTerminal(
            string? status)
        {
            return string.Equals(
                       status,
                       Delivered,
                       StringComparison.OrdinalIgnoreCase)
                   || string.Equals(
                       status,
                       Failed,
                       StringComparison.OrdinalIgnoreCase)
                   || string.Equals(
                       status,
                       Canceled,
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
