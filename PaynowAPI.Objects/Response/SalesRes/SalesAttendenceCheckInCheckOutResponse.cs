using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{ 
    public class SalesAttendenceCheckInCheckOutResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public SalesAttendenceCheckInCheckOutItem data { get; set; }
    }
    public class SalesAttendenceCheckInCheckOutItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}
