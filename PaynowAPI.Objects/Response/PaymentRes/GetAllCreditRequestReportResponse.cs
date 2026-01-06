using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllCreditRequestReportResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllCreditRequestReportItem> data { get; set; }

    }
    public class GetAllCreditRequestReportItem
    {
        [Key]
        public string pk_credit_id { get; set; }
        public string fk_user_id { get; set; }
        public string fk_refer_id { get; set; }
        public string credit_request_to { get; set; }
        public string credit_id { get; set; }
        public string credit_status { get; set; }
        public string credit_type { get; set; }
        public string load_amount { get; set; }
        public string remaining_credit { get; set; }
        
        public string approved_amount { get; set; }
        public string credit_remark { get; set; }
        public string credit_indate { get; set; }
        public string credit_update { get; set; }
        public string credit_update_remark { get; set; }
        public string credit_priority { get; set; }
        public string credit_updated_by { get; set; }
        public string credit_updated_id { get; set; }
        public string credit_user_type { get; set; }
        public string credit_bankid { get; set; }
        public string credit_utrno { get; set; }
        public string credit_paymode { get; set; }
        public string credit_parent_id { get; set; }
        public string pay_slip { get; set; }
        public string payment_date { get; set; }
        public string payment_bank_tid { get; set; }
        public string pending_remark { get; set; }
        public string approved_by_1 { get; set; }
        public string approved_by_2 { get; set; }
        public string? approved_by_3 { get; set; }
        public string approved_status_1 { get; set; }
        public string approved_status_2 { get; set; }
        public string? approved_status_3 { get; set; }
        public string us_code { get; set; }
        public string us_loginid { get; set; }
        public string us_name { get; set; }
        public string us_shop_name { get; set; }
        public string extra { get; set; }

    }
}
