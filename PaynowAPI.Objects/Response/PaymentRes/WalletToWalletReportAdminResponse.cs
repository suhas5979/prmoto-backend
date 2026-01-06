using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class WalletToWalletReportAdminResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<WalletToWalletReportAdminItem> data { get; set; }

    }
    public class WalletToWalletReportAdminItem
    {

        // id  bn_remitter_no  bn_bene_name       bn_bene_mobile  bn_acc_no         bn_bank_name             bn_indate            bn_verify_status
        [Key]
        public string fk_sender_id { get; set; }
        public string user_name { get; set; }
        public string user_code { get; set; }
        public string dates { get; set; }
        public string rch_mobile { get; set; }
        public string rch_transaction_id { get; set; }
        public string id { get; set; }
        public string service { get; set; }
        public string Name { get; set; }
        public string fk_api_id { get; set; }
        public string rch_com_admin { get; set; }
        public string rch_com_cnf { get; set; }
        public string rch_com_distributer { get; set; }
        public string rch_com_retailer { get; set; }
        public string rch_before_balance { get; set; }
        public string rch_status_desc { get; set; }
        public string rch_indate { get; set; }
        public string rch_api_message { get; set; }
        public string rch_after_balance { get; set; }
        public string rch_amount { get; set; }
        public string shop_pin_code { get; set; }
        public string shop_city { get; set; }
        public string shop_state { get; set; }
        public string tds_retailer { get; set; }
        public string tds_dist { get; set; }
        public string tds_cnf { get; set; }
        public string rch_charges { get; set; }
        public string gst { get; set; }
        public string Extra { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_name { get; set; }
        public string sales_user_mobile { get; set; }
        public string receiver_code { get; set; }
        public string receiver_name { get; set; }
        public string receiver_mobile { get; set; }


    }
}
