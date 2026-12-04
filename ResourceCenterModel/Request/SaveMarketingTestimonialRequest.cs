using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.ResourceCenter.Model
{
    public class SaveMarketingTestimonialRequest : LambdaRequest
    {
        [JsonProperty("testimonial")]
        public MarketingTestimonial Testimonial { get; set; } = new MarketingTestimonial();
    }
}
