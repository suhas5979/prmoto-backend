using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class SalesAppUserListResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<SalesAppUserListItem> data { get; set; }
    }
    public class SalesAppUserListItem
    {
        // user_code  user_mobile  user_name          user_type   total_onboarding  total_active  total_inactive  total_visit  total_kyc_approved  total_kyc_rejected  total_kyc_pending 
        [Key]
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string user_type { get; set; }
        public string total_onboarding { get; set; }
        public string total_active { get; set; }
        public string total_inactive { get; set; }
        public string total_visit { get; set; }
        public string total_kyc_approved { get; set; }
        public string total_kyc_rejected { get; set; }
        public string total_kyc_pending { get; set; }
    }
}
