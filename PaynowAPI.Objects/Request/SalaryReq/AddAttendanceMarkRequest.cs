using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
  

    public class AddAttendanceMarkRequest
    {
        [Key]
        public string id { get; set; }
        public string attendance_date { get; set; }
        public string attendance_status { get; set; }
  
    }
}
