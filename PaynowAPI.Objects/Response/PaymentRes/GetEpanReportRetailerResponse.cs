using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetEpanReportRetailerResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetEpanReportRetailerItem> data { get; set; }

    }
    public class GetEpanReportRetailerItem
    {
        // id  order_id      ack_no          date                   amount  status  api_message  user_name                 user_mobile  user_code  sales_user_name  sales_user_mobile  sales_user_code
        [Key]
        public string id { get; set; }
        public string order_id { get; set; }
        public string ack_no { get; set; }
        public string date { get; set; }
        public string amount { get; set; }
        public string status { get; set; }
        public string api_message { get; set; }
        public string user_name { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string sales_user_name { get; set; }
        public string sales_user_mobile { get; set; }
        public string sales_user_code { get; set; }

    }
}
