using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class SetTariffPlanAdminRequest
    {
        [Required]
        public string userid { get; set; }
        public string adminId { get; set; }
        [Required]
        public string tariffId { get; set; }
        [Required]
        public string service { get; set; }
    }
}
