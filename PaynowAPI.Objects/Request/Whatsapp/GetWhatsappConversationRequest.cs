using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class GetWhatsappConversationRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string contact { get; set; }
    }

    public class GetWhatsappConversationV1Request
    {
        public string userid { get; set; }
        public string secret { get; set; }
        public string contact { get; set; }
        public string pageIndex { get; set; }
        public string recordPerPage { get; set; }
    }
}
