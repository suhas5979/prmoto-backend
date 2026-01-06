using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class SendOtpRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string mobile { get; set; }
    }
}
