using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetLocationReportSalesRequest
    {
        
        public string userid { get; set; }
        public string adminid { get; set; }
        [Required]
        public string fromdate { get; set; }
        [Required]
        public string todate { get; set; }
    }
}
