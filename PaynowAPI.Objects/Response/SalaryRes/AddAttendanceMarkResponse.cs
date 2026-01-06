using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{

    public class AddAttendanceMarkResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string data { get; set; }
    }

    public class AttendanceRes
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}
