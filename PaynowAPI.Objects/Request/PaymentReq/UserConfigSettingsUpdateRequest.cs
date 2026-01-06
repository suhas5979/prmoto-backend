using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UserConfigSettingsUpdateRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string addBalanceOtp { get; set; }
        public string loginOtp { get; set; }
        [Required]
        public string reverseBalanceOtp { get; set; }
        public string dmtLimit { get; set; }
        public string dmtExpressLimit { get; set; }
        public string settlementLimit { get; set; }
        public string aepsCwLimit { get; set; }
        public string aepsApLimit { get; set; }
    }
}
