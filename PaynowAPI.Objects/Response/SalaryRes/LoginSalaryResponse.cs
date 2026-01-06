using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class LoginSalaryResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<LoginSalaryDetails> data { get; set; }
    }
    public class LoginSalaryDetails
    {
        [Key]

       // Id Message        us_loginid us_name     us_email us_type  organisation
        public string Id { get; set; }
        public string Message { get; set; }
        public string us_loginid { get; set; }
        public string us_name { get; set; }
        public string us_email { get; set; }
        public string us_type { get; set; }
        public string organisation { get; set; }
     


    }
}
