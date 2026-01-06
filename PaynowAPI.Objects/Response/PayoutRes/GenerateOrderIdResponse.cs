using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PayoutRes
{
    public class GenerateOrderIdResponse
    {
        public string status { get; set; }
        public string message { get; set; }
    }

    public class GenerateOrderIdItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string orderid { get; set; }
        public string pipe { get; set; }
    }

}
