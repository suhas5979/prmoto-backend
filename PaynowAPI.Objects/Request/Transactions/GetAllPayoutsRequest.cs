using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Transactions
{
    public class GetAllPayoutsRequest
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }

    public class GetUpiReportPaynnowRequest
    {
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }

    public class GetUpiReportPaynnowAPIRequest
    {
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string ttype { get; set; }
    }

}
