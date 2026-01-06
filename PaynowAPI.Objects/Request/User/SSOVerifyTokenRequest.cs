using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class SSOVerifyTokenRequest
    {
        public List<string> tokens { get; set; }
        public string product { get; set; }

    }

    public class SSOLoginRequest
    {
        public  string token { get; set; }
        public  string product { get; set; }

    }
}
