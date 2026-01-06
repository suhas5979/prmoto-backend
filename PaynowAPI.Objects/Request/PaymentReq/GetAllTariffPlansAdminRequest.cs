using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllTariffPlansAdminRequest
    {
        [Required]
        public string userid { get; set; }
        public string service { get; set; }
    }
}
