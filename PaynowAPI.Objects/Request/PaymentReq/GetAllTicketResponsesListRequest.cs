using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllTicketResponsesListRequest
    {
        [Required]
        public string ticketId { get; set; }
    }
}
