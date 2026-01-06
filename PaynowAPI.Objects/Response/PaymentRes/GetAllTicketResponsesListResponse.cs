using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllTicketResponsesListResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllTicketResponsesListItem> data { get; set; }
    }
    public class GetAllTicketResponsesListItem
    {
        // Id  response  response_date             reply_by  reply_on  response_type
        [Key]
        public string Id { get; set; }
        public string response_message { get; set; }
        public string response_date { get; set; }
        public string reply_by { get; set; }
        public string reply_on { get; set; }
        public string response_type { get; set; }
    }
}
