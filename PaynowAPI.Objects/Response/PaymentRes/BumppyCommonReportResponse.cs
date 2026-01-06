using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class BumppyCommonReportResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<BumppyCommonReportItem> data { get; set; }
    }

    public class BumppyCommonReportItem
    {

        public string rrn_no { get; set; }
        [Key]
        public string tid { get; set; }
        public string service { get; set; }
        public string date { get; set; }
        public string agent_id { get; set; }
        public string user_type { get; set; }
        public string retailer_name { get; set; }
        public string retailer_mobile { get; set; }
        public string onboarding_date { get; set; }
        public string kyc_status { get; set; }
        public string dist_name { get; set; }
        public string dist_code { get; set; }
        public string dist_mobile { get; set; }
        public string cnf_name { get; set; }
        public string cnf_code { get; set; }
        public string cnf_mobile { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_name { get; set; }
        public string sales_user_mobile { get; set; }
        public string sales_user_city { get; set; }
        public string retailer_transaction_amount { get; set; }
        public string retailer_opening_bal { get; set; }
        public string retailer_commission { get; set; }
        public string retailer_tds { get; set; }
        public string retailer_sgst { get; set; }
        public string retailer_cgst { get; set; }
        public string dist_commission { get; set; }
        public string dist_tds { get; set; }
        public string dist_sgst { get; set; }
        public string dist_cgst { get; set; }
        public string cnf_commission { get; set; }
        public string cnf_tds { get; set; }
        public string cnf_sgst { get; set; }
        public string cnf_cgst { get; set; }
        public string bumppy_charges { get; set; }
        public string retailer_closing_bal { get; set; }
        public string status { get; set; }
    }

}
