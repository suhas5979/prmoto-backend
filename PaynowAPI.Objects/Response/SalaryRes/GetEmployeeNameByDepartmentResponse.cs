using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class GetEmployeeNameByDepartmentResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<nameList> data { get; set; }
    }
    public class nameList
    {

        [Key]
        public string id { get; set; }
        public string firmid { get; set; }
        public string firstname { get; set; }
        public string middlename { get; set; }
        public string lastname { get; set; }
        public string mobile { get; set; }
        public string empcode { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string address { get; set; }
        public string email { get; set; }
        public string dob { get; set; }
        public string epf_no { get; set; }
        public string aadharno { get; set; }
        public string panno { get; set; }
        public string joiningdate { get; set; }
     }

}
