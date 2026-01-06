using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class SendSMSRequest
    {
        public string mobile { get; set; }
        public string template { get; set; }
        public string[] vars { get; set; }
    }
}
