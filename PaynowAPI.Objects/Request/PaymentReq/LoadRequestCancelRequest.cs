using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class LoadRequestCancelRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string tid { get; set; }
        public string remarks { get; set; }
    }
}
