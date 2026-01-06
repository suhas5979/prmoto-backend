using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Reflection;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    
  
    public class AddEmployeeRequest
    {
        [Key]
 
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
