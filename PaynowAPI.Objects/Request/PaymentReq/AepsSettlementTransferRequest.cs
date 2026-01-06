using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AepsSettlementTransferRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string amount { get; set; }
        [Required]
        public string tpin { get; set; }
        public string serviceType { get; set; }
        [Required]
        public string accNo { get; set; }
        [Required]
        public string ifsc { get; set; }
        public string bankName { get; set; }
        public string device { get; set; }
        public string source { get; set; }
    }
}
