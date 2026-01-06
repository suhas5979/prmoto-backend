using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class SalesProfileUpdateResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public SalesProfileUpdateItem result { get; set; }
        public class SalesProfileUpdateItem
        {
            [Key]
            public string Result { get; set; }
            public string Message { get; set; }
            public string extra { get; set; }
        }
    }
}
