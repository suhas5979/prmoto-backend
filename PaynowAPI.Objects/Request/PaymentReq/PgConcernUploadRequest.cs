using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class PgConcernUploadRequest
    {
        public string creditcard { get; set; }
        public string userid { get; set; }
        public string aadhaar { get; set; }
        public string p1 { get; set; }
        public string imagename { get; set; }
        public string imagebytedata { get; set; }
    }
}
