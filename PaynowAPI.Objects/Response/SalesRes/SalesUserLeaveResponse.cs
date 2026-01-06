using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class SalesUserLeaveResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<SalesUserLeaveItem> data { get; set; }
    }
    public class SalesUserLeaveItem
    {
        [Key]
        public string reason { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
        public string approve_by_1 { get; set; }
        public string approve_by_2 { get; set; }
    }
}
