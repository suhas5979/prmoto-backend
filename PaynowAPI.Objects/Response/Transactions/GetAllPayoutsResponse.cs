using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Transactions
{
    public class GetAllPayoutsSPResponse
    {
        [Key]
        public string id { get; set; }
        public string amount { get; set; }
        public string created_on { get; set; }
        public string status { get; set; }
        public string rrn { get; set; }
        public string account_no { get; set; }
        public string before_bal { get; set; }
        public string after_bal { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
    }

    public class GetAllPayoutsAdminSPResponse
    {
        [Key]
        public string id { get; set; }
        public string amount { get; set; }
        public string created_on { get; set; }
        public string status { get; set; }
        public string transaction_id { get; set; }
        public string rrn { get; set; }
        public string account_no { get; set; }
        public string before_bal { get; set; }
        public string after_bal { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        public string client_name { get; set; }
        public string business_name { get; set; }
        public string us_code { get; set; }
    }
}
