using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class RunPaisaAPIRequestModel
    {
        public string beneficiaryName { get; set; }
        public string orderId { get; set; }
        public string amount { get; set; }
        public string beneficiaryAccountNumber { get; set; }
        public string beneficiaryIfscCode { get; set; }
        public string paymentMode { get; set; }
        public string callbackurl { get; set; }
    }
}
