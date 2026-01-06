using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PGSettlementRefundRequest
    {
        [Required]
        public string tid { get; set; }
        [Required]
        public string adminid { get; set; }     
        public string remark { get; set; }
    }
}
