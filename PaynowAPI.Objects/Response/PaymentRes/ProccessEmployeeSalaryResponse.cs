using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class ProccessEmployeeSalaryResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
    }

    public class ProccessEmployeeSalaryItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
        public string accno { get; set; }
        public string ifsc { get; set; }
        public string name { get; set; }
    }

    // Id           Message  Extra            accno             ifsc         name 
}
