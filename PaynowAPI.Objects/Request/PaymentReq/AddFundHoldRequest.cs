using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddFundHoldRequest
    {
        public string userid { get; set; }
        public string amount { get; set; }
        public string plan { get; set; }
        public string remarks { get; set; }
    }
}
