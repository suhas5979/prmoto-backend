using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ChangeTransactionStatusRequest
    {
        public string tid { get; set; }
        public string service { get; set; }
        public string statusValue { get; set; }
        public string adminId { get; set; }
        public string remark { get; set; }
    }
}
