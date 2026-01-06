using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GenerateRequestIdZoopResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GenerateRequestIdZoopItem data { get; set; }
    }

    public class GenerateRequestIdZoopItem
    {
        public string request_id { get; set; }
        public string success { get; set; }
        public string webhook_security_key { get; set; }
        public string request_timestamp { get; set; }
        public string expires_at { get; set; }
    }
}
