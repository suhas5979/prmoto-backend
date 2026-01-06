using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class GetOrderDetailsRequest
    {
        public string orderid { get; set; }
        public string purpose { get; set; }
    }

    public class UpdateOrderPaymentStatusRequest
    {
        public string orderid { get; set; }
    }
}
