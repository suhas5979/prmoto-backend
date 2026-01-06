using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class OrderReviewPayloadResponse
    {
        public int quantity { get; set; }
        public string total { get; set; }
        public string orderId { get; set; }
        public string itemName { get; set; }
        public string message { get; set; }
    }
}
