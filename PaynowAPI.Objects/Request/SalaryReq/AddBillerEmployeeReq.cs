using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    public class AddBillerEmployeeReq
    {
        [Key]
     
        public string service_name { get; set; }
        public string provider_name { get; set; }
        public string consumer_id { get; set; }
        public string bill_amount { get; set; }
        public string bill_month { get; set; }
      


    }
}
