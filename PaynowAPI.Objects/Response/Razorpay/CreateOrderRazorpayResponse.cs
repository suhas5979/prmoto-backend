using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Razorpay
{
    public class CreateOrderRazorpayResponse
    {
        public int amount { get; set; }
        public int amount_due { get; set; }
        public int amount_paid { get; set; }
        public int attempts { get; set; }
        public int created_at { get; set; }
        public string currency { get; set; }
        public string entity { get; set; }
        public string id { get; set; }
        public List<object> notes { get; set; }
        public object offer_id { get; set; }
        public string receipt { get; set; }
        public string status { get; set; }
    }
}
