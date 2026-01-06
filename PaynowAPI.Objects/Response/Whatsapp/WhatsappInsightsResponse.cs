using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Whatsapp
{
    public class WhatsappInsightsResponse
    {
        public string amountSpent { get; set; }
        public string costPerMessageDelivered { get; set; }
        public string messagesSent { get; set; }
        public string messagesDelivered { get; set; }
        public string messagesRead { get; set; }
        public string replies { get; set; }
        public List<WhatsappInsightsChatDataResponse> chartData { get; set; }
    }

    public class WhatsappInsightsChatDataResponse
    {
        public string date { get; set; }
        public string messagesSent { get; set; }
        public string messagesDelivered { get; set; }
        public string messagesRead { get; set; }
        public string replies { get; set; }
    }
}
