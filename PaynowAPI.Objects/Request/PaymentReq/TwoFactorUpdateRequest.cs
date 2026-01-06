using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class TwoFactorUpdateRequest
    {
        public string userid { get; set; }
        public string step { get; set; }
    }
}
