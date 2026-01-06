using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class SrijipayTransactionStatusCallbackRequest
    {
        public string api_token { get; set; }
        public string status { get; set; }
        public string number { get; set; }
        public int amount { get; set; }
        public string refNumber { get; set; }
        public int txnId { get; set; }
        public string description { get; set; }
        public string clientId { get; set; }
    }
}
