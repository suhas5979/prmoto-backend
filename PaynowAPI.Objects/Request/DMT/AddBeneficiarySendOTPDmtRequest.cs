using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.DMT
{
    public class AddBeneficiarySendOTPDmtRequest
    {
        // public string ifsctype { get; set; } = "IMPS";
        [Required]
        public string remitterNumber { get; set; }
        [Required]
        public string beneName { get; set; }
        [Required]
        public string beneNumber { get; set; }
        [Required]
        public string ifscCode { get; set; }
        [Required]
        public string accountNumber { get; set; }
        public string bankId { get; set; }
        [Required]
        public string userid { get; set; }
        // public string IsVerify { get; set; } = "0";
        public string bank { get; set; }
        [Required]
        public string device { get; set; }
        [Required]
        public string latitude { get; set; }
        [Required]
        public string longitude { get; set; }
    }
}
