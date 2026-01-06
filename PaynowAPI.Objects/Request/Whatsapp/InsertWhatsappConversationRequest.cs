using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class InsertWhatsappConversationRequest
    {
        public string userid { get; set; }
        public string contact { get; set; }
        public string message { get; set; }
        public string meta { get; set; }
        public string sender { get; set; }
    }
}
