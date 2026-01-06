using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddEmployeeSalaryDetailsRequest
    {
        // _mobile VARCHAR(50),_name VARCHAR(50),_accno VARCHAR(200), _ifsc VARCHAR(100),_type VARCHAR(20),
        // _amount VARCHAR(20),_month VARCHAR(200)

        public string mobile { get; set; }
        public string name { get; set; }
        public string accno { get; set; }
        public string ifsc { get; set; }
        public string type { get; set; }
        public string amount { get; set; }
        public string month { get; set; }
        public string category { get; set; }
    }
}
