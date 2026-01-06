using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Doordash
{

    public class AcceptQouteAPIRequest
    {
        public int tip { get; set; }
        public string dropoff_phone_number { get; set; }
    }

    public class AcceptQouteRequest
    {
        public string orderId { get; set; }
    }


}
