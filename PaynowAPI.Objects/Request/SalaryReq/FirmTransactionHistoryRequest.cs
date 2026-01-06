using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    public class FirmTransactionHistoryRequest
    {
        public string fk_emp_id { get; set; }   
        public string month { get; set; }   
        public string amount { get; set; }   
        public string status { get; set; }   
        public string category { get; set; }   
    }
}
