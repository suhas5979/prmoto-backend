using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class UserFetchKycDataRequest
    {
        [Key]
        public string userid { get; set; }
    }
}
