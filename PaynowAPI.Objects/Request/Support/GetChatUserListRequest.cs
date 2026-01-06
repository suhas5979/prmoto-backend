using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Support
{
    public class GetChatUserListRequest
    {
        public string userid { get; set; }
    }


    public class GetChatUserDetailsRequest
    {
        public string userMobile { get; set; }
        public string userEmail { get; set; }
        public string userName { get; set; }
    }

    public class ValidateChatUserDetailsRequest
    {
        public string userMobile { get; set; }
    }
}
