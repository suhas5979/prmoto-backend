using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AdminDocKycInitiateResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AdminDocKycInitiateItem data { get; set; }
    }
    public class AdminDocKycInitiateItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
    }
}
