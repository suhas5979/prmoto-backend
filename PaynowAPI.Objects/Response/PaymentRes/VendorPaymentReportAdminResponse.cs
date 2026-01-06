using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
    { 
    public class VendorPaymentReportAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<VendorPaymentReportAdminItem> data { get; set; }
    }
    public class VendorPaymentReportAdminItem
    {
        [Key]
        public string tid { get; set; }
        public string DmtCharges { get; set; }
        public string TotalDebit { get; set; }
        public string dmt_deduction { get; set; }
        public string ReturnAmt { get; set; }
        public string tds { get; set; }
        public string rch_api_message { get; set; }
        public string fk_user_id { get; set; }
        public string username { get; set; }
        public string fk_api_id { get; set; }
        public string rch_mobile { get; set; }
        public string fk_provider_id { get; set; }
        public string dmt_pool_id { get; set; }
        public string Company { get; set; }
        public string Name { get; set; }
        public string rch_com_admin { get; set; }
        public string rch_com_cnf { get; set; }
        public string rch_com_distributer { get; set; }
        public string rch_com_retailer { get; set; }
        public string dmt_comission { get; set; }
        public string ttyp { get; set; }
        public string rch_operator_id { get; set; }
        public string ttypes { get; set; }
        public string utrno { get; set; }
        public string ApiResponse { get; set; }
        public string rch_transaction_id { get; set; }
        public string pdr_image { get; set; }
        public string rch_status_desc { get; set; }
        public string rch_indate { get; set; }
        public string remitterno { get; set; }
        public string rch_after_balance { get; set; }
        public string rch_amount { get; set; }
        public string rch_before_balance { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_name { get; set; }
        public string sales_user_mobile { get; set; }
        public string gggd { get; set; }
        public string dmt_transfer_date { get; set; }
    }
}
