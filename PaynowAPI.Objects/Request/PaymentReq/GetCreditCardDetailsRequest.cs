using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetCreditCardDetailsRequest
    {
        public string userid { get; set; }
        public string creditCard { get; set; }
    }
}
