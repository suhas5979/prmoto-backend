using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.SalesReq
{
    public class SalesAppUserReportRequest
    {
        [Required]
        public string employeeId { get; set; }
        [Required]
        public string userid { get; set; }
        public string interval { get; set; }
        [Required]
        public string type { get; set; }
    }
}
