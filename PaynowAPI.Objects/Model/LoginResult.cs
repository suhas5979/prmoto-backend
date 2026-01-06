using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Model
{
    public class LoginResult
    {
        public object UserName { get; set; }
        public object Role { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string ExpiresIn { get; set; }
        public long UserId { get; set; }
    }
}
