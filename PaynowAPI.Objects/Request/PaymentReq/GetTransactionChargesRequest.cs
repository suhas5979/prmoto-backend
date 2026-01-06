using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetTransactionChargesRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string service { get; set; }
        [Required]
        public string amount { get; set; }
    }
}
