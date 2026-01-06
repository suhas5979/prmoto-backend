using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class ReleaseFundHoldingByIdsAdminRequest
    {
        [Required]
        public string adminid { get; set; }
        [Required]
        public string remarks { get; set; }
        [Required]
        public List<string> fundIds { get; set; }
    }
}
