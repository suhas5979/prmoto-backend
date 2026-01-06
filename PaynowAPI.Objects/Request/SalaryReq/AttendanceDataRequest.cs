using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{

    public class AttendanceDataRequest
    {
        [Key]
        public string empid { get; set; }
        public string total_present { get; set; }
        public string total_absent { get; set; }
        public string month { get; set; }
        public string employee_code { get; set; }

    }
}
