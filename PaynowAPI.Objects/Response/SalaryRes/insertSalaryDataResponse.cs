using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class insertSalaryDataResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string result { get; set; }
    }

    public class insertSalaryData
    {
        [Key]
        public string Result { get; set; }
        public string Message { get; set; }
    }
}
