using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllFundHoldReportRequest
    {
        public string userid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
    }
}
