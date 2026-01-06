using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ReinitiateAepsOnboardingRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string onboarding { get; set; }
        [Required]
        public string kyc { get; set; }
    }
}
