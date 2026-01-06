using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class SupportTicketChatReplyAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public SupportTicketChatReplyAdminItem data { get; set; }

    }
    public class SupportTicketChatReplyAdminItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }


    }
}
