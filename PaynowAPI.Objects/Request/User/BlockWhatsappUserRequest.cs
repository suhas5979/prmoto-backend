using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class BlockWhatsappUserRequest
    {
        public string userid { get; set; }
        public string mobile { get; set; }
        public string name { get; set; }
    }

    public class UnBlockWhatsappUserRequest
    {
        public string userid { get; set; }
        public string mobile { get; set; }
    }

    public class GetBlockWhatsappUserRequest
    {
        public string userid { get; set; }
    }

}
