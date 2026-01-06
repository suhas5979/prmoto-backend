using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class BillPayOfflineRequest
    {
        public string consumer_no { get; set; }
        public string amount { get; set; }
        public string operatorcode { get; set; }
        public string ebill_type { get; set; }
        public string unique_id { get; set; }
        public string mobile_no { get; set; }
        public string retailer_id { get; set; }
        public string optional { get; set; }
        public string optional1 { get; set; }
        public string optional2 { get; set; }
        public string optional3 { get; set; }
    }

    public class BillPayOfflineRequestPaynnow
    {
        public string consumer_no { get; set; }
        public string amount { get; set; }
        public string operatorcode { get; set; }
        public string ebill_type { get; set; }
        public string unique_id { get; set; }
        public string mobile_no { get; set; }
        public string retailer_id { get; set; }
        public string optional { get; set; }
        public string optional1 { get; set; }
        public string optional2 { get; set; }
        public string optional3 { get; set; }
    }

    public class BillPayOfflineCustomerParams
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}
