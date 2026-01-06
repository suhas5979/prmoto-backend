using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class AssignDeliveryPersonRequest
    {
        public string userid { get; set; }
        public string orderid { get; set; }
        public string deliveryPersonId { get; set; }
    }
}
