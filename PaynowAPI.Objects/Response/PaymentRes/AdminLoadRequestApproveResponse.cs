using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AdminLoadRequestApproveResponse
    {
        public string status { get; set; }
        public string msg { get; set; }

        public AdminLoadRequestApproveItem data { get; set; }
       
    }
    public class AdminLoadRequestApproveItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string user_mobile { get; set; }
        public string amount { get; set; }
        public string refrence { get; set; }


    }
}
