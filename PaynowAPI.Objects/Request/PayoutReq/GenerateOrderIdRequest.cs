using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PayoutReq
{
    public class GenerateOrderIdRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string amount { get; set; }
        [Required]
       // public string tpin { get; set; }
        public string serviceType { get; set; }
        [Required]
        public string accNo { get; set; }
        [Required]
        public string ifsc { get; set; }
        [Required]
        public string bankName { get; set; }
        [Required]
        public string userName { get; set; }
        [Required]
        public string userMobile { get; set; }
        [Required]
        public string userEmail { get; set; }
    }
}
