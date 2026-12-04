namespace ScanPay.Communication.Model
{
    public static class CommunicationStatus
    {
        public const string Created =
            "created";

        public const string Queued =
            "queued";

        public const string Scheduled =
            "scheduled";

        public const string Sending =
            "sending";

        public const string Sent =
            "sent";

        public const string Delivered =
            "delivered";

        public const string Failed =
            "failed";

        public const string Canceled =
            "canceled";
    }
}
