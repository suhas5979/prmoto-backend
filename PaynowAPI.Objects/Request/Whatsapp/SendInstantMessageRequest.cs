using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class SendInstantMessageRequest
    {
    }

    public class SendInstantMessageAPIRequest
    {
        public string messaging_product { get; set; }
        public string recipient_type { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public SendInstantMessageAPIText text { get; set; }
        public class SendInstantMessageAPIText
        {
            public bool preview_url { get; set; }
            public string body { get; set; }
        }
    }


}
