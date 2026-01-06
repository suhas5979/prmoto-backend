using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllCreditRequestReportSalesRequest
    {
        public string userid { get; set; }
        [Required]
        public string fromDate { get; set; }
        [Required]
        public string toDate { get; set; }
    }
}
