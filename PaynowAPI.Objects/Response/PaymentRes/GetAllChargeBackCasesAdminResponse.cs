using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{

    public class GetAllChargeBackCasesAdminResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllChargeBackCasesAdminItem> data { get; set; }

    }
    public class GetAllChargeBackCasesAdminItem
    {
        [Key]
        public string id { get; set; }
        // public string pk_chargeback_id { get; set; }
        // public string fk_user_id { get; set; }
        public string txn_id { get; set; }
        public string cust_name { get; set; }
        public string cust_mobile { get; set; }
        public string txn_amount { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string bank_ref { get; set; }
        public string chargeback_ref { get; set; }
        public string chargeback_date { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
        public string status { get; set; }
        public string kyc { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_mobile { get; set; }
        public string sales_user_name { get; set; }
    }
}
