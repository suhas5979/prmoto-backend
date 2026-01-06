using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllVirtualTransactionsResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllVirtualTransactionsItem> data { get; set; }
    }

    public class GetAllVirtualTransactionsItem
    {
        [Key]
        public string utr { get; set; }
        public string mode { get; set; }
        public string virtual_account { get; set; }
        public string before_bal { get; set; }
        public string amount { get; set; }
        public string charges { get; set; }
        public string tds { get; set; }
        public string cgst { get; set; }
        public string sgst { get; set; }
        public string after_bal { get; set; }
        public string sender_account_no { get; set; }
        public string sender_account_name { get; set; }
        public string sender_account_ifsc { get; set; }
        public string sender_bank { get; set; }
        public string date { get; set; }
        public string refrence_no { get; set; }
        public string agent_id { get; set; }
        public string agent_mobile { get; set; }
        public string agent_name { get; set; }
        public string sales_user_name { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_mobile { get; set; }
    }
}
