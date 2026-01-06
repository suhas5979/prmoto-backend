using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetBeneficiaryDetailsRazorpayRequest
    {
        public string userid { get; set; }
        public string contactno { get; set; }
        public string accNo { get; set; }
    }
}
