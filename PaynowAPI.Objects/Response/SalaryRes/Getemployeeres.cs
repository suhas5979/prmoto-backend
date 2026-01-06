using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class GetEmployeeRes
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<emplist> data { get; set; }
    }
    public class emplist
    {
        [Key]

        public string empid { get; set; }
        public string firm_id { get; set; }
        public string firstname { get; set; }
        public string middlename { get; set; }
        public string lastname { get; set; }
        public string mobile { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string emp_type { get; set; }
        public string address { get; set; }
        public string email { get; set; }
        public string dob { get; set; }
        public string joiningdate { get; set; }
        public string bankname { get; set; }
        public string bankifsc { get; set; }
        public string bankaccno { get; set; }


    }
}
