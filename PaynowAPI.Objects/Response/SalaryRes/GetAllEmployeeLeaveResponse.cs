using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
   
    public class GetAllEmployeeLeaveResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<AllLeaveSummary> data { get; set; }
    }
    public class AllLeaveSummary
    {
        [Key]
        public string pk_leave_id { get; set; }
        public string empid { get; set; }
        public string employee_name { get; set; }
        public string leave_category { get; set; }
        public string leave_description { get; set; }
        public string form_date { get; set; }
        public string to_date { get; set; }
        public string status { get; set; }



    }
}
