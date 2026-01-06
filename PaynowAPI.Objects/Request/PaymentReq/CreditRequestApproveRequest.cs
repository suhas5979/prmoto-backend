using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class CreditRequestApproveRequest
    {
        public string userid { get; set; }
        public string refNo { get; set; }
        public string type { get; set; }
        public string amount { get; set; }
        public string remaks { get; set; }
        public string step { get; set; }
    }
}
