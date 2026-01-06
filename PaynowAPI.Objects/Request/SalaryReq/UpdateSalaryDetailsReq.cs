using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    public class UpdateSalaryDetailsReq
    {
        [Key]

        public string pk_s_id { get; set; }
        public string fk_emp_id { get; set; }
        public string basicpay { get; set; }
        public string hra { get; set; }
        public string travel_allowance { get; set; }
        public string medical_allowance { get; set; }
        public string totalsalary { get; set; }
    }
}
