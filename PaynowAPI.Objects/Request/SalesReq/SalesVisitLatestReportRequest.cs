using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalesReq
{
    public class SalesVisitLatestReportRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string limit { get; set; }
    }
}
