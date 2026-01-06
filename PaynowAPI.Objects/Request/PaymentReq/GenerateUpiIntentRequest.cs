using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GenerateUpiIntentRequest
    {
        public string integration_type { get; set; }
        public string bill_currency { get; set; }
        public string mop { get; set; }
        public string bill_amt { get; set; }
        public string product_name { get; set; }
        public string fullname { get; set; }
        public string bill_email { get; set; }
        public string bill_phone { get; set; }
        public string reference { get; set; }
        public string os { get; set; }
        public string webhook_url { get; set; }
        public string public_key { get; set; }
        public string terNO { get; set; }
        public string bill_ip { get; set; }
        public string source_url { get; set; }
        public string unique_reference { get; set; }
    }
}
