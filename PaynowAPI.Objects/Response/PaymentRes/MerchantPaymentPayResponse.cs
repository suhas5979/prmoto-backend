using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class MerchantPaymentPayResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string tid { get; set; }
        public string refId { get; set; }

    }
    public class MerchantPaymentPayItem
    {

        // id  bn_remitter_no  bn_bene_name       bn_bene_mobile  bn_acc_no         bn_bank_name             bn_indate            bn_verify_status
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string tid { get; set; }
        public string accno { get; set; }
        public string ifsc { get; set; }
        public string mobile { get; set; }
        public string remitter_mobile { get; set; }
        public string bankName { get; set; }
        public string beneName { get; set; }


    }

    public class MerchantPaymentPayUpdateItem
    {

        // id  bn_remitter_no  bn_bene_name       bn_bene_mobile  bn_acc_no         bn_bank_name             bn_indate            bn_verify_status
        [Key]
        public string Y { get; set; }


    }

    public class MerchantPaymentPayResponseUpdateModel
    {

        /*
            objProp.Query = "dmt_insert_transaction";
        MySqlParameter[] para = new MySqlParameter[22];
        para[0] = new MySqlParameter("_trans_id", prop.tid);
        para[1] = new MySqlParameter("_recipient_id", prop.recipient_id);
        para[2] = new MySqlParameter("_customer_id", prop.customer_id);
        para[3] = new MySqlParameter("_amount", prop.amount);
        para[4] = new MySqlParameter("_fee", prop.fee);
        para[5] = new MySqlParameter("_tax", "0");//prop.service_tax == 
        para[6] = new MySqlParameter("_status", prop.tx_status);
        para[7] = new MySqlParameter("_trans_desc", prop.txstatus_desc);
        para[8] = new MySqlParameter("_cliend_id", prop.client_ref_id);
        para[9] = new MySqlParameter("_response", prop.eko_response);
        para[10] = new MySqlParameter("_totalamt", prop.amount);//prop.collectable_amount
        para[11] = new MySqlParameter("_remitter_number", prop.utility_acc_no);
        para[12] = new MySqlParameter("_remitter_name", prop.sender_name);
        para[13] = new MySqlParameter("_client_name", prop.recipient_name);
        para[14] = new MySqlParameter("_client_number", prop.account);
        para[15] = new MySqlParameter("_api_balance", prop.balance);
        para[16] = new MySqlParameter("_trans_bank", prop.bank);
        para[17] = new MySqlParameter("_remitter_limit", prop.remaining_limit_before_pan_required);
        para[18] = new MySqlParameter("_trans_type", prop.channel);
        para[19] = new MySqlParameter("_trans_channel", prop.channel_desc);
        para[20] = new MySqlParameter("_bank_ref_id", prop.bank_ref_num);
        para[21] = new MySqlParameter("_ekoResponse", prop.mdr);
        objProp.Result = Convert.ToString(DataLayer.ExecuteScalar(ConfigurationManager.ConnectionStrings["myDB"].ToString(), CommandType.StoredProcedure, objProp.Query, para)); 
         * */
        [Key]
        public string tid { get; set; }
        public string recipient_id { get; set; }
        public string customer_id { get; set; }
        public string amount { get; set; }
        public string fee { get; set; }
        public string service_tax { get; set; }
        public string tx_status { get; set; }
        public string txstatus_desc { get; set; }
        public string client_ref_id { get; set; }
        public string eko_response { get; set; }
        public string utility_acc_no { get; set; }
        public string sender_name { get; set; }
        public string recipient_name { get; set; }
        public string account { get; set; }
        public string balance { get; set; }
        public string bank { get; set; }
        public string remaining_limit_before_pan_required { get; set; }
        public string channel { get; set; }
        public string channel_desc { get; set; }
        public string bank_ref_num { get; set; }
        public string mdr { get; set; }


    }

    public class MerchantPaymentPayResponseUpdateModel2
    {
        public class Data
        {
            public string customerId { get; set; }
            public string name { get; set; }
            public string bankName { get; set; }
            public string clientRefId { get; set; }
            public string txnId { get; set; }
            public string impsRespCode { get; set; }
            public string accountNumber { get; set; }
            public string ifscCode { get; set; }
        }

        public class Root
        {
            public string errorMsg { get; set; }
            public string errorCode { get; set; }
            public Data data { get; set; }
            public string Reason { get; set; }
        }
    }

    public class MerchantPaymentPayResponseUpdateModel3
    {
        public class Rootobject
        {
            public string message { get; set; }
            public int response_type_id { get; set; }
            public int response_status_id { get; set; }
            public int status { get; set; }
            public string Tid { get; set; }
            public Data data { get; set; }
        }

        public class Data
        {
            public string tx_status { get; set; }
            public string debit_user_id { get; set; }
            public string tds { get; set; }
            public string txstatus_desc { get; set; }
            public string fee { get; set; }
            public string total_sent { get; set; }
            public string channel { get; set; }
            public string collectable_amount { get; set; }
            public string utility_acc_no { get; set; }
            public string sender_name { get; set; }
            public string ekyc_enabled { get; set; }
            public double remaining_limit_before_pan_required { get; set; }
            public string tid { get; set; }
            public string bank { get; set; }
            public string utrnumber { get; set; }
            public string balance { get; set; }
            public string totalfee { get; set; }
            public string next_allowed_limit { get; set; }
            public string is_otp_required { get; set; }
            public string aadhar { get; set; }
            public string currency { get; set; }
            public string commission { get; set; }
            public string state { get; set; }
            public string bank_ref_num { get; set; }
            public string recipient_id { get; set; }
            public DateTime timestamp { get; set; }
            public string amount { get; set; }
            public int pan_required { get; set; }
            public string pinNo { get; set; }
            public string payment_mode_desc { get; set; }
            public string channel_desc { get; set; }
            public string last_used_okekey { get; set; }
            public string client_ref_id { get; set; }
            public string npr { get; set; }
            public string service_tax { get; set; }
            public string paymentid { get; set; }
            public string mdr { get; set; }
            public string recipient_name { get; set; }
            public string customer_id { get; set; }
            public string account { get; set; }
            public string kyc_state { get; set; }
            public string eko_response { get; set; }
        }


    }


}
