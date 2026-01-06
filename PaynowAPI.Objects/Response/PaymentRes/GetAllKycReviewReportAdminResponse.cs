using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllKycReviewReportAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllKycReviewReportAdminItem> data { get; set; }

    }
    public class GetAllKycReviewReportAdminItem
    {
        //     id  category_name           online_category_id  status  image   offline_status  web_icon  online_status  offline_category_id  
        [Key]
        public string id { get; set; }
        public string pan_verified { get; set; }
        public string aadhaar_verified { get; set; }
        public string home_address_verified { get; set; }
        public string shop_address_verified { get; set; }
        public string aadhaar_otp_verified { get; set; }
        public string indate { get; set; }
        public string update { get; set; }
        public string reviewed_by { get; set; }
        public string user_code { get; set; }
        public string user_mobile { get; set; }
        public string user_name { get; set; }
        public string sales_user_name { get; set; }
        public string sales_user_code { get; set; }
        public string sales_user_mobile { get; set; }
        public string kyc_status { get; set; }
        public string Extra { get; set; }
        public string aadhaar_verify_response { get; set; }


    }
}
