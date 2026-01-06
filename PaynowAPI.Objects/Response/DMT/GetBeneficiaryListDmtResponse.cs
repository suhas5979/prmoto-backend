using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class GetBeneficiaryListDmtResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AksGetBeneficiaryList.RootObject data { get; set; }
        public List<AksGetBeneficiaryList.RecipientList> beneficiaryList { get; set; }


    }

    public class GetBeneficiaryListDmtSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }


    public class GetPaynnowBeneBankIT
    {
        public class BeneficiaryDetail
        {
            public string masterBeneficiaryId { get; set; }
            public string masterCustomerId { get; set; }
            public string mobileNo { get; set; }
            public string accountNo { get; set; }
            public string ifscCode { get; set; }
            public string productId { get; set; }
            public string productCode { get; set; }
            public string title { get; set; }
            public string name { get; set; }
            public string mName { get; set; }
            public string lName { get; set; }
            public string dailyLimit { get; set; }
            public string monthlyLimit { get; set; }
            public string dailyCount { get; set; }
            public string monthlyCount { get; set; }
            public string masterStatus { get; set; }
            public string status { get; set; }
            public string address1 { get; set; }
            public string pincode { get; set; }
            public string city { get; set; }
            public string country { get; set; }
            public string isVerifiedBenName { get; set; }

            public string verifiedBenName { get; set; }
            public string bankid { get; set; }
            public string bankname { get; set; }
        }

        public class Data
        {
            public List<BeneficiaryDetail> beneficiaryDetails { get; set; }
        }

        public class Root
        {
            public string responseCode { get; set; }
            public string responseMsg { get; set; }
            public string txnId { get; set; }
            public Data data { get; set; }
            public List<object> errorResponse { get; set; }
        }
    }

    public class AksGetBeneficiaryList
    {
        public class three
        {
            public int pipe { get; set; }
            public int status { get; set; }
        }

        public class Pipes
        {
            public three three { get; set; }
        }

        public class RecipientList
        {
            public int channel_absolute { get; set; }
            public int available_channel { get; set; }
            public string account_type { get; set; }
            public int ifsc_status { get; set; }
            public string is_self_account { get; set; }
            public int channel { get; set; }
            public int is_imps_scheduled { get; set; }
            public string recipient_id_type { get; set; }
            public string imps_inactive_reason { get; set; }
            public int allowed_channel { get; set; }
            public int is_verified { get; set; }
            public string bank { get; set; }
            public string is_otp_required { get; set; }
            public string recipient_mobile { get; set; }
            public string recipient_name { get; set; }
            public string ifsc { get; set; }
            public string account { get; set; }
            public Pipes pipes { get; set; }
            public string recipient_id { get; set; }
            public int is_rblbc_recipient { get; set; }
            public string recipient_info { get; set; }
            public string isVerifiedBenName { get; set; }

            public string bankid { get; set; }
            public string bankname { get; set; }

            // Add By Suhas
            public string dailyLimit { get; set; }
            public string monthlyLimit { get; set; }
            public string dailyCount { get; set; }
            public string monthlyCount { get; set; }
            public string beneficiaryStatus { get; set; }

        }

        public class Data
        {
            public int pan_required { get; set; }
            public List<RecipientList> recipient_list { get; set; }
            public decimal remaining_limit_before_pan_required { get; set; }
        }

        public class RootObject
        {
            public int response_status_id { get; set; }
            public Data data { get; set; }
            public int response_type_id { get; set; }
            public string message { get; set; }
            public string status { get; set; }
            public string refundable { get; set; }
            public string totaldebit { get; set; }
            public string service_charge { get; set; }
            public string amount { get; set; }
            public string remitterlimit { get; set; }
        }
    }


}
