using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetApiBalanceIcoreResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetApiBalanceIcoreItem data { get; set; }
    }
    public class GetApiBalanceIcoreItem
    {
        public string Balance { get; set; }
    }
}
