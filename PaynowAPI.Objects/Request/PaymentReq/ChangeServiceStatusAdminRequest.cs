using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ChangeServiceStatusAdminRequest
    {
        public string userid { get; set; }
        public string service { get; set; }
        public string status { get; set; }
    }
}
