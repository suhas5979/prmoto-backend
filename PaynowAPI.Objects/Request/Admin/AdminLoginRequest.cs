using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class AdminLoginRequest
    {
        public string mobile { get; set; }
        public string password { get; set; }
        public string step { get; set; }
        public string otp { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class AdminUserAccessRequest
    {
        public string userid { get; set; }
    }
}
