using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Ticket.Model
{
    public class GetTicketInfoResponse:LambdaResponse
    {
        [JsonProperty("order")]
        public TicketOrder Order { get; set; } = null;
    }
}
