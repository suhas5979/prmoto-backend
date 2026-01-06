using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class CurrentWalletBalanceRequest
    {
        [Required]
        public string RequestID { get; set; }
        [Required]
        public string SessionID { get; set; }
        [Required]
        public string RetailerID { get; set; }
        public string Extra1 { get; set; }

        public string Type { get; set; }
    }

}
