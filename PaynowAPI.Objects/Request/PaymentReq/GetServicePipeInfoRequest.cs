using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetServicePipeInfoRequest
    {
        public string service { get; set; }
        public string userid { get; set; }
    }
}
