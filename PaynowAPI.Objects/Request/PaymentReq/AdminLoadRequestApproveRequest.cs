using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AdminLoadRequestApproveRequest
    {
        [Required]
        public string loadId { get; set; }
        public string amount { get; set; }
        public string remark { get; set; }
        public string status { get; set; }
        public string adminid { get; set; }
    }
}
