using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UpdateKycReviewDetailsAdminRequest
    {
        [Key]
        public string userid { get; set; }
        public string adminid { get; set; }
        public string aadhaar { get; set; }
        public string pan { get; set; }
        public string homeAddress { get; set; }
        public string shopAddress { get; set; }
        public string step { get; set; }
        public string p8 { get; set; }
        public string p9 { get; set; }
        public string p10 { get; set; }
        public string p11 { get; set; }
    }
}
