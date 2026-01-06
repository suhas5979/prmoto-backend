using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class SubmitRaiseTicketRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string refrence { get; set; }
        [Required]
        public string service { get; set; }
        public string date { get; set; }
        public string attachment { get; set; }
        public string remarks { get; set; }
        public string device { get; set; }
    }
}
