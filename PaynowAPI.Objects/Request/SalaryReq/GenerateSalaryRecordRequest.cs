using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    public class GenerateSalaryRecordRequest
    {
        [Key]
        public string empid { get; set; }
        public string month { get; set; }
        public string year { get; set; }
        public string category { get; set; }

    }
}
