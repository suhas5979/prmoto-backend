using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class ChangeUserStatusRequest
    {
        public string userid { get; set; }
        public string adminId { get; set; }
        public string status { get; set; }
    }
}
