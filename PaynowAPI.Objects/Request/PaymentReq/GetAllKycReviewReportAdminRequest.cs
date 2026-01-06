using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllKycReviewReportAdminRequest
    {
        public string userid { get; set; }
        public string adminid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
