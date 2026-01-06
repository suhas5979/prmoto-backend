using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AdminAppVersionChangeResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AdminAppVersionChangeItem data { get; set; }
    }
    public class AdminAppVersionChangeItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
    }
}
