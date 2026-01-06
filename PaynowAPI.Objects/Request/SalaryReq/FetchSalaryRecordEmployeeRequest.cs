using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    public class FetchSalaryRecordEmployeeRequest
    {
        [Key]
        public string empid { get; set; }
        public string month { get; set; }
    }
}
