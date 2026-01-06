using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Request
{
    public class EncryptRequest
    {
        public string mode { get; set; }
        public Object msg { get; set; }
        public string secretKey { get; set; }
    }
}
