using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllDashboardReportRequest
    {
        [Required]
        public string fromdate { get; set; }
        [Required]
        public string todate { get; set; }
        public string service { get; set; }
        public string agent { get; set; }
        public string type { get; set; }
    }
}
