using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{


    public class GetGazatedHolidayResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<HolidayList> data { get; set; }
    }
    public class HolidayList
    {
        [Key]
        public string date { get; set; }
        public string Occasion { get; set; }
       

    }
}
