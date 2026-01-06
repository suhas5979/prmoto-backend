using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class GetOrderAnalyticsRequest
    {
        public string userid { get; set; }
        public string interval { get; set; }
    }
}
