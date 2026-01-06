using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{

    public class EditEmployeeLeaveReq
    {
        [Key]
        public string id { get; set; }
        public string empid { get; set; }
        public string name { get; set; }
        public string department { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string reason { get; set; }

    }
}
