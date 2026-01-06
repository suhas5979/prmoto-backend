using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class SupportTicketChatReplyAdminRequest
    {
        // _userid VARCHAR(20),_replyBy VARCHAR(20),_ticketId VARCHAR(20), _assignedTo VARCHAR(20),_status VARCHAR(20),
        // _remarks VARCHAR(200),_replyMessage VARCHAR(200)
        [Required]
        public string userid { get; set; }
        [Required]
        public string replyBy { get; set; }
        [Required]
        public string ticketId { get; set; }
        [Required]
        public string assignedTo { get; set; }
        public string status { get; set; }
        public string remarks { get; set; }
        public string replyMessage { get; set; }
        public string type { get; set; }
    }
}
