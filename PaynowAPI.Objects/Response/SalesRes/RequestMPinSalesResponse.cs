using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class RequestMPinSalesResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public RequestMPinSalesItem data { get; set; }
    }
    public class RequestMPinSalesItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
        public string user_name { get; set; }
        public string user_mobile { get; set; }
        public string user_mpin { get; set; }
    }
}
