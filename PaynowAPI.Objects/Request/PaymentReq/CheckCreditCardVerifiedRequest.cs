using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class CheckCreditCardVerifiedRequest
    {
        public string userid { get; set; }
        public string creditcard { get; set; }
        public string aadhaar { get; set; }
    }
}
