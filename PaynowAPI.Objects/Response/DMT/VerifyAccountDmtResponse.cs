using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class VerifyAccountDmtResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public verifyAccount.RootObject data { get; set; }
    }

    public class VerifyAccountDmtSPResponse
    {
        public string id { get; set; }
    }


    public class verifyAccount
    {
        public class Data
        {
            public string account { get; set; }
            public string bank { get; set; }
            public string recipient_name { get; set; }
            public string is_name_editable { get; set; }
            public string tid { get; set; }
            public double amount { get; set; }
            public double fee { get; set; }
            public string is_ifsc_required { get; set; }
            public string ifsc { get; set; }
            public string aadhar { get; set; }
        }

        public class RootObject
        {
            public string message { get; set; }
            public int response_type_id { get; set; }
            public int response_status_id { get; set; }
            public int status { get; set; }
            public Data data { get; set; }
        }

    }

    public class SendMoney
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

    public class PaynnowFundTransaction
    {
        public class Data
        {
            public string transactionDate { get; set; }
            public string transferAmount { get; set; }
            public string transferCurrencyCode { get; set; }
            public string productCode { get; set; }
            public string paymentMode { get; set; }
            public string sorTxnId { get; set; }
            public string orgTxnId { get; set; }
            public string txnRespCode { get; set; }
            public string txnErrorCode { get; set; }
            public string txnErrorMsg { get; set; }
            public string beneficiaryName { get; set; }
            public string rrn { get; set; }
        }

        public class Root
        {
            public string responseCode { get; set; }
            public string responseMsg { get; set; }
            public string txnId { get; set; }
            public Data data { get; set; }
            public List<ErrorResponse> errorResponse { get; set; }
        }

        public class ErrorResponse
        {
            public string errorCode { get; set; }
            public string errorMsg { get; set; }
            public List<object> fieldName { get; set; }
        }

    }

}
