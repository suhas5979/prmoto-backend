using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
 
    public class AddFirmBillerRequest
    {
        [Key]
        public string firmid { get; set; }
        public string amount { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string consumerid { get; set; }
        public string paramsList { get; set; }
        public string refno { get; set; }
        public string month { get; set; }
        public string mobile { get; set; }
    }
}
