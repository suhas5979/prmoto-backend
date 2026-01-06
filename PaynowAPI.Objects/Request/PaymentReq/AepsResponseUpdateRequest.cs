using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AepsResponseUpdateRequest
    {
        public string rrn { get; set; }
        public string stanNo { get; set; }
        public string txnId { get; set; }
        public string aepstxnId { get; set; }
        public string action { get; set; }
        public string device { get; set; }
        public string status { get; set; }
        public string txnStatus { get; set; }
        public string bankName { get; set; }
        public string uId { get; set; }
        public string authCode { get; set; }
        public string deviceNo { get; set; }
        public string balance { get; set; }
        public string Agent_Id { get; set; }
        public string Service { get; set; }
        public string Amount { get; set; }
        public string mobileNo { get; set; }
    }
}
