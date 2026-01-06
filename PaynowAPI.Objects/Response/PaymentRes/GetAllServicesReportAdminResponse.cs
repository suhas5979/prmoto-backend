using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllServicesReportAdminResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllServicesReportAdminItem> data { get; set; }

    }
    public class GetAllServicesReportAdminItem
    {
        [Key]

        public string id { get; set; }
        public string rrn_no { get; set; }
        public string tid { get; set; }
        public string service { get; set; }
        public string date { get; set; }
        public string user_code { get; set; }
        public string user_type { get; set; }
        public string retailer_name { get; set; }
        public string retailer_number { get; set; }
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
        public string transaction_amount { get; set; }
        public string retailer_opening_balance { get; set; }
        public string retailer_comm { get; set; }
        public string retailer_percentage_comm { get; set; }
        public string retailer_tds { get; set; }
        public string retailer_sgst { get; set; }
        public string retailer_cgst { get; set; }


        public string dist_comm { get; set; }
        public string dist_percentage_comm { get; set; }
        public string dist_tds { get; set; }
        public string cnf_comm { get; set; }
        public string cnf_percentage_comm { get; set; }
        public string cnf_tds { get; set; }
        public string bumppy_charges { get; set; }
        public string retailer_closing_balance { get; set; }
        public string status { get; set; }
        public string plan { get; set; }
        public string refrenceId { get; set; }
        public string api_response { get; set; }

    }
}
