using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AdminForgetPasswordRequest
    {
        [Required]
        public string mobile { get; set; }
        public string password { get; set; }
        [Required]
        public string step { get; set; }
        public string otp { get; set; }
    }
}
