using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class SupportChatRequests
    {
    }

    public class SendSupportChatUserRequest
    {
        public string mobile { get; set; }
        public string message { get; set; }
    }

    public class GetAppVersionRequest
    {
        public string userid { get; set; }
    }
    public class GetUserPosAccessRequest
    {
        public string userid { get; set; }
        public string role { get; set; }
    }
    public class GetSupportChatUserRequest
    {
        public string mobile { get; set; }
    }


}
