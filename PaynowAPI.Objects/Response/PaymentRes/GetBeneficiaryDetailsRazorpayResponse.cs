using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetBeneficiaryDetailsRazorpayResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetBeneficiaryDetailsRazorpayItem data { get; set; }
    }
    public class GetBeneficiaryDetailsRazorpayItem
    {
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        public string contact_no { get; set; }
        public string bene_mobile { get; set; }
        public string acc_no { get; set; }

        public string ifsc_code { get; set; }
        public string contact_id { get; set; }
        public string bank_name { get; set; }
        public string insert_date { get; set; }

        public string status { get; set; }
        public string provider_id { get; set; }
        public string provider_response { get; set; }
        public string cust_name { get; set; }
        public string bene_name { get; set; }
        public string cust_email { get; set; }
    }

    public class GetBeneficiaryDetailsRazorpayResponse2
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetBeneficiaryDetailsRazorpayItem> data { get; set; }
    }
}
