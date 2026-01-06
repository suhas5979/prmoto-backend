using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Delivery
{
    public class NotifyDriverRequest
    {
        public string userid { get; set; }
        public string orderId { get; set; }
        public string orderStatus { get; set; }
        public string deliveryPartner { get; set; }
    }
}
