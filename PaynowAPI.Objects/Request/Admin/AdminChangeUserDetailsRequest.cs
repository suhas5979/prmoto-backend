using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class AdminChangeUserDetailsRequest
    {
    }
    public class AcivateClientRequest
    {
        public string adminId { get; set; }
        public string userid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class DeacivateClientRequest
    {
        public string adminId { get; set; }
        public string userid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}
