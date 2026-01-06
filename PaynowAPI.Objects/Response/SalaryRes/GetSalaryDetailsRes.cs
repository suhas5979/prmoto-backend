using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    
    public class GetSalaryDetailsRes
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<SalaryList> data { get; set; }
    }
    public class SalaryList
    {
        [Key]
        public string pk_s_id { get; set; }
        public string empid { get; set; }
        public string basicpay { get; set; }
        public string hra { get; set; }
        public string travel_allowance { get; set; }
        public string medical_allowance { get; set; }
        public string totalsalary { get; set; }



    }
}
