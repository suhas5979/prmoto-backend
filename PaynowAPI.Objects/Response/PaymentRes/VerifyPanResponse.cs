using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class VerifyPinResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public VerifyPinItem data { get; set; }
    }
    public class VerifyPinItem
    {
        [Key]
        public int pk_user_id { get; set; }
        public string us_code { get; set; }
        public string us_loginid { get; set; }
        public string us_email { get; set; }
        public string shopname { get; set; }
        public string us_type { get; set; }
        public string distributor { get; set; }
        public string dist_name { get; set; }
        public string dist_number { get; set; }
        public decimal balance { get; set; }
        public string us_company { get; set; }
        public bool IsPassChange { get; set; }
        public bool IsUserActive { get; set; }
        public string fingpay_onboard_status { get; set; }
        public string fingpay_ekyc_status { get; set; }
        public string Bumppy_onboarding_status { get; set; }
        public string Bumppy_ekyc_status { get; set; }
        public string Bankit_onboarding_status { get; set; }
        public string Bankit_ekyc_status { get; set; }
        public string Id { get; set; }
        public string Message { get; set; }

    }

}
