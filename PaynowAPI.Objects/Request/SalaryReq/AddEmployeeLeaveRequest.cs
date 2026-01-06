using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{

    public class AddEmployeeLeaveRequest
    {
        [Key]

        public string empid { get; set; }
        public string category { get; set; }
        public string discription { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string status { get; set; }

    }
}
