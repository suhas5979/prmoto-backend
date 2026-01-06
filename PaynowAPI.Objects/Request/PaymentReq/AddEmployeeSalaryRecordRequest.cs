using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddEmployeeSalaryRecordRequest
    {
        // _id VARCHAR(20), _employeeId VARCHAR(50),_month VARCHAR(50),_category VARCHAR(20) , _amount VARCHAR(20) , 
        // _status VARCHAR(20) , _step VARCHAR(20) , _adminId VARCHAR(20)
        public string id { get; set; }
        public string employeeId { get; set; }
        public string month { get; set; }
        public string category { get; set; }
        public string amount { get; set; }
        public string status { get; set; }
        public string step { get; set; }
        public string adminId { get; set; }
    }
}
