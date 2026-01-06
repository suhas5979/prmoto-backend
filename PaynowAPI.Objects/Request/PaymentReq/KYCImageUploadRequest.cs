using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class KYCImageUploadRequest
    {
        public string imagename { get; set; }
        public string imagebytedata { get; set; }
        public string type { get; set; }
        public string agentid { get; set; }
    }
}
