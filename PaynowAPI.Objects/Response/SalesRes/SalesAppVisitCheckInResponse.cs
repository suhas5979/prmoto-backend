using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class SalesAppVisitCheckInResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public Data data { get; set; }
        public class Data
        {
            public string id { get; set; }
            public string desc { get; set; }
            public string extra { get; set; }
        }
    }
}
