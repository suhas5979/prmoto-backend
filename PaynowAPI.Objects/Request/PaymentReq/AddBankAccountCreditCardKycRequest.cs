using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddBankAccountCreditCardKycRequest
    {
        [Required]
        public string userid { get; set; }

        public string customerName { get; set; }
        [Required]
        public string accNo { get; set; }
        [Required]
        public string ifsc { get; set; }
        public string bankName { get; set; }
        public string kycid { get; set; }
    }
}
