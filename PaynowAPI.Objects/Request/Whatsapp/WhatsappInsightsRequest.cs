using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class WhatsappInsightsRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
