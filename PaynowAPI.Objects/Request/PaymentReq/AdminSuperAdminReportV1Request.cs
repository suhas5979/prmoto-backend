using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AdminSuperAdminReportV1Request
    {
        public string service { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
