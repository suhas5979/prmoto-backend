using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllServicesReportAdminRequest
    {
        [Required]
        public string fromdate { get; set; }
        [Required]
        public string todate { get; set; }
        [Required]
        public string service { get; set; }
    }
}
