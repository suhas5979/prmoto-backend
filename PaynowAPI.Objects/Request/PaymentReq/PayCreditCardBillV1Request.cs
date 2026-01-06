using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PayCreditCardBillV1Request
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

    public class PayCreditCardBillV1Request2
    {
        public string refrenceid { get; set; }
        public string customername { get; set; }
        public string customerMob { get; set; }
        public Double amount { get; set; }
        public string bankaccount { get; set; }
        public string bankifsccode { get; set; }
        public string transactionType { get; set; }
        public string emailid { get; set; }
    }

}
