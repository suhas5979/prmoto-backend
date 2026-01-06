using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SalesReq
{
    public class SalesLeaveSubmitRequest
    {
        public string userid { get; set; }
        public string reason { get; set; }
        public string description { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
