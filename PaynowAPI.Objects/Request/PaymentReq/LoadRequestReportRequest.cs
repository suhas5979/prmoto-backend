using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class LoadRequestReportRequest
    {
        [Required]
        public string fromdate { get; set; }
        [Required]
        public string todate { get; set; }
        public string userid { get; set; }
    }
}
