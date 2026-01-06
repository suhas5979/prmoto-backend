using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllPGReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllPGReportItem> data { get; set; }
    }
    public class GetAllPGReportItem
    {
        [Key]
        public string orderid { get; set; }
        public string fk_user_id { get; set; }
            public string status { get; set; }
            public string payment_indate { get; set; }
            public string message { get; set; }

            public string opening_bal { get; set; }
            public string amount { get; set; }
            public string closing_bal { get; set; }
            public string chages { get; set; }
            public string GST { get; set; }
            public string mode { get; set; }
            public string tid { get; set; }
            public string hash { get; set; }
            public string load_amount { get; set; }
            public string bank { get; set; }
            public string pg_name { get; set; }
            public string route_id { get; set; }
            public string route_name { get; set; }
            public string device { get; set; }
            public string us_code { get; set; }
            public string us_name { get; set; }
            public string us_mobile { get; set; }
            public string claim_status { get; set; }
            public string settlement_status { get; set; }
            public string extra { get; set; }

    }
}
