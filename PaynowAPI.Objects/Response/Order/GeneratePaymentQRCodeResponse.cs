using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GeneratePaymentQRCodeResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string data { get; set; }
        public object errors { get; set; }
    }
}
