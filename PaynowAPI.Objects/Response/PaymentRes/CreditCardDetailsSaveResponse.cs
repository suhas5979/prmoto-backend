using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class CreditCardDetailsSaveResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public CreditCardDetailsSaveItem data { get; set; }
    }

    public class CreditCardDetailsSaveItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}
