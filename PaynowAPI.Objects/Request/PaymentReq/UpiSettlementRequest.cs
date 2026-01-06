using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UpiSettlementRequest
    {
        public string userid { get; set; }
        public string accNo { get; set; }
        public string ifsc { get; set; }
        public string transactionAmount { get; set; }
        public string refid { get; set; }
        public string custName { get; set; }
        public string custMobile { get; set; }
        public string custEmail { get; set; }
        public string txntMode { get; set; }
        public string tpin { get; set; }
        public string device { get; set; }
    }
}
