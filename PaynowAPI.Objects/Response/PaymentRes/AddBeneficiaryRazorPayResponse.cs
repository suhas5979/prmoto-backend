using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class AddBeneficiaryRazorPayResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AddBeneficiaryRazorPayItem data { get; set; }
    }

    public class AddBeneficiaryRazorPayItem
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class AddBeneficiaryRazorPayApiBankAccountItem
    {
        public string ifsc { get; set; }
        public string bank_name { get; set; }
        public string name { get; set; }
        public List<object> notes { get; set; }
        public string account_number { get; set; }
    }

    public class AddBeneficiaryRazorPayApiResponse
    {
        public string id { get; set; }
        public string entity { get; set; }
        public string contact_id { get; set; }
        public string account_type { get; set; }
        public AddBeneficiaryRazorPayApiBankAccountItem bank_account { get; set; }
        public object batch_id { get; set; }
        public bool active { get; set; }
        public int created_at { get; set; }
    }

    public class AddUPIBeneficiaryRazorPayApiResponse
    {
        public string id { get; set; }
        public string entity { get; set; }
        public string contact_id { get; set; }
        public string account_type { get; set; }
        public object batch_id { get; set; }
        public AddUPIBeneficiaryRazorPayItem vpa { get; set; }
        public bool active { get; set; }
        public int created_at { get; set; }
    }

    public class AddUPIBeneficiaryRazorPayItem
    {
        public string username { get; set; }
        public string handle { get; set; }
        public string address { get; set; }
    }

    public class RazorPayFundTransferApiNotesItem
    {
        public string note_key { get; set; }
    }

    public class RazorPayFundTransferApiResponse
    {
        public string id { get; set; }
        public string entity { get; set; }
        public string fund_account_id { get; set; }
        public string merchant_id { get; set; }
        public int amount { get; set; }
        public string currency { get; set; }
        public RazorPayFundTransferApiNotesItem notes { get; set; }
        public int fees { get; set; }
        public int tax { get; set; }
        public string status { get; set; }
        public string purpose { get; set; }
        public object utr { get; set; }
        public string mode { get; set; }
        public string reference_id { get; set; }
        public string narration { get; set; }
        public object batch_id { get; set; }
        public object failure_reason { get; set; }
        public int created_at { get; set; }
        public object scheduled_at { get; set; }
        public string fee_type { get; set; }
        public RazorPayFundTransferApiStatusDetailsItem status_details { get; set; }
    }

    public class RazorPayFundTransferApiStatusDetailsItem
    {
        public object reason { get; set; }
        public object description { get; set; }
        public object source { get; set; }
    }


}
