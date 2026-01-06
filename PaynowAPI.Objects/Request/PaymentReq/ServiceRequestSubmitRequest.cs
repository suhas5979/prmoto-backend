using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ServiceRequestSubmitRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string service_id { get; set; }
        [Required]
        public string service_name { get; set; }
        public string remark { get; set; }
    }
}
