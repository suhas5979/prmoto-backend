using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{ 
    public class SalesAppVisitCheckOutResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public SalesAppVisitCheckOutItem data { get; set; }
        public class SalesAppVisitCheckOutItem
        {
            public string id { get; set; }
            public string desc { get; set; }
            public string extra { get; set; }
        }
    }
}
