using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class CreditRequestSubmitRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string priority { get; set; }
        [Required]
        public string type { get; set; }
        [Required]
        public string amount { get; set; }
        public string remaks { get; set; }
        public string paySlip { get; set; }
    }

}
