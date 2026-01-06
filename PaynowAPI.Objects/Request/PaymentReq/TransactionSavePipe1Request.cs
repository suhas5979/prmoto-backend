using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class TransactionSavePipe1Request
    {
        public string userid { get; set; }
        public string amount { get; set; }
        public string orderid { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string type { get; set; }
        public string cust_name { get; set; }
        public string card_no { get; set; }
        public string callback { get; set; }
        public string load_amount { get; set; }
        public string route { get; set; }
        public string plan { get; set; }
        public string pg_name { get; set; }
    }
}
