using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class GetAllHolidaysResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllHolidaysItem> data { get; set; }
    }
    public class GetAllHolidaysItem
    {
        [Key]
        public string date { get; set; }
        public string description { get; set; }
        public string type { get; set; }
        public string month { get; set; }
    }
}
