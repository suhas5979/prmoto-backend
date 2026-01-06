using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class GetUserRolesRequest
    {
        public string userid { get; set; }
    }

    public class GetUserAccountsRequest
    {
        public string mobile { get; set; }
    }

    public class SwitchUserAccountRequest
    {
        public string mobile { get; set; }
        public string accountId { get; set; }
    }
}
