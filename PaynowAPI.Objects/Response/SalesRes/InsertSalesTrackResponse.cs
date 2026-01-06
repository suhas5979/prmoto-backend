using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class InsertSalesTrackResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public InsertSalesTrackItem result { get; set; }
        public class InsertSalesTrackItem
        {
            [Key]
            public string Result { get; set; }
            public string Message { get; set; }
            public string extra { get; set; }
        }
    }

}
