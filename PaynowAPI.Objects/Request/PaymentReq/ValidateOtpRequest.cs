using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ValidateOtpRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string mobile { get; set; }
        [Required]
        public string otp { get; set; }
    }
}
