using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ImageUploadRequest
    {
        public string imagename { get; set; }
        public string imagebytedata { get; set; }
    }
}
