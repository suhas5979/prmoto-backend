using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class InviteUserRequest
    {
        public string userid { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string role { get; set; }
    }
}
