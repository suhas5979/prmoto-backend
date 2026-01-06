using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    public class updatetSalaryDataRequest
    {

       [Key]
        public string record_id { get; set; }
        public string empid { get; set; }
        public string salaryamount { get; set; }
        public string category { get; set; }
        public string pf { get; set; }
        public string month { get; set; }


    }
}
