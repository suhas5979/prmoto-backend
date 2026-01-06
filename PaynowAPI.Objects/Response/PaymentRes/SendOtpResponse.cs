using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
   public class SendOtpResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string data { get; set; }
    }
    public class SendOtpItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
    }
}
