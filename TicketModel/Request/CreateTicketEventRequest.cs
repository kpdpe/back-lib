using Amazon.CognitoIdentityProvider;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using EventType = ScanPay.DataModel.Model.EventType;

namespace ScanPay.Ticket.Model
{
    public class CreateTicketEventRequest: CreateEventRequest
    {
        // owner of the event
        [JsonProperty("event_type")]
        public string Type { get; set; } = EventType.TypeToString(EventType.Type.Ticket);
    }
}
