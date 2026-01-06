using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class ChangeOrderStatusRequest
    {
        public string adminId { get; set; }
        public string userid { get; set; }
        public string orderid { get; set; }
        public string status { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}
