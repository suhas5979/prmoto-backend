using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class VerifyPinRequest
    {
        [Required]
        public string mobile { get; set; }
        [Required]
        public string pin { get; set; }
    }
}
