using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllDashboardChartDataResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllDashboardChartDataItem> data { get; set; }
    }
    public class GetAllDashboardChartDataItem
    {
        // service  success  failed  pending  refund  success_amount  failed_amount  pending_amount  refund_amount
        [Key]
        public string service { get; set; }
        public string success { get; set; }
        public string failed { get; set; }
        public string pending { get; set; }
        public string refund { get; set; }
        public string success_amount { get; set; }
        public string failed_amount { get; set; }
        public string pending_amount { get; set; }
        public string refund_amount { get; set; }
    }
}
