using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Transactions
{
    public class GetTransactionsReportRequest
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }

    public class GetTransactionsReportV1Request
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string paymentMode { get; set; }
    }

    public class GetTransactionsAnalyticsRequest
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
