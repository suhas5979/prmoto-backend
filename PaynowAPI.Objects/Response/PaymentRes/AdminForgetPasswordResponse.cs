using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AdminForgetPasswordResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AdminForgetPasswordItem data { get; set; }
    }

    public class AdminForgetPasswordItem
    {
        public string Id { get; set; }
        public string Message { get; set; }

    }

    public class ForgetPasswordV1SPItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }

    }

}
