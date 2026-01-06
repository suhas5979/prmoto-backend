using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class CalculateDeliveryChargesAndDiscountResponse
    {
        public string orderAmount { get; set; }
        public string orderId { get; set; }
        public string deliveryFee { get; set; }
        public string subTotal { get; set; }
        public string payAmount { get; set; }
        public string discount { get; set; }
        public string discountString { get; set; }
        public string couponCode { get; set; }
        public string couponCodeDiscount { get; set; }
        public string loyaltyPointsOff { get; set; }
    }
}
