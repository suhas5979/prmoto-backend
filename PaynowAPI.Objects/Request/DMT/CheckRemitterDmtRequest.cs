using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.DMT
{
    public class CheckRemitterDmtRequest
    {
        public string userid { get; set; }
        public string mobile { get; set; }
        public string device { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }
}
