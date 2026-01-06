using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class GetPosOrdersRequest
    {
        public string userid { get; set; }
        public List<string> status { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
    }

    public class GetPosOrdersV3Request
    {
        public string userid { get; set; }
        public string status { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string pageIndex { get; set; }
        public string recordsPerPage { get; set; }
    }
}
