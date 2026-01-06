using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{

    public class AddAttendanceReportRequest
    {
        [Key]
        public string id { get; set; }
        public string month { get; set; }
        public string year { get; set; }

    }
}
