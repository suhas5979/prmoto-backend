using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UpdateSettlementBankAccountStatusRequest
    {
       
        public string adminid { get; set; }
        [Required]
        public string bankid { get; set; }
        public string service { get; set; }
        [Required]
        public string status { get; set; }
    }
}
