using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetPGSettlementReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetPGSettlementReportItem> data { get; set; }

    }
    public class GetPGSettlementReportItem
    {
        // id  order_id      ack_no          date                   amount  status  api_message  user_name                 user_mobile  user_code  sales_user_name  sales_user_mobile  sales_user_code
        [Key]
        public string id { get; set; }
        public string rch_before_balance { get; set; }
        public string rch_amount { get; set; }
        public string rch_after_balance { get; set; }
        public string status { get; set; }
        public string rch_api_message { get; set; }
        public string rch_status_desc { get; set; }
        public string rch_transaction_id { get; set; }
        public string rch_indate { get; set; }
        public string rch_com_retailer { get; set; }
        public string credited_com_ret { get; set; }
        public string rch_com_distributer { get; set; }
        public string credited_com_dist { get; set; }
        public string rch_com_cnf { get; set; }
        public string credited_com_cnf { get; set; }
        public string rch_other_charges { get; set; }
        public string rch_recharge_date { get; set; }
        public string rch_account_no { get; set; }
        public string rch_ifsc_code { get; set; }
        public string tds_retailer { get; set; }
        public string tds_dist { get; set; }
        public string tds_cnf { get; set; }
        public string device { get; set; }
        public string rch_charges { get; set; }
        public string ret_gst { get; set; }
        public string user_name { get; set; }
        public string user_mobile { get; set; }
        public string user_code { get; set; }
        public string sales_user_name { get; set; }
        public string sales_user_mobile { get; set; }
        public string sales_user_code { get; set; }
        public string bumppy_plan { get; set; }
        public string payu_id { get; set; }
        public string api_route { get; set; }
        public string api_route_name { get; set; }
        public string extra { get; set; }

    }
}
