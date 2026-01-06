using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.BBPS.Response
{
    public class EncryptResponse
    {
        public string respCode { get; set; }
        public string response { get; set; }
        public string status { get; set; }
    }
}
