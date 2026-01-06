using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class SendMessageRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string message { get; set; }
        public string contact { get; set; }
    }

    public class SendMessageApiRequest
    {
        public string messaging_product { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public SendMessageTemplate template { get; set; }
    }

    public class SendMessageComponent
    {
        public string type { get; set; }
        public List<SendMessageParameter> parameters { get; set; }
    }

    public class SendMessageLanguage
    {
        public string code { get; set; }
    }

    public class SendMessageParameter
    {
        public string type { get; set; }
        public string text { get; set; }
    }

 

    public class SendMessageTemplate
    {
        public string name { get; set; }
        public SendMessageLanguage language { get; set; }
        public List<SendMessageComponent> components { get; set; }
    }
}
