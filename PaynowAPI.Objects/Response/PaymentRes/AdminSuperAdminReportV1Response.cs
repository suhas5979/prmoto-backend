using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AdminSuperAdminReportV1Response
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<AdminSuperAdminReportV1Item> data { get; set; }

    }

    public class AdminSuperAdminReportV1Item
    {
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
        public string retailer_opening_balance { get; set; }
        public string retailer_closing_balance { get; set; }
        public string transaction_amount { get; set; }
        public string txn_charges_with_GST { get; set; }
        public string txn_charges_wo_GST { get; set; }
        public string txn_GST { get; set; }
        public string vendor_charges_wo_GST { get; set; }

        public string vendor_per_charges_wo_GST { get; set; }
        public string vendor_GST { get; set; }
        public string vendor_comm { get; set; }
        public string bank_charges_wo_GST { get; set; }
        public string bank_charges { get; set; }
        public string bank_GST { get; set; }
        public string Retailer_comm { get; set; }
        public string D_comm { get; set; }
        public string MD_comm { get; set; }
        public string Retailer_tds { get; set; }
        public string MD_tds { get; set; }

        public string D_per_comm { get; set; }

        public string MD_per_comm { get; set; }
        public string payin_earning { get; set; }
        public string Total_earning_wo_tax { get; set; }
        public string company_GST { get; set; }
        public string Net_Income { get; set; }
        public string slab { get; set; }
        public string vendor_name { get; set; }
        public string Tariff_id { get; set; }
        public string status { get; set; }

    }
}
