using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class ValidateOtpResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string data { get; set; }
    }
}
