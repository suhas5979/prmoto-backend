using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllTicketListAdminRequest
    {
        public string userid { get; set; }
        [Required]
        public string adminid { get; set; }
        [Required]
        public string fromdate { get; set; }
        [Required]
        public string todate { get; set; }
    }
}
