using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Doordash
{
    public class FetchDoordashChargesRequest
    {
        public string dropOffAddress { get; set; }
        public string pickupAddress { get; set; }
        public string orderId { get; set; }
    }
}
