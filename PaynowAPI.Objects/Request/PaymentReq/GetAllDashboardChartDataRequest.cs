using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllDashboardChartDataRequest
    {
        [Required]
        public string interval { get; set; }
    }
}
