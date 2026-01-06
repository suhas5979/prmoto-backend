using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.EServices
{
    public class EPanAuthenticationResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public DataInfo Data { get; set; }
    }

    public class DataInfo
    {
        public string Token { get; set; }
    }
}
