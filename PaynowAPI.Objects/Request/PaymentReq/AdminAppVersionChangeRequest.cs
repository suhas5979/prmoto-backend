using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AdminAppVersionChangeRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string app { get; set; }
        [Required]
        public string version { get; set; }
    }
}
