using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class DeleteUserRequest
    {
        public string userid { get; set; }
        public string adminId { get; set; }
    }
}
