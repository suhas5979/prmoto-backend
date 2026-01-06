using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class GeneratePaymentQRCodeRequest
    {
        public string userid { get; set; }
        public string order_id { get; set; }
        public string upi { get; set; }
    }
}
