using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.DMT
{
    public class GetUserActivityLogsRequest
    {
        public string adminid { get; set; }
        public string userid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string device { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}
