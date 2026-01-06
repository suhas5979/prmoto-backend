using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SuperAdmin
{
    public class UserActivateDeactivateRequest
    {
        public string userid { get; set; }
        public string status { get; set; }
    }
}
