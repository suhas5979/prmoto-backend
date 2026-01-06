using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PayoutRouterRequest
    {
        public string userid { get; set; }
        public string refId { get; set; }
        public string customername { get; set; }
        public string customerMob { get; set; }
        public string amount { get; set; }
        public string accountNumber { get; set; }
        public string ifscCode { get; set; }
        public string transactionType { get; set; }
        public string emailId { get; set; }
        public string product { get; set; }
    }
}
