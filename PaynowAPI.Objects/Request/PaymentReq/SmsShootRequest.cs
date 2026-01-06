using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class SmsShootRequest
    {
         public string templateId { get; set; }
         public string type { get; set; }
    }
}
