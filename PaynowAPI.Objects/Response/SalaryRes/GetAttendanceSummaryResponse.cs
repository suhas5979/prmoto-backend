using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
   

    public class GetAttendanceSummaryResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<AttendanceSummary> data { get; set; }
    }
    public class AttendanceSummary
    {
        [Key]
        public string id { get; set; }
        public string employee_id { get; set; }
        public string month { get; set; }
        public string year { get; set; }
        public string total_present { get; set; }
        public string total_absent { get; set; }



    }

}
