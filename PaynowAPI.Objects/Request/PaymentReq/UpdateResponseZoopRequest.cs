using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UpdateResponseZoopRequest
    {
        public string requestid { get; set; }
        public string signedUrl { get; set; }
        public string request { get; set; }
        public string response { get; set; }
    }
}
