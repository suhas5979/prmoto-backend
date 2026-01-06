using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PGTransactionUpdatePipe2Request
    {
        public string status { get; set; }
        public string refrence { get; set; }
        public string orderid { get; set; }
        public string token { get; set; }
        public string mode { get; set; }
        public string partner { get; set; }
        public string hash { get; set; }
        public string apiResponse { get; set; }
        public string cust_name { get; set; }
        public string card_no { get; set; }

    }
}
