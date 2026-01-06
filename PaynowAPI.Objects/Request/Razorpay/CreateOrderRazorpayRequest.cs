using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Razorpay
{
    public class CreateOrderRazorpayRequest
    {
        public long amount { get; set; }
        public string currency { get; set; }
        public string receipt { get; set; }
        public bool partial_payment { get; set; }
        public long first_payment_min_amount { get; set; }
    }

}
