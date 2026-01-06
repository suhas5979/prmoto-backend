using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class SalesLeaveSubmitResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public SalesLeaveSubmitItem data { get; set; }
        public class SalesLeaveSubmitItem
        {
            [Key]
            public string Result { get; set; }
            public string Message { get; set; }
            public string extra { get; set; }
        }
    }
}
