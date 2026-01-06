using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{


    public class GetAttendanceMarkResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAttendanceMarkItem> data { get; set; }
    }
    public class MarkList
    {
        // id  employee_id  attendance_date  attendance_status  month      year    employee_name   employee_mobile  employee_code  employee_designation  employee_department  employee_email

        [Key]
        public string id { get; set; }
        public string employee_id { get; set; }
        public string attendance_date { get; set; }
        public string attendance_status { get; set; }
        public string month { get; set; }
        public string year { get; set; }
        public string employee_name { get; set; }
        public string employee_mobile { get; set; }
        public string employee_code { get; set; }
        public string employee_designation { get; set; }
        public string employee_department { get; set; }
        public string employee_email { get; set; }
        public string employee_leave { get; set; }
        public string employee_present { get; set; }
    }

    public class GetAttendanceMarkItem
    {
        [Key]
        public string employee_name { get; set; }
        public string employee_mobile { get; set; }
        public string employee_code { get; set; }
        public string employee_designation { get; set; }
        public string employee_department { get; set; }
        public string employee_email { get; set; }
        public string employee_leave { get; set; }
        public string employee_present { get; set; }

        public List<GetAttendanceMarkItem2> data { get; set; }
    }
    public class GetAttendanceMarkItem2
    {
        [Key]
        public string attendance_date { get; set; }
        public string attendance_status { get; set; }
        public string month { get; set; }
        public string year { get; set; }
    }
}
