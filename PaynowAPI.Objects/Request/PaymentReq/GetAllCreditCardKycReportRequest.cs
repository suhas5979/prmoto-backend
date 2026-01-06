using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllCreditCardKycReportRequest
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string creditCard { get; set; }
        public string aadhaarNo { get; set; }
    }
}
