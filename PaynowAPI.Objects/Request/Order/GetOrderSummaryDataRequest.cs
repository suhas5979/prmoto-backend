using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class GetOrderSummaryDataRequest
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }

    }
}
