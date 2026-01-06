using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Apritraxt.Admin.aeps
{
    public class GetAEPSReportAdminResponseModel
    {

        public string status { get; set; }
        public string msg { get; set; }

        public List<Data> data { get; set; }
        public Data2 data2 { get; set; }
        public class Data
        {
            public string id { get; set; }
            public string fk_user_id { get; set; }
            public string username { get; set; }
            public string dates { get; set; }
            public string rch_mobile { get; set; }
            public string tid { get; set; }
            public string ttyp { get; set; }
            public string Name { get; set; }
            public string fk_api_id { get; set; }
            public string rch_com_admin { get; set; }
            public string rch_com_cnf { get; set; }
            public string rch_com_distributer { get; set; }
            public string rch_com_retailer { get; set; }
            public string rch_before_balance { get; set; }
            public string rch_transaction_id { get; set; }
            public string rch_operator_id { get; set; }
            public string fk_provider_id { get; set; }
            public string rch_status_desc { get; set; }
            public string rch_indate { get; set; }
            public string rch_api_message { get; set; }
            public string Company { get; set; }
            public string rch_after_balance { get; set; }
            public string rch_amount { get; set; }
            public string sales_user_code { get; set; }
            public string sales_user_name { get; set; }
            public string sales_user_mobile { get; set; }
            public string txn_id { get; set; }
            public string bank_rrn { get; set; }
            public string shop_pin_code { get; set; }
            public string shop_city { get; set; }
            public string shop_state { get; set; }

        }

        public class Data2
        {
            public string Success { get; set; }
            public string Fail { get; set; }
            public string Pending { get; set; }
            public string Refund { get; set; }
            public string SuccessRecharge { get; set; }
            public string FailRecharge { get; set; }
            public string PendingRecharge { get; set; }
            public string RefundRecharge { get; set; }

        }



    }

    public class GetAEPSReportAdminResponseModelSP
    {
        public string id { get; set; }
        public string dates { get; set; }
        public string rch_status_desc { get; set; }
        public string fk_provider_id { get; set; }
    }
}
